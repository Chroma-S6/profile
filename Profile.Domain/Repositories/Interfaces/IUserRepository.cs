namespace Profile.Domain.Repositories.Interfaces;

public interface IUserRepository
{
    public Task<bool> DeleteUser(string userId);
}