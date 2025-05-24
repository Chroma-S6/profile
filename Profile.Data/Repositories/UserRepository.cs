using Common.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Profile.Domain.Repositories.Interfaces;
using Zitadel.Api;
using Zitadel.Credentials;
using Zitadel.User.V2;

namespace Profile.Data.Repositories;

public class UserRepository(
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
}