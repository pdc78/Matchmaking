
using Matchmaking.Domain.Entities;

namespace Matchmaking.Domain.Interfaces;

public interface IAvailabilityRepository
{
    Task<Availability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Availability>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Availability>> GetByCourtIdAsync(Guid courtId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Availability>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Availability availability, CancellationToken cancellationToken = default);
    Task UpdateAsync(Availability availability, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}