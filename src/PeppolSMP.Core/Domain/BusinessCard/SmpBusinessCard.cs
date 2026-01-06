using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Domain.BusinessCard;

/// <summary>
/// Represents a business card for a participant in the Peppol network.
/// Contains business entity information for the Peppol Directory.
/// </summary>
public sealed class SmpBusinessCard
{
    /// <summary>
    /// The unique identifier (URI-encoded participant identifier)
    /// </summary>
    public string Id => ParticipantIdentifier.ToUriEncoded();

    /// <summary>
    /// The participant identifier this business card belongs to
    /// </summary>
    public ParticipantIdentifier ParticipantIdentifier { get; }

    /// <summary>
    /// The business entities contained in this business card
    /// </summary>
    public List<SmpBusinessCardEntity> Entities { get; set; } = new();

    /// <summary>
    /// The date and time when this business card was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The date and time when this business card was last modified
    /// </summary>
    public DateTime ModifiedAt { get; set; }

    public SmpBusinessCard(ParticipantIdentifier participantIdentifier)
    {
        ParticipantIdentifier = participantIdentifier ?? throw new ArgumentNullException(nameof(participantIdentifier));
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a business card from a URI-encoded participant identifier
    /// </summary>
    public static SmpBusinessCard Create(string uriEncodedParticipantId)
    {
        var participantId = ParticipantIdentifier.Parse(uriEncodedParticipantId);
        return new SmpBusinessCard(participantId);
    }

    /// <summary>
    /// Gets an entity by index
    /// </summary>
    public SmpBusinessCardEntity? GetEntityAtIndex(int index)
    {
        if (index < 0 || index >= Entities.Count)
            return null;
        return Entities[index];
    }

    /// <summary>
    /// Gets the number of entities
    /// </summary>
    public int EntityCount => Entities.Count;
}
