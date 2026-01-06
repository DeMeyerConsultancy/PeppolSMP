namespace PeppolSMP.Core.Domain.BusinessCard;

/// <summary>
/// Represents an additional identifier within a business card entity
/// </summary>
public sealed class SmpBusinessCardIdentifier
{
    /// <summary>
    /// The identifier scheme (e.g., "GLN", "DUNS")
    /// </summary>
    public string Scheme { get; set; } = string.Empty;

    /// <summary>
    /// The identifier value
    /// </summary>
    public string Value { get; set; } = string.Empty;
}
