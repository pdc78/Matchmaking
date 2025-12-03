using Matchmaking.Domain.Enums;

namespace Matchmaking.Domain.Entities;

public class Invitation
{
    public Guid Id { get; set; }

    public Guid MatchRequestId { get; set; }
    public MatchRequest MatchRequest { get; set; } = null!;

    public Guid PlayerUserId { get; set; }
    public User Player { get; set; } = null!;

    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}