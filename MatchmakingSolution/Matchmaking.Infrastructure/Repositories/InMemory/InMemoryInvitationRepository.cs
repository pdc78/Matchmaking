using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Infrastructure.Repositories
{
    public class InMemoryInvitationRepository : IInvitationRepository
    {
        private readonly List<Invitation> _invitations = new();

        public Task<Invitation> AddAsync(Invitation invitation)
        {
            _invitations.Add(invitation);
            return Task.FromResult(invitation);
        }

        public Task<Invitation?> GetByIdAsync(Guid id)
        {
            var result = _invitations.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(result);
        }

        public Task UpdateAsync(Invitation invitation)
        {
            // In-memory list → nothing to do
            return Task.CompletedTask;
        }
    }
}
