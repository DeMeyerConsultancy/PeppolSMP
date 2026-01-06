namespace PeppolSMP.Core.Domain.BusinessCard;

/// <summary>
/// Represents a name with optional language code within a business card entity
/// </summary>
public sealed class SmpBusinessCardName
{
    /// <summary>
    /// The name value
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The optional language code (e.g., "en", "de")
    /// </summary>
    public string? LanguageCode { get; set; }
}
