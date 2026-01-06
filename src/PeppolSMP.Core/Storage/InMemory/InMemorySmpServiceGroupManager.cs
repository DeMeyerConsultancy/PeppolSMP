using System.Collections.Concurrent;
using PeppolSMP.Core.Domain.Identifiers;
using PeppolSMP.Core.Domain.ServiceGroup;

namespace PeppolSMP.Core.Storage.InMemory;

/// <summary>
/// In-memory implementation of the service group manager
/// </summary>
public sealed class InMemorySmpServiceGroupManager : ISmpServiceGroupManager
{
    private readonly ConcurrentDictionary<string, SmpServiceGroup> _serviceGroups = new();

    public Task<IReadOnlyList<SmpServiceGroup>> GetAllAsync()
    {
        var result = _serviceGroups.Values.OrderBy(sg => sg.Id).ToList();
        return Task.FromResult<IReadOnlyList<SmpServiceGroup>>(result);
    }

    public Task<SmpServiceGroup?> GetByParticipantIdAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        _serviceGroups.TryGetValue(key, out var serviceGroup);
        return Task.FromResult(serviceGroup);
    }

    public Task<IReadOnlyList<SmpServiceGroup>> GetByOwnerIdAsync(string ownerId)
    {
        var result = _serviceGroups.Values
            .Where(sg => sg.OwnerId == ownerId)
            .OrderBy(sg => sg.Id)
            .ToList();
        return Task.FromResult<IReadOnlyList<SmpServiceGroup>>(result);
    }

    public Task<SmpServiceGroup> CreateOrUpdateAsync(SmpServiceGroup serviceGroup)
    {
        var key = serviceGroup.Id;
        _serviceGroups.AddOrUpdate(key, serviceGroup, (_, existing) =>
        {
            serviceGroup.CreatedAt = existing.CreatedAt;
            serviceGroup.ModifiedAt = DateTime.UtcNow;
            return serviceGroup;
        });
        return Task.FromResult(serviceGroup);
    }

    public Task<bool> DeleteAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        return Task.FromResult(_serviceGroups.TryRemove(key, out _));
    }

    public Task<bool> ExistsAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        return Task.FromResult(_serviceGroups.ContainsKey(key));
    }

    /// <summary>
    /// Gets all service groups (for persistence)
    /// </summary>
    internal IEnumerable<SmpServiceGroup> GetAll() => _serviceGroups.Values;

    /// <summary>
    /// Loads service groups (for persistence)
    /// </summary>
    internal void Load(IEnumerable<SmpServiceGroup> serviceGroups)
    {
        foreach (var sg in serviceGroups)
        {
            _serviceGroups[sg.Id] = sg;
        }
    }
}
