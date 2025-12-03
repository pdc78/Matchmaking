using Matchmaking.Domain.Enums;
using Microsoft.VisualBasic;

namespace Matchmaking.Domain.Entities;

public class MatchRequest
{
    public Guid Id { get; set; }

    public Guid HostUserId { get; set; }
    public User Host { get; set; } = null!;

    public Guid CourtId { get; set; }
    public Court Court { get; set; } = null!;

    public DateTime MatchDate { get; set; }
    public TimeSpan Duration { get; set; }
    public TimeSpan MatchTime { get; set; }
    public int PlayersNeeded { get; set; }

    public MatchRequestStatus Status { get; set; } = MatchRequestStatus.Pending;

    public List<Invitation> Invitations { get; set; } = new();
}
