using PeppolSMP.Lookup.Identifiers;
using PeppolSMP.Lookup.Models;
using PeppolSMP.Lookup.Url;

namespace PeppolSMP.Lookup.Client;

/// <summary>
/// Read-only SMP client for querying Peppol SMPs.
/// Port of com.helger.smpclient.peppol.SMPClientReadOnly from peppol-commons.
/// </summary>
public class SMPClientReadOnly : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly Uri _smpUri;
    private readonly bool _ownsHttpClient;

    /// <summary>
    /// URL path for getting complete service group
    /// </summary>
    public const string URL_PART_COMPLETE = "complete";

    /// <summary>
    /// URL path for services
    /// </summary>
    public const string URL_PART_SERVICES = "services";

    /// <summary>
    /// Creates an SMP client from a direct SMP URI
    /// </summary>
    public SMPClientReadOnly(Uri smpUri) : this(smpUri, null)
    {
    }

    /// <summary>
    /// Creates an SMP client with a custom HttpClient
    /// </summary>
    public SMPClientReadOnly(Uri smpUri, HttpClient? httpClient)
    {
        _smpUri = smpUri ?? throw new ArgumentNullException(nameof(smpUri));
        _ownsHttpClient = httpClient == null;
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>
    /// Creates an SMP client by resolving the participant's SMP via DNS/SML
    /// </summary>
    public static async Task<SMPClientReadOnly> CreateAsync(
        IParticipantIdentifier participantId,
        string smlZone,
        ISMPURLProvider? urlProvider = null)
    {
        urlProvider ??= PeppolNaptrURLProvider.Instance;
        var smpUri = await urlProvider.GetSMPURIOfParticipantAsync(participantId, smlZone);
        return new SMPClientReadOnly(smpUri);
    }

    /// <summary>
    /// Creates an SMP client for Peppol Production
    /// </summary>
    public static Task<SMPClientReadOnly> CreateForProductionAsync(IParticipantIdentifier participantId)
        => CreateAsync(participantId, SMLConfiguration.PEPPOL_PRODUCTION);

    /// <summary>
    /// Creates an SMP client for Peppol Test
    /// </summary>
    public static Task<SMPClientReadOnly> CreateForTestAsync(IParticipantIdentifier participantId)
        => CreateAsync(participantId, SMLConfiguration.PEPPOL_TEST);

    /// <summary>
    /// Gets the SMP URI
    /// </summary>
    public Uri SmpUri => _smpUri;

    /// <summary>
    /// Gets a service group for a participant
    /// </summary>
    public async Task<ServiceGroupResponse> GetServiceGroupAsync(IParticipantIdentifier participantId)
    {
        var result = await GetServiceGroupOrNullAsync(participantId);
        if (result == null)
            throw new SMPClientException($"Service group not found for {participantId}");
        return result;
    }

    /// <summary>
    /// Gets a service group for a participant, or null if not found
    /// </summary>
    public async Task<ServiceGroupResponse?> GetServiceGroupOrNullAsync(IParticipantIdentifier participantId)
    {
        var url = BuildServiceGroupUrl(participantId);

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var xml = await response.Content.ReadAsStringAsync();
            return ServiceGroupResponse.ParseXml(xml);
        }
        catch (HttpRequestException ex)
        {
            throw new SMPClientException($"Failed to retrieve service group from {url}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets a complete service group with all service metadata
    /// </summary>
    public async Task<ServiceGroupResponse?> GetCompleteServiceGroupOrNullAsync(IParticipantIdentifier participantId)
    {
        var url = BuildCompleteServiceGroupUrl(participantId);

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var xml = await response.Content.ReadAsStringAsync();
            return ServiceGroupResponse.ParseXml(xml);
        }
        catch (HttpRequestException ex)
        {
            throw new SMPClientException($"Failed to retrieve complete service group from {url}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets service metadata for a specific document type
    /// </summary>
    public async Task<ServiceMetadataResponse> GetServiceMetadataAsync(
        IParticipantIdentifier participantId,
        IDocumentTypeIdentifier documentTypeId)
    {
        var result = await GetServiceMetadataOrNullAsync(participantId, documentTypeId);
        if (result == null)
            throw new SMPClientException($"Service metadata not found for {participantId} / {documentTypeId}");
        return result;
    }

    /// <summary>
    /// Gets service metadata for a specific document type, or null if not found
    /// </summary>
    public async Task<ServiceMetadataResponse?> GetServiceMetadataOrNullAsync(
        IParticipantIdentifier participantId,
        IDocumentTypeIdentifier documentTypeId,
        bool followRedirects = true)
    {
        var url = BuildServiceMetadataUrl(participantId, documentTypeId);

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var xml = await response.Content.ReadAsStringAsync();
            var result = ServiceMetadataResponse.ParseXml(xml);

            // Handle redirect
            if (result?.IsRedirect == true && followRedirects && !string.IsNullOrEmpty(result.RedirectUrl))
            {
                // Create a new client for the redirect URL and fetch from there
                var redirectUri = new Uri(result.RedirectUrl);
                using var redirectClient = new SMPClientReadOnly(redirectUri, _httpClient);
                return await redirectClient.GetServiceMetadataOrNullAsync(participantId, documentTypeId, false);
            }

            return result;
        }
        catch (HttpRequestException ex)
        {
            throw new SMPClientException($"Failed to retrieve service metadata from {url}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets an endpoint for a specific process and transport profile
    /// </summary>
    public async Task<EndpointResponse?> GetEndpointAsync(
        IParticipantIdentifier participantId,
        IDocumentTypeIdentifier documentTypeId,
        IProcessIdentifier processId,
        string transportProfile)
    {
        var serviceMetadata = await GetServiceMetadataOrNullAsync(participantId, documentTypeId);
        return serviceMetadata?.GetEndpoint(processId, transportProfile);
    }

    /// <summary>
    /// Checks if a participant is registered
    /// </summary>
    public async Task<bool> IsParticipantRegisteredAsync(IParticipantIdentifier participantId)
    {
        var serviceGroup = await GetServiceGroupOrNullAsync(participantId);
        return serviceGroup != null;
    }

    /// <summary>
    /// Gets all document types for a participant
    /// </summary>
    public async Task<IReadOnlyList<IDocumentTypeIdentifier>> GetDocumentTypesAsync(IParticipantIdentifier participantId)
    {
        var serviceGroup = await GetServiceGroupOrNullAsync(participantId);
        if (serviceGroup == null)
            return Array.Empty<IDocumentTypeIdentifier>();

        return serviceGroup.ServiceMetadataReferences
            .Select(r => r.GetDocumentTypeIdentifier())
            .Where(d => d != null)
            .Cast<IDocumentTypeIdentifier>()
            .ToList();
    }

    private Uri BuildServiceGroupUrl(IParticipantIdentifier participantId)
    {
        var encodedId = participantId.GetURIPercentEncoded();
        return new Uri(_smpUri, encodedId);
    }

    private Uri BuildCompleteServiceGroupUrl(IParticipantIdentifier participantId)
    {
        var encodedId = participantId.GetURIPercentEncoded();
        return new Uri(_smpUri, $"{URL_PART_COMPLETE}/{encodedId}");
    }

    private Uri BuildServiceMetadataUrl(IParticipantIdentifier participantId, IDocumentTypeIdentifier documentTypeId)
    {
        var encodedParticipantId = participantId.GetURIPercentEncoded();
        var encodedDocTypeId = documentTypeId.GetURIPercentEncoded();
        return new Uri(_smpUri, $"{encodedParticipantId}/{URL_PART_SERVICES}/{encodedDocTypeId}");
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}

/// <summary>
/// Exception thrown by the SMP client
/// </summary>
public class SMPClientException : Exception
{
    public SMPClientException(string message) : base(message) { }
    public SMPClientException(string message, Exception innerException) : base(message, innerException) { }
}
