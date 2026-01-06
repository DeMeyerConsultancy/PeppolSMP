using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace PeppolSMP.Core.Storage.InMemory;

/// <summary>
/// In-memory implementation of the user manager
/// </summary>
public sealed class InMemorySmpUserManager : ISmpUserManager
{
    private readonly ConcurrentDictionary<string, SmpUser> _users = new();

    public InMemorySmpUserManager()
    {
        // Create a default admin user
        var adminUser = new SmpUser
        {
            Id = "admin",
            Username = "admin",
            PasswordHash = HashPassword("admin"),
            Email = "admin@localhost",
            IsEnabled = true,
            Roles = new List<string> { "admin" }
        };
        _users[adminUser.Id] = adminUser;
    }

    public Task<SmpUser?> GetByUsernameAsync(string username)
    {
        var user = _users.Values.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(user);
    }

    public Task<SmpUser?> GetByIdAsync(string id)
    {
        _users.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<SmpUser?> ValidateCredentialsAsync(string username, string password)
    {
        var user = _users.Values.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            u.IsEnabled &&
            u.PasswordHash == HashPassword(password));
        return Task.FromResult(user);
    }

    public Task<SmpUser> CreateOrUpdateAsync(SmpUser user)
    {
        _users.AddOrUpdate(user.Id, user, (_, _) => user);
        return Task.FromResult(user);
    }

    public Task<bool> DeleteAsync(string id)
    {
        return Task.FromResult(_users.TryRemove(id, out _));
    }

    public Task<IReadOnlyList<SmpUser>> GetAllAsync()
    {
        var result = _users.Values.OrderBy(u => u.Username).ToList();
        return Task.FromResult<IReadOnlyList<SmpUser>>(result);
    }

    /// <summary>
    /// Hashes a password using SHA256
    /// </summary>
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Gets all users (for persistence)
    /// </summary>
    internal IEnumerable<SmpUser> GetAll() => _users.Values;

    /// <summary>
    /// Loads users (for persistence)
    /// </summary>
    internal void Load(IEnumerable<SmpUser> users)
    {
        foreach (var user in users)
        {
            _users[user.Id] = user;
        }
    }
}
