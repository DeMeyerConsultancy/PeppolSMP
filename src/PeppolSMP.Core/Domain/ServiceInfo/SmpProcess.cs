using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Domain.ServiceInfo;

/// <summary>
/// Represents a process within a service information.
/// A process contains a process identifier and a list of endpoints.
/// </summary>
public sealed class SmpProcess
{
    /// <summary>
    /// The process identifier
    /// </summary>
    public ProcessIdentifier ProcessIdentifier { get; }

    /// <summary>
    /// The list of endpoints for this process
    /// </summary>
    private readonly Dictionary<string, SmpEndpoint> _endpoints = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }

    public SmpProcess(ProcessIdentifier processIdentifier)
    {
        ProcessIdentifier = processIdentifier ?? throw new ArgumentNullException(nameof(processIdentifier));
    }

    /// <summary>
    /// Gets all endpoints for this process
    /// </summary>
    public IReadOnlyCollection<SmpEndpoint> Endpoints => _endpoints.Values.ToList().AsReadOnly();

    /// <summary>
    /// Gets the number of endpoints
    /// </summary>
    public int EndpointCount => _endpoints.Count;

    /// <summary>
    /// Gets an endpoint by transport profile
    /// </summary>
    public SmpEndpoint? GetEndpoint(string transportProfile)
        => _endpoints.GetValueOrDefault(transportProfile);

    /// <summary>
    /// Adds or updates an endpoint
    /// </summary>
    public void SetEndpoint(SmpEndpoint endpoint)
    {
        if (endpoint == null)
            throw new ArgumentNullException(nameof(endpoint));

        _endpoints[endpoint.TransportProfile] = endpoint;
    }

    /// <summary>
    /// Removes an endpoint by transport profile
    /// </summary>
    public bool RemoveEndpoint(string transportProfile)
        => _endpoints.Remove(transportProfile);

    /// <summary>
    /// Checks if an endpoint with the given transport profile exists
    /// </summary>
    public bool ContainsEndpoint(string transportProfile)
        => _endpoints.ContainsKey(transportProfile);
}
