using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Domain.ServiceInfo;

/// <summary>
/// Represents service information (service metadata) for a participant and document type combination.
/// Contains all processes and endpoints for delivering a specific document type to a participant.
/// </summary>
public sealed class SmpServiceInformation
{
    /// <summary>
    /// Unique identifier combining participant and document type
    /// </summary>
    public string Id => $"{ParticipantIdentifier.ToUriEncoded()}/{DocumentTypeIdentifier.ToUriEncoded()}";

    /// <summary>
    /// The participant identifier this service information belongs to
    /// </summary>
    public ParticipantIdentifier ParticipantIdentifier { get; }

    /// <summary>
    /// The document type identifier
    /// </summary>
    public DocumentTypeIdentifier DocumentTypeIdentifier { get; }

    /// <summary>
    /// The processes available for this document type
    /// </summary>
    private readonly Dictionary<string, SmpProcess> _processes = new();

    /// <summary>
    /// Optional extension data
    /// </summary>
    public string? Extension { get; set; }

    /// <summary>
    /// The date and time when this service information was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The date and time when this service information was last modified
    /// </summary>
    public DateTime ModifiedAt { get; set; }

    public SmpServiceInformation(ParticipantIdentifier participantIdentifier, DocumentTypeIdentifier documentTypeIdentifier)
    {
        ParticipantIdentifier = participantIdentifier ?? throw new ArgumentNullException(nameof(participantIdentifier));
        DocumentTypeIdentifier = documentTypeIdentifier ?? throw new ArgumentNullException(nameof(documentTypeIdentifier));
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets all processes
    /// </summary>
    public IReadOnlyCollection<SmpProcess> Processes => _processes.Values.ToList().AsReadOnly();

    /// <summary>
    /// Gets the number of processes
    /// </summary>
    public int ProcessCount => _processes.Count;

    /// <summary>
    /// Gets the total number of endpoints across all processes
    /// </summary>
    public int TotalEndpointCount => _processes.Values.Sum(p => p.EndpointCount);

    /// <summary>
    /// Gets a process by its identifier
    /// </summary>
    public SmpProcess? GetProcess(ProcessIdentifier processId)
        => _processes.GetValueOrDefault(processId.ToString());

    /// <summary>
    /// Adds or updates a process
    /// </summary>
    public void SetProcess(SmpProcess process)
    {
        if (process == null)
            throw new ArgumentNullException(nameof(process));

        _processes[process.ProcessIdentifier.ToString()] = process;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a process by its identifier
    /// </summary>
    public bool RemoveProcess(ProcessIdentifier processId)
    {
        var result = _processes.Remove(processId.ToString());
        if (result)
            ModifiedAt = DateTime.UtcNow;
        return result;
    }

    /// <summary>
    /// Checks if a process exists
    /// </summary>
    public bool ContainsProcess(ProcessIdentifier processId)
        => _processes.ContainsKey(processId.ToString());
}
