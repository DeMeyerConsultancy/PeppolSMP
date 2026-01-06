namespace PeppolSMP.Core.Domain.BusinessCard;

/// <summary>
/// Represents a contact within a business card entity
/// </summary>
public sealed class SmpBusinessCardContact
{
    /// <summary>
    /// The type of contact (e.g., "Technical", "Support")
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The contact name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The contact phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// The contact email address
    /// </summary>
    public string? Email { get; set; }
}
