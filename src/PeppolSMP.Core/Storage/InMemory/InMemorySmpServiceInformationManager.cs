using System.Collections.Concurrent;
using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceInfo;

namespace PeppolSMP.Core.Storage.InMemory;

/// <summary>
/// In-memory implementation of the service information manager
/// </summary>
public sealed class InMemorySmpServiceInformationManager : ISmpServiceInformationManager
{
    private readonly ConcurrentDictionary<string, SmpServiceInformation> _serviceInfos = new();

    private static string GetKey(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId)
        => $"{participantId.ToUriEncoded()}|{documentTypeId.ToUriEncoded()}";

    public Task<IReadOnlyList<SmpServiceInformation>> GetByParticipantIdAsync(ParticipantIdentifier participantId)
    {
        var prefix = participantId.ToUriEncoded();
        var result = _serviceInfos.Values
            .Where(si => si.ParticipantIdentifier.Equals(participantId))
            .OrderBy(si => si.DocumentTypeIdentifier.ToString())
            .ToList();
        return Task.FromResult<IReadOnlyList<SmpServiceInformation>>(result);
    }

    public Task<SmpServiceInformation?> GetAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId)
    {
        var key = GetKey(participantId, documentTypeId);
        _serviceInfos.TryGetValue(key, out var serviceInfo);
        return Task.FromResult(serviceInfo);
    }

    public Task<IReadOnlyList<DocumentTypeIdentifier>> GetDocumentTypesAsync(ParticipantIdentifier participantId)
    {
        var result = _serviceInfos.Values
            .Where(si => si.ParticipantIdentifier.Equals(participantId))
            .Select(si => si.DocumentTypeIdentifier)
            .OrderBy(dt => dt.ToString())
            .ToList();
        return Task.FromResult<IReadOnlyList<DocumentTypeIdentifier>>(result);
    }

    public Task<SmpServiceInformation> CreateOrUpdateAsync(SmpServiceInformation serviceInfo)
    {
        var key = GetKey(serviceInfo.ParticipantIdentifier, serviceInfo.DocumentTypeIdentifier);
        _serviceInfos.AddOrUpdate(key, serviceInfo, (_, existing) =>
        {
            serviceInfo.CreatedAt = existing.CreatedAt;
            serviceInfo.ModifiedAt = DateTime.UtcNow;
            return serviceInfo;
        });
        return Task.FromResult(serviceInfo);
    }

    public Task<bool> DeleteAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId)
    {
        var key = GetKey(participantId, documentTypeId);
        return Task.FromResult(_serviceInfos.TryRemove(key, out _));
    }

    public Task<int> DeleteAllForParticipantAsync(ParticipantIdentifier participantId)
    {
        var keysToRemove = _serviceInfos
            .Where(kvp => kvp.Value.ParticipantIdentifier.Equals(participantId))
            .Select(kvp => kvp.Key)
            .ToList();

        var count = 0;
        foreach (var key in keysToRemove)
        {
            if (_serviceInfos.TryRemove(key, out _))
                count++;
        }
        return Task.FromResult(count);
    }

    public Task<bool> ExistsAsync(ParticipantIdentifier participantId, DocumentTypeIdentifier documentTypeId)
    {
        var key = GetKey(participantId, documentTypeId);
        return Task.FromResult(_serviceInfos.ContainsKey(key));
    }

    /// <summary>
    /// Gets all service information (for persistence)
    /// </summary>
    internal IEnumerable<SmpServiceInformation> GetAll() => _serviceInfos.Values;

    /// <summary>
    /// Loads service information (for persistence)
    /// </summary>
    internal void Load(IEnumerable<SmpServiceInformation> serviceInfos)
    {
        foreach (var si in serviceInfos)
        {
            var key = GetKey(si.ParticipantIdentifier, si.DocumentTypeIdentifier);
            _serviceInfos[key] = si;
        }
    }
}
