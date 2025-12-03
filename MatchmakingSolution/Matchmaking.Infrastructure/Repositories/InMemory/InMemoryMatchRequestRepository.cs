using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Enums;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Infrastructure.Repositories
{
    public class InMemoryMatchRequestRepository : IMatchRequestRepository
    {
        private readonly List<MatchRequest> _matchRequests = new();

        public Task AddAsync(MatchRequest matchRequest, CancellationToken cancellationToken = default)
        {
            matchRequest.Id = Guid.NewGuid();
            _matchRequests.Add(matchRequest);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<MatchRequest>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_matchRequests.AsEnumerable());
        }

        public Task<MatchRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var match = _matchRequests.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(match);
        }

        public Task<IEnumerable<MatchRequest>> GetByCourtIdAsync(Guid courtId, CancellationToken cancellationToken = default)
        {
            var matches = _matchRequests.Where(m => m.CourtId == courtId);
            return Task.FromResult(matches);
        }

        public Task<IEnumerable<MatchRequest>> GetByHostUserIdAsync(Guid hostUserId, CancellationToken cancellationToken = default)
        {
            var matches = _matchRequests.Where(m => m.HostUserId == hostUserId);
            return Task.FromResult(matches);
        }

        public Task<IEnumerable<MatchRequest>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            var pending = _matchRequests.Where(m => m.Status == MatchRequestStatus.Pending);
            return Task.FromResult(pending);
        }

        public Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var match = _matchRequests.FirstOrDefault(m => m.Id == id);
            if (match != null)
                _matchRequests.Remove(match);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(MatchRequest matchRequest, CancellationToken cancellationToken = default)
        {
            var existing = _matchRequests.FirstOrDefault(m => m.Id == matchRequest.Id);
            if (existing != null)
            {
                existing.HostUserId = matchRequest.HostUserId;
                existing.CourtId = matchRequest.CourtId;
                existing.MatchDate = matchRequest.MatchDate;
                //existing.StartTime = matchRequest.StartTime;
                existing.Duration = matchRequest.Duration;
                existing.PlayersNeeded = matchRequest.PlayersNeeded;
                existing.Status = matchRequest.Status;
            }
            return Task.CompletedTask;
        }
    }
}
