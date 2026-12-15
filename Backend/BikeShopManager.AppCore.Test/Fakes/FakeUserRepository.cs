using BikeShopManager.AppCore.Interfaces.Repositories;
using BikeShopManager.Domain.Entities;

namespace BikeShopManager.AppCore.Test;

/// <summary>
/// In-memory fake of <see cref="IUserRepository"/>.
/// Only GetUserByMail, CreateUser and UpdateUser are implemented : the other methods throw,
/// so an unexpected call makes the test fail loudly.
/// </summary>
internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<ExistingUser> _users;

    public FakeUserRepository(IEnumerable<ExistingUser>? users = null)
    {
        _users = users?.ToList() ?? [];
    }

    /// <summary>Users inserted through CreateUser.</summary>
    public List<User> CreatedUsers { get; } = [];

    public Task<ExistingUser?> GetUserByMail(string email, CancellationToken cancellationToken) =>
        Task.FromResult(
            _users.FirstOrDefault(user =>
                string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
            )
        );

    public Task<int> CreateUser(User user, CancellationToken cancellationToken)
    {
        int id = _users.Count + CreatedUsers.Count + 1;
        user.Id = id;
        CreatedUsers.Add(user);
        return Task.FromResult(id);
    }

    public Task<IEnumerable<User>> GetUsers(
        int offset,
        int limit,
        string[]? keywords = null,
        CancellationToken cancellationToken = default
    ) => throw new NotImplementedException();

    public Task<int> GetUsersCount(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<int> GetUsersCount(string[] keywords, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<User?> GetUserById(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    /// <summary>(UserId, User) pairs updated through UpdateUser.</summary>
    public List<(int UserId, User User)> UpdatedUsers { get; } = [];

    public Task<bool> UpdateUser(int id, User user, CancellationToken cancellationToken)
    {
        UpdatedUsers.Add((id, user));
        return Task.FromResult(true);
    }

    public Task<bool> IsUserExist(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
