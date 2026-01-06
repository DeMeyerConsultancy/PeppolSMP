using System.Collections.Concurrent;
using PeppolSMP.Core.Domain.BusinessCard;
using PeppolSMP.Core.Domain.Identifiers;

namespace PeppolSMP.Core.Storage.InMemory;

/// <summary>
/// In-memory implementation of the business card manager
/// </summary>
public sealed class InMemorySmpBusinessCardManager : ISmpBusinessCardManager
{
    private readonly ConcurrentDictionary<string, SmpBusinessCard> _businessCards = new();

    public Task<IReadOnlyList<SmpBusinessCard>> GetAllAsync()
    {
        var result = _businessCards.Values.OrderBy(bc => bc.Id).ToList();
        return Task.FromResult<IReadOnlyList<SmpBusinessCard>>(result);
    }

    public Task<SmpBusinessCard?> GetByParticipantIdAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        _businessCards.TryGetValue(key, out var businessCard);
        return Task.FromResult(businessCard);
    }

    public Task<SmpBusinessCard> CreateOrUpdateAsync(SmpBusinessCard businessCard)
    {
        var key = businessCard.Id;
        _businessCards.AddOrUpdate(key, businessCard, (_, existing) =>
        {
            businessCard.CreatedAt = existing.CreatedAt;
            businessCard.ModifiedAt = DateTime.UtcNow;
            return businessCard;
        });
        return Task.FromResult(businessCard);
    }

    public Task<bool> DeleteAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        return Task.FromResult(_businessCards.TryRemove(key, out _));
    }

    public Task<bool> ExistsAsync(ParticipantIdentifier participantId)
    {
        var key = participantId.ToUriEncoded();
        return Task.FromResult(_businessCards.ContainsKey(key));
    }

    /// <summary>
    /// Gets all business cards (for persistence)
    /// </summary>
    internal IEnumerable<SmpBusinessCard> GetAll() => _businessCards.Values;

    /// <summary>
    /// Loads business cards (for persistence)
    /// </summary>
    internal void Load(IEnumerable<SmpBusinessCard> businessCards)
    {
        foreach (var bc in businessCards)
        {
            _businessCards[bc.Id] = bc;
        }
    }
}
