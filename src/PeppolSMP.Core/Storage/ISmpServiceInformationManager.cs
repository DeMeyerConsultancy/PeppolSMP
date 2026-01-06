using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceInfo;

namespace PeppolSMP.Core.Storage;

/// <summary>
/// Interface for managing service information (service metadata)
/// </summary>
public interface ISmpServiceInformationManager
{
    /// <summary>
    /// Gets all service information for a participant
    /// </summary>
    Task<IReadOnlyList<SmpServiceInformation>> GetByParticipantIdAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Gets service information for a specific participant and document type
    /// </summary>
    Task<SmpServiceInformation?> GetAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId);

    /// <summary>
    /// Gets all document type identifiers for a participant
    /// </summary>
    Task<IReadOnlyList<DocumentTypeIdentifier>> GetDocumentTypesAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Creates or updates service information
    /// </summary>
    Task<SmpServiceInformation> CreateOrUpdateAsync(SmpServiceInformation serviceInfo);

    /// <summary>
    /// Deletes service information for a specific participant and document type
    /// </summary>
    Task<bool> DeleteAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId);

    /// <summary>
    /// Deletes all service information for a participant
    /// </summary>
    Task<int> DeleteAllForParticipantAsync(ParticipantIdentifier participantId);

    /// <summary>
    /// Checks if service information exists
    /// </summary>
    Task<bool> ExistsAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId);
}
