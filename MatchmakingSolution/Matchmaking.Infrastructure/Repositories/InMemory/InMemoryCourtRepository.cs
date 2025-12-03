using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Infrastructure.Repositories
{
    public class InMemoryCourtRepository : ICourtRepository
    {
        private readonly List<Court> _courts = new();

        public Task AddAsync(Court court, CancellationToken cancellationToken = default)
        {
            court.Id = Guid.NewGuid();
            _courts.Add(court);
            return Task.CompletedTask;
        }

        public Task<List<Court>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_courts.ToList());
        }

        public Task<Court?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var court = _courts.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(court);
        }

        public Task UpdateAsync(Court court, CancellationToken cancellationToken = default)
        {
            var existing = _courts.FirstOrDefault(c => c.Id == court.Id);
            if (existing != null)
            {
                existing.Name = court.Name;
                existing.Location = court.Location;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var court = _courts.FirstOrDefault(c => c.Id == id);
            if (court != null) _courts.Remove(court);
            return Task.CompletedTask;
        }
    }
}