namespace PeppolSMP.Api.DTOs;

/// <summary>
/// DTO for service metadata (service information)
/// </summary>
public class ServiceMetadataDto
{
    /// <summary>
    /// The participant identifier
    /// </summary>
    public IdentifierDto ParticipantIdentifier { get; set; } = new();

    /// <summary>
    /// The document type identifier
    /// </summary>
    public IdentifierDto DocumentTypeIdentifier { get; set; } = new();

    /// <summary>
    /// The processes with their endpoints
    /// </summary>
    public List<ProcessDto> Processes { get; set; } = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }
}

/// <summary>
/// DTO for a process
/// </summary>
public class ProcessDto
{
    /// <summary>
    /// The process identifier
    /// </summary>
    public IdentifierDto ProcessIdentifier { get; set; } = new();

    /// <summary>
    /// The endpoints for this process
    /// </summary>
    public List<EndpointDto> Endpoints { get; set; } = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }
}

/// <summary>
/// DTO for an endpoint
/// </summary>
public class EndpointDto
{
    /// <summary>
    /// The transport profile (e.g., "peppol-transport-as4-v2_0")
    /// </summary>
    public string TransportProfile { get; set; } = string.Empty;

    /// <summary>
    /// The endpoint URL
    /// </summary>
    public string EndpointReference { get; set; } = string.Empty;

    /// <summary>
    /// Whether business-level signature is required
    /// </summary>
    public bool RequireBusinessLevelSignature { get; set; }

    /// <summary>
    /// Minimum authentication level
    /// </summary>
    public string? MinimumAuthenticationLevel { get; set; }

    /// <summary>
    /// The X.509 certificate in Base64 format
    /// </summary>
    public string Certificate { get; set; } = string.Empty;

    /// <summary>
    /// Service description
    /// </summary>
    public string? ServiceDescription { get; set; }

    /// <summary>
    /// Technical contact URL
    /// </summary>
    public string? TechnicalContactUrl { get; set; }

    /// <summary>
    /// Technical information URL
    /// </summary>
    public string? TechnicalInformationUrl { get; set; }

    /// <summary>
    /// Service activation date
    /// </summary>
    public DateTime? ServiceActivationDate { get; set; }

    /// <summary>
    /// Service expiration date
    /// </summary>
    public DateTime? ServiceExpirationDate { get; set; }

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }
}

/// <summary>
/// Generic identifier DTO
/// </summary>
public class IdentifierDto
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
