using Common.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Profile.Data.DbContext;
using Profile.Data.Dbo;
using Profile.Domain;
using Profile.Domain.Repositories.Interfaces;
using Zitadel.Api;
using Zitadel.Credentials;
using Zitadel.User.V2;

namespace Profile.Data.Repositories;

public class UserRepository(
    ApplicationDbContext dbContext,
    IConfiguration config,
    IOptions<AuthenticationOptions> authOptions,
    IHostEnvironment environment) : IUserRepository
{
    private AuthenticationOptions _authOptions = authOptions.Value;

    private string _jwtProfilePath = config["Zitadel:ServiceAccountJwtProfileFilePath"] ??
                                     throw new ApplicationException("No Service account jwt profile path specified");

    private async Task<UserService.UserServiceClient> GetUserServiceClient()
    {
        var serviceAccount = await ServiceAccount.LoadFromJsonFileAsync(_jwtProfilePath);
        var serviceAccountConnection = ITokenProvider.ServiceAccount(_authOptions.Authority, serviceAccount,
            new ServiceAccount.AuthOptions { ApiAccess = true, RequireHttps = !environment.IsDevelopment() });

        return Clients.UserService(new Clients.Options(_authOptions.Authority, serviceAccountConnection));
    }

    public async Task<bool> DeleteUser(string userId)
    {
        var userClient = await GetUserServiceClient();

        try
        {
            Console.WriteLine(userId);
            await userClient.DeleteUserAsync(new DeleteUserRequest { UserId = userId });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }

        return true;
    }

    public async Task<bool> InitializeDeleteUser(string userId)
    {
        dbContext.ToBeDeletedDbos.Add(new UserToBeDeletedDbo
        {
            Id = userId,
            PostDataIsDeleted = false,
            InteractionDataIsDeleted = false
        });

        return await dbContext.SaveChangesAsync() >= 1;
    }

    public async Task<bool> RegisterServiceAsDeleted(string userId, UserDataService service)
    {
        switch (service)
        {
            case UserDataService.Post:
                await dbContext.ToBeDeletedDbos.ExecuteUpdateAsync(x => x.SetProperty(y => y.PostDataIsDeleted, true));
                break;
            case UserDataService.Interaction:
                await dbContext.ToBeDeletedDbos.ExecuteUpdateAsync(x => x.SetProperty(y => y.InteractionDataIsDeleted, true));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(service), service, null);
        }


        return await dbContext.ToBeDeletedDbos.AnyAsync(x =>
            x.Id == userId && x.InteractionDataIsDeleted && x.PostDataIsDeleted);
    }
}