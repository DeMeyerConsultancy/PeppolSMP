using PeppolSMP.Core.Domain.BusinessCard;
using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Storage;

/// <summary>
/// Interface for managing business cards
/// </summary>
public interface ISmpBusinessCardManager
{
    /// <summary>
    /// Gets all business cards
    /// </summary>
    Task<IReadOnlyList<SmpBusinessCard>> GetAllAsync();

    /// <summary>
    /// Gets a business card by participant identifier
    /// </summary>
    Task<SmpBusinessCard?> GetByParticipantIdAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Creates or updates a business card
    /// </summary>
    Task<SmpBusinessCard> CreateOrUpdateAsync(SmpBusinessCard businessCard);

    /// <summary>
    /// Deletes a business card
    /// </summary>
    Task<bool> DeleteAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Checks if a business card exists
    /// </summary>
    Task<bool> ExistsAsync(ParticipantIdentifier participantId);
}
