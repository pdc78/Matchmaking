using Matchmaking.Domain.Entities;

namespace Matchmaking.Infrastructure.Persistence
{
    public class InMemoryDatabase
    {
        public List<User> Users { get; } = new();
        public List<Court> Courts { get; } = new();
        public List<Availability> Availabilities { get; } = new();
        public List<MatchRequest> MatchRequests { get; } = new();
        public List<Invitation> Invitations { get; } = new();
    }
}