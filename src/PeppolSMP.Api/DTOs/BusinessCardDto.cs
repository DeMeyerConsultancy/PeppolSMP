namespace PeppolSMP.Api.DTOs;

/// <summary>
/// DTO for business card
/// </summary>
public class BusinessCardDto
{
    /// <summary>
    /// The participant identifier
    /// </summary>
    public IdentifierDto ParticipantIdentifier { get; set; } = new();

    /// <summary>
    /// The business entities
    /// </summary>
    public List<BusinessCardEntityDto> Entities { get; set; } = new();
}

/// <summary>
/// DTO for a business card entity
/// </summary>
public class BusinessCardEntityDto
{
    /// <summary>
    /// Unique identifier for this entity
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// The entity names with optional language codes
    /// </summary>
    public List<BusinessCardNameDto> Names { get; set; } = new();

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
    public List<BusinessCardIdentifierDto> Identifiers { get; set; } = new();

    /// <summary>
    /// Website URLs
    /// </summary>
    public List<string> WebsiteUrls { get; set; } = new();

    /// <summary>
    /// Contact information
    /// </summary>
    public List<BusinessCardContactDto> Contacts { get; set; } = new();

    /// <summary>
    /// Additional information
    /// </summary>
    public string? AdditionalInformation { get; set; }

    /// <summary>
    /// Registration date
    /// </summary>
    public string? RegistrationDate { get; set; }
}

/// <summary>
/// DTO for business card name
/// </summary>
public class BusinessCardNameDto
{
    /// <summary>
    /// The name value
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional language code
    /// </summary>
    public string? LanguageCode { get; set; }
}

/// <summary>
/// DTO for business card identifier
/// </summary>
public class BusinessCardIdentifierDto
{
    /// <summary>
    /// The identifier scheme
    /// </summary>
    public string Scheme { get; set; } = string.Empty;

    /// <summary>
    /// The identifier value
    /// </summary>
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// DTO for business card contact
/// </summary>
public class BusinessCardContactDto
{
    /// <summary>
    /// Contact type
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Contact name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Email address
    /// </summary>
    public string? Email { get; set; }
}
