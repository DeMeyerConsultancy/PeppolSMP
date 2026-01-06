namespace PeppolSMP.Api.DTOs;

/// <summary>
/// DTO for service group requests and responses
/// </summary>
public class ServiceGroupDto
{
    /// <summary>
    /// The participant identifier scheme
    /// </summary>
    public string ParticipantIdentifierScheme { get; set; } = string.Empty;

    /// <summary>
    /// The participant identifier value
    /// </summary>
    public string ParticipantIdentifierValue { get; set; } = string.Empty;

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }

    /// <summary>
    /// List of service metadata references (for GET responses)
    /// </summary>
    public List<ServiceMetadataReferenceDto>? ServiceMetadataReferences { get; set; }
}

/// <summary>
/// Reference to a service metadata entry
/// </summary>
public class ServiceMetadataReferenceDto
{
    /// <summary>
    /// The URL to retrieve the full service metadata
    /// </summary>
    public string Href { get; set; } = string.Empty;

    /// <summary>
    /// The document type identifier
    /// </summary>
    public string DocumentTypeIdentifier { get; set; } = string.Empty;
}

/// <summary>
/// Complete service group with all service metadata
/// </summary>
public class CompleteServiceGroupDto : ServiceGroupDto
{
    /// <summary>
    /// All service metadata entries
    /// </summary>
    public List<ServiceMetadataDto> ServiceMetadata { get; set; } = new();
}
