using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;
using Matchmaking.Infrastructure.Persistence;

namespace Matchmaking.Infrastructure.Repositories
{
    public class InMemoryAvailabilityRepository : IAvailabilityRepository
    {
        private readonly InMemoryDatabase _db;

        public InMemoryAvailabilityRepository(InMemoryDatabase db)
        {
            _db = db;
        }

        public Task AddAsync(Availability availability)
        {
            _db.Availabilities.Add(availability);
            return Task.CompletedTask;
        }

        public Task AddAsync(Availability availability, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Availability>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Availability>> GetByCourtAsync(Guid courtId)
        {
            var result = _db.Availabilities.Where(a => a.CourtId == courtId);
            return Task.FromResult<IEnumerable<Availability>>(result);
        }

        public Task<IReadOnlyList<Availability>> GetByCourtIdAsync(Guid courtId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Availability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Availability>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Availability availability, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
