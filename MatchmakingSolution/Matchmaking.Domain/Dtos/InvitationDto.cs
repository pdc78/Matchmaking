using Matchmaking.Domain.Enums;

namespace Matchmaking.Domain.Dtos;

public class InvitationDto
{
    public Guid Id { get; set; }

    public Guid MatchRequestId { get; set; }
    public Guid PlayerUserId { get; set; }

    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}