using System.Xml.Linq;
using PeppolSMP.Lookup.Identifiers;

namespace PeppolSMP.Lookup.Models;

/// <summary>
/// Represents a Service Metadata response from an SMP.
/// Port of SignedServiceMetadataType/ServiceMetadataType from peppol-commons.
/// </summary>
public class ServiceMetadataResponse
{
    /// <summary>
    /// The participant identifier
    /// </summary>
    public IParticipantIdentifier? ParticipantIdentifier { get; set; }

    /// <summary>
    /// The document type identifier
    /// </summary>
    public IDocumentTypeIdentifier? DocumentTypeIdentifier { get; set; }

    /// <summary>
    /// The processes and their endpoints
    /// </summary>
    public List<ProcessResponse> Processes { get; set; } = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }

    /// <summary>
    /// The raw XML response
    /// </summary>
    public string? RawXml { get; set; }

    /// <summary>
    /// Whether this is a redirect to another SMP
    /// </summary>
    public bool IsRedirect { get; set; }

    /// <summary>
    /// The redirect URL (if IsRedirect is true)
    /// </summary>
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// Gets all endpoints from all processes
    /// </summary>
    public IEnumerable<EndpointResponse> GetAllEndpoints()
    {
        return Processes.SelectMany(p => p.Endpoints);
    }

    /// <summary>
    /// Gets an endpoint by process ID and transport profile
    /// </summary>
    public EndpointResponse? GetEndpoint(IProcessIdentifier processId, string transportProfile)
    {
        var process = Processes.FirstOrDefault(p =>
            p.ProcessIdentifier != null &&
            string.Equals(p.ProcessIdentifier.Scheme, processId.Scheme, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(p.ProcessIdentifier.Value, processId.Value, StringComparison.OrdinalIgnoreCase));

        return process?.Endpoints.FirstOrDefault(e =>
            string.Equals(e.TransportProfile, transportProfile, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Parses service metadata from XML
    /// </summary>
    public static ServiceMetadataResponse? ParseXml(string xml)
    {
        try
        {
            var doc = XDocument.Parse(xml);
            var root = doc.Root;
            if (root == null) return null;

            var result = new ServiceMetadataResponse { RawXml = xml };

            // Check for redirect
            var redirectElement = root.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "Redirect");
            if (redirectElement != null)
            {
                result.IsRedirect = true;
                result.RedirectUrl = redirectElement.Attribute("href")?.Value
                    ?? redirectElement.Element(XName.Get("href", redirectElement.Name.NamespaceName))?.Value;
                return result;
            }

            // Parse ServiceInformation
            var serviceInfo = root.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "ServiceInformation");

            if (serviceInfo == null)
            {
                // Try to find it directly under SignedServiceMetadata
                serviceInfo = root.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "ServiceMetadata");
            }

            if (serviceInfo != null)
            {
                // Parse participant identifier
                var participantIdElement = serviceInfo.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "ParticipantIdentifier");
                if (participantIdElement != null)
                {
                    var scheme = participantIdElement.Attribute("scheme")?.Value ?? SimpleParticipantIdentifier.DefaultScheme;
                    result.ParticipantIdentifier = new SimpleParticipantIdentifier(scheme, participantIdElement.Value);
                }

                // Parse document type identifier
                var docTypeElement = serviceInfo.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "DocumentIdentifier" || e.Name.LocalName == "DocumentTypeIdentifier");
                if (docTypeElement != null)
                {
                    var scheme = docTypeElement.Attribute("scheme")?.Value ?? SimpleDocumentTypeIdentifier.DefaultScheme;
                    result.DocumentTypeIdentifier = new SimpleDocumentTypeIdentifier(scheme, docTypeElement.Value);
                }

                // Parse processes
                var processElements = serviceInfo.Descendants()
                    .Where(e => e.Name.LocalName == "Process");

                foreach (var processElement in processElements)
                {
                    var process = new ProcessResponse();

                    // Parse process identifier
                    var processIdElement = processElement.Descendants()
                        .FirstOrDefault(e => e.Name.LocalName == "ProcessIdentifier");
                    if (processIdElement != null)
                    {
                        var scheme = processIdElement.Attribute("scheme")?.Value ?? SimpleProcessIdentifier.DefaultScheme;
                        process.ProcessIdentifier = new SimpleProcessIdentifier(scheme, processIdElement.Value);
                    }

                    // Parse endpoints
                    var endpointElements = processElement.Descendants()
                        .Where(e => e.Name.LocalName == "Endpoint");

                    foreach (var endpointElement in endpointElements)
                    {
                        var endpoint = ParseEndpoint(endpointElement);
                        if (endpoint != null)
                        {
                            process.Endpoints.Add(endpoint);
                        }
                    }

                    result.Processes.Add(process);
                }
            }

            return result;
        }
        catch
        {
            return null;
        }
    }

    private static EndpointResponse? ParseEndpoint(XElement element)
    {
        var endpoint = new EndpointResponse();

        endpoint.TransportProfile = element.Attribute("transportProfile")?.Value ?? string.Empty;

        // Parse child elements
        foreach (var child in element.Elements())
        {
            var localName = child.Name.LocalName;
            switch (localName)
            {
                case "EndpointURI":
                case "EndpointReference":
                case "Address":
                    endpoint.EndpointUri = child.Value;
                    break;
                case "RequireBusinessLevelSignature":
                    endpoint.RequireBusinessLevelSignature = bool.TryParse(child.Value, out var sig) && sig;
                    break;
                case "MinimumAuthenticationLevel":
                    endpoint.MinimumAuthenticationLevel = child.Value;
                    break;
                case "Certificate":
                    endpoint.Certificate = child.Value;
                    break;
                case "ServiceDescription":
                    endpoint.ServiceDescription = child.Value;
                    break;
                case "TechnicalContactUrl":
                    endpoint.TechnicalContactUrl = child.Value;
                    break;
                case "TechnicalInformationUrl":
                    endpoint.TechnicalInformationUrl = child.Value;
                    break;
                case "ServiceActivationDate":
                    if (DateTime.TryParse(child.Value, out var activationDate))
                        endpoint.ServiceActivationDate = activationDate;
                    break;
                case "ServiceExpirationDate":
                    if (DateTime.TryParse(child.Value, out var expirationDate))
                        endpoint.ServiceExpirationDate = expirationDate;
                    break;
            }
        }

        return endpoint;
    }
}

/// <summary>
/// Represents a process with its endpoints
/// </summary>
public class ProcessResponse
{
    /// <summary>
    /// The process identifier
    /// </summary>
    public IProcessIdentifier? ProcessIdentifier { get; set; }

    /// <summary>
    /// The endpoints for this process
    /// </summary>
    public List<EndpointResponse> Endpoints { get; set; } = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }
}

/// <summary>
/// Represents an endpoint
/// </summary>
public class EndpointResponse
{
    /// <summary>
    /// The transport profile (e.g., "peppol-transport-as4-v2_0")
    /// </summary>
    public string TransportProfile { get; set; } = string.Empty;

    /// <summary>
    /// The endpoint URI
    /// </summary>
    public string EndpointUri { get; set; } = string.Empty;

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
    /// Checks if the endpoint is valid at a given time
    /// </summary>
    public bool IsValidAt(DateTime dateTime)
    {
        if (ServiceActivationDate.HasValue && dateTime < ServiceActivationDate.Value)
            return false;
        if (ServiceExpirationDate.HasValue && dateTime > ServiceExpirationDate.Value)
            return false;
        return true;
    }

    /// <summary>
    /// Checks if the endpoint is currently valid
    /// </summary>
    public bool IsCurrentlyValid => IsValidAt(DateTime.UtcNow);
}
