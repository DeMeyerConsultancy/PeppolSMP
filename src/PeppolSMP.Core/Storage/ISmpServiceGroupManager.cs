using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceGroup;

namespace PeppolSMP.Core.Storage;

/// <summary>
/// Interface for managing service groups
/// </summary>
public interface ISmpServiceGroupManager
{
    /// <summary>
    /// Gets all service groups
    /// </summary>
    Task<IReadOnlyList<SmpServiceGroup>> GetAllAsync();

    /// <summary>
    /// Gets a service group by participant identifier
    /// </summary>
    Task<SmpServiceGroup?> GetByParticipantIdAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Gets service groups owned by a specific user
    /// </summary>
    Task<IReadOnlyList<SmpServiceGroup>> GetByOwnerIdAsync(string ownerId);

    /// <summary>
    /// Creates or updates a service group
    /// </summary>
    Task<SmpServiceGroup> CreateOrUpdateAsync(SmpServiceGroup serviceGroup);

    /// <summary>
    /// Deletes a service group
    /// </summary>
    Task<bool> DeleteAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Checks if a service group exists
    /// </summary>
    Task<bool> ExistsAsync(ParticipantIdentifier participantId);
}
