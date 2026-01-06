namespace PeppolSMP.Core.Domain.BusinessCard;

/// <summary>
/// Represents a single business entity within a business card.
/// Contains organizational information like name, country, identifiers, and contacts.
/// </summary>
public sealed class SmpBusinessCardEntity
{
    /// <summary>
    /// Unique identifier for this entity
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// The entity names (with optional language codes)
    /// </summary>
    public List<SmpBusinessCardName> Names { get; set; } = new();

    /// <summary>
    /// The country code (ISO 3166-1 alpha-2)
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Geographic location information
    /// </summary>
    public string? GeographicalInformation { get; set; }

    /// <summary>
    /// Additional business identifiers
    /// </summary>
    public List<SmpBusinessCardIdentifier> Identifiers { get; set; } = new();

    /// <summary>
    /// Website URLs
    /// </summary>
    public List<string> WebsiteUrls { get; set; } = new();

    /// <summary>
    /// Contact information
    /// </summary>
    public List<SmpBusinessCardContact> Contacts { get; set; } = new();

    /// <summary>
    /// Additional information
    /// </summary>
    public string? AdditionalInformation { get; set; }

    /// <summary>
    /// Registration date of the participant
    /// </summary>
    public DateOnly? RegistrationDate { get; set; }
}
