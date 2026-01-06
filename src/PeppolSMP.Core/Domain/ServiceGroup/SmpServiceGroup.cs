using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Domain.ServiceGroup;

/// <summary>
/// Represents a Service Group in the SMP.
/// A Service Group is a collection of service metadata for a single participant.
/// </summary>
public sealed class SmpServiceGroup
{
    /// <summary>
    /// The unique identifier (URI-encoded participant identifier)
    /// </summary>
    public string Id => ParticipantIdentifier.ToUriEncoded();

    /// <summary>
    /// The participant identifier of this service group
    /// </summary>
    public ParticipantIdentifier ParticipantIdentifier { get; }

    /// <summary>
    /// The ID of the user who owns this service group
    /// </summary>
    public string OwnerId { get; set; }

    /// <summary>
    /// Optional extension data (XML or JSON)
    /// </summary>
    public string? Extension { get; set; }

    /// <summary>
    /// The date and time when this service group was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The date and time when this service group was last modified
    /// </summary>
    public DateTime ModifiedAt { get; set; }

    public SmpServiceGroup(ParticipantIdentifier participantIdentifier, string ownerId)
    {
        ParticipantIdentifier = participantIdentifier ?? throw new ArgumentNullException(nameof(participantIdentifier));
        OwnerId = ownerId ?? throw new ArgumentNullException(nameof(ownerId));
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a service group from a URI-encoded participant identifier
    /// </summary>
    public static SmpServiceGroup Create(string uriEncodedParticipantId, string ownerId)
    {
        var participantId = ParticipantIdentifier.Parse(uriEncodedParticipantId);
        return new SmpServiceGroup(participantId, ownerId);
    }
}
