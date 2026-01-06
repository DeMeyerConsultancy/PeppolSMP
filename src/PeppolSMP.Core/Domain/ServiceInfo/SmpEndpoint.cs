namespace PeppolSMP.Core.Domain.ServiceInfo;

/// <summary>
/// Represents a single endpoint for receiving business documents.
/// An endpoint contains the URL, certificate, and metadata for document delivery.
/// </summary>
public sealed class SmpEndpoint
{
    /// <summary>
    /// The transport profile (e.g., "peppol-transport-as4-v2_0")
    /// </summary>
    public string TransportProfile { get; set; } = string.Empty;

    /// <summary>
    /// The endpoint URL where documents should be sent
    /// </summary>
    public string EndpointReference { get; set; } = string.Empty;

    /// <summary>
    /// Whether business-level signature is required
    /// </summary>
    public bool RequireBusinessLevelSignature { get; set; }

    /// <summary>
    /// Minimum authentication level (optional)
    /// </summary>
    public string? MinimumAuthenticationLevel { get; set; }

    /// <summary>
    /// The X.509 certificate in Base64 DER format for message encryption
    /// </summary>
    public string Certificate { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable description of the service
    /// </summary>
    public string? ServiceDescription { get; set; }

    /// <summary>
    /// Technical contact URL or email
    /// </summary>
    public string? TechnicalContactUrl { get; set; }

    /// <summary>
    /// URL for technical documentation
    /// </summary>
    public string? TechnicalInformationUrl { get; set; }

    /// <summary>
    /// Date when the service becomes active
    /// </summary>
    public DateTime? ServiceActivationDate { get; set; }

    /// <summary>
    /// Date when the service expires
    /// </summary>
    public DateTime? ServiceExpirationDate { get; set; }

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }
}
