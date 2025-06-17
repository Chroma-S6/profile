namespace Profile.Domain.Repositories.Interfaces;

public interface IUserRepository
{
    public Task<bool> DeleteUser(string userId);
    public Task<bool> InitializeDeleteUser(string userId);
    public Task<bool> RegisterServiceAsDeleted(string userId, UserDataService service);


}