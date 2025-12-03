using Matchmaking.Domain.Entities;

namespace Matchmaking.Domain.Interfaces;

public interface ICourtRepository
{
    Task<Court?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Court>> GetAllAsync(CancellationToken cancellationToken = default);
    //Task<IReadOnlyList<Court>> FindByLocationAsync(string? location, CancellationToken cancellationToken = default);

    Task AddAsync(Court court, CancellationToken cancellationToken = default);
    //Task UpdateAsync(Court court, CancellationToken cancellationToken = default);
    //Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}