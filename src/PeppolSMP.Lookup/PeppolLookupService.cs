using PeppolSMP.Lookup.Client;
using PeppolSMP.Lookup.Identifiers;
using PeppolSMP.Lookup.Models;
using PeppolSMP.Lookup.Url;

namespace PeppolSMP.Lookup;

/// <summary>
/// High-level service for Peppol participant lookups.
/// Provides simple methods to check if an organization is registered on Peppol.
/// </summary>
public class PeppolLookupService
{
    private readonly ISMPURLProvider _urlProvider;
    private readonly string _smlZone;
    private readonly HttpClient? _httpClient;

    /// <summary>
    /// Creates a lookup service for Peppol Production
    /// </summary>
    public static PeppolLookupService CreateForProduction()
        => new(SMLConfiguration.PEPPOL_PRODUCTION);

    /// <summary>
    /// Creates a lookup service for Peppol Test
    /// </summary>
    public static PeppolLookupService CreateForTest()
        => new(SMLConfiguration.PEPPOL_TEST);

    /// <summary>
    /// Creates a lookup service with custom configuration
    /// </summary>
    public PeppolLookupService(
        string smlZone,
        ISMPURLProvider? urlProvider = null,
        HttpClient? httpClient = null)
    {
        _smlZone = smlZone ?? throw new ArgumentNullException(nameof(smlZone));
        _urlProvider = urlProvider ?? PeppolNaptrURLProvider.Instance;
        _httpClient = httpClient;
    }

    /// <summary>
    /// Checks if a participant is registered on Peppol
    /// </summary>
    /// <param name="participantId">The participant identifier (e.g., "iso6523-actorid-upis::0208:BE0123456789")</param>
    /// <returns>Lookup result with registration status and details</returns>
    public async Task<ParticipantLookupResult> LookupParticipantAsync(string participantId)
    {
        if (!SimpleParticipantIdentifier.TryParse(participantId, out var parsedId) || parsedId == null)
        {
            return new ParticipantLookupResult
            {
                ParticipantId = participantId,
                IsRegistered = false,
                ErrorMessage = "Invalid participant identifier format. Expected: scheme::value"
            };
        }

        return await LookupParticipantAsync(parsedId);
    }

    /// <summary>
    /// Checks if a participant is registered on Peppol
    /// </summary>
    public async Task<ParticipantLookupResult> LookupParticipantAsync(IParticipantIdentifier participantId)
    {
        var result = new ParticipantLookupResult
        {
            ParticipantId = participantId.GetURIEncoded(),
            Scheme = participantId.Scheme,
            Value = participantId.Value
        };

        try
        {
            // Step 1: Resolve SMP URI via DNS/SML
            result.DnsName = _urlProvider.GetDNSNameOfParticipant(participantId, _smlZone);

            Uri smpUri;
            try
            {
                smpUri = await _urlProvider.GetSMPURIOfParticipantAsync(participantId, _smlZone);
                result.SmpUri = smpUri.ToString();
            }
            catch (SMPDNSResolutionException ex)
            {
                result.IsRegistered = false;
                result.ErrorMessage = $"DNS resolution failed: {ex.Message}";
                return result;
            }

            // Step 2: Query the SMP
            using var client = new SMPClientReadOnly(smpUri, _httpClient);

            var serviceGroup = await client.GetServiceGroupOrNullAsync(participantId);

            if (serviceGroup == null)
            {
                result.IsRegistered = false;
                result.ErrorMessage = "Participant not found on SMP";
                return result;
            }

            // Success - participant is registered
            result.IsRegistered = true;
            result.ServiceGroup = serviceGroup;
            result.DocumentTypeCount = serviceGroup.ServiceMetadataReferences.Count;

            // Get document type identifiers
            result.DocumentTypes = serviceGroup.ServiceMetadataReferences
                .Select(r => r.GetDocumentTypeIdentifier()?.GetURIEncoded())
                .Where(d => d != null)
                .Cast<string>()
                .ToList();

            return result;
        }
        catch (Exception ex)
        {
            result.IsRegistered = false;
            result.ErrorMessage = $"Lookup failed: {ex.Message}";
            return result;
        }
    }

    /// <summary>
    /// Looks up a participant by scheme and value
    /// </summary>
    public Task<ParticipantLookupResult> LookupParticipantAsync(string scheme, string value)
        => LookupParticipantAsync(new SimpleParticipantIdentifier(scheme, value));

    /// <summary>
    /// Looks up a participant using a common identifier format
    /// </summary>
    /// <param name="schemeCode">The scheme code (e.g., "0208" for Belgian VAT)</param>
    /// <param name="identifier">The identifier value (e.g., "BE0123456789")</param>
    public Task<ParticipantLookupResult> LookupBySchemeCodeAsync(string schemeCode, string identifier)
        => LookupParticipantAsync(SimpleParticipantIdentifier.DefaultScheme, $"{schemeCode}:{identifier}");

    /// <summary>
    /// Gets detailed service metadata for a participant and document type
    /// </summary>
    public async Task<ServiceMetadataResponse?> GetServiceMetadataAsync(
        IParticipantIdentifier participantId,
        IDocumentTypeIdentifier documentTypeId)
    {
        try
        {
            var smpUri = await _urlProvider.GetSMPURIOfParticipantAsync(participantId, _smlZone);
            using var client = new SMPClientReadOnly(smpUri, _httpClient);
            return await client.GetServiceMetadataOrNullAsync(participantId, documentTypeId);
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Result of a participant lookup
/// </summary>
public class ParticipantLookupResult
{
    /// <summary>
    /// The participant identifier that was looked up
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;

    /// <summary>
    /// The identifier scheme
    /// </summary>
    public string? Scheme { get; set; }

    /// <summary>
    /// The identifier value
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Whether the participant is registered on Peppol
    /// </summary>
    public bool IsRegistered { get; set; }

    /// <summary>
    /// The DNS name used for lookup
    /// </summary>
    public string? DnsName { get; set; }

    /// <summary>
    /// The resolved SMP URI
    /// </summary>
    public string? SmpUri { get; set; }

    /// <summary>
    /// Number of document types supported
    /// </summary>
    public int DocumentTypeCount { get; set; }

    /// <summary>
    /// List of supported document types
    /// </summary>
    public List<string> DocumentTypes { get; set; } = new();

    /// <summary>
    /// The service group response (if registered)
    /// </summary>
    public ServiceGroupResponse? ServiceGroup { get; set; }

    /// <summary>
    /// Error message (if lookup failed)
    /// </summary>
    public string? ErrorMessage { get; set; }
}
