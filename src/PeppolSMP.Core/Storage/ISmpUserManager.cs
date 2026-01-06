namespace PeppolSMP.Core.Storage;

/// <summary>
/// Represents a user in the SMP system
/// </summary>
public sealed class SmpUser
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<string> Roles { get; set; } = new();
}

/// <summary>
/// Interface for managing users
/// </summary>
public interface ISmpUserManager
{
    /// <summary>
    /// Gets a user by username
    /// </summary>
    Task<SmpUser?> GetByUsernameAsync(string username);

    /// <summary>
    /// Gets a user by ID
    /// </summary>
    Task<SmpUser?> GetByIdAsync(string id);

    /// <summary>
    /// Validates user credentials
    /// </summary>
    Task<SmpUser?> ValidateCredentialsAsync(string username, string password);

    /// <summary>
    /// Creates or updates a user
    /// </summary>
    Task<SmpUser> CreateOrUpdateAsync(SmpUser user);

    /// <summary>
    /// Deletes a user
    /// </summary>
    Task<bool> DeleteAsync(string id);

    /// <summary>
    /// Gets all users
    /// </summary>
    Task<IReadOnlyList<SmpUser>> GetAllAsync();
}
