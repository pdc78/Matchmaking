
using Matchmaking.Domain.Entities;

namespace Matchmaking.Domain.Interfaces;

public interface IMatchRequestRepository
{
    Task<MatchRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequest>> GetByHostUserIdAsync(Guid hostUserId, CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequest>> GetByCourtIdAsync(Guid courtId, CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequest>> GetPendingAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<MatchRequest>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(MatchRequest matchRequest, CancellationToken cancellationToken = default);
    Task UpdateAsync(MatchRequest matchRequest, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}