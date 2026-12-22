using BikeShopManager.Domain.Entities.Shared;

namespace BikeShopManager.AppCore.Interfaces.Repositories;

public interface IUserRepository
{
    Task<ExistingUser?> GetUserByMail(string email, CancellationToken cancellationToken);
    Task<IEnumerable<User>> GetUsers(
        int offset,
        int limit,
        string[]? keywords = null,
        CancellationToken cancellationToken = default
    );
    Task<int> GetUsersCount(CancellationToken cancellationToken);
    Task<int> GetUsersCount(string[] keywords, CancellationToken cancellationToken);
    Task<User?> GetUserById(int id, CancellationToken cancellationToken);
    Task<int> CreateUser(User user, CancellationToken cancellationToken);
    Task<bool> UpdateUser(int id, User user, CancellationToken cancellationToken);
    Task<bool> IsUserExist(int id, CancellationToken cancellationToken);
}
