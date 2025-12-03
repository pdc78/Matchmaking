using Matchmaking.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Matchmaking.Domain.Dtos;

public class MatchRequestDto
{
    public Guid Id { get; set; }

    // Host who created the match search
    public Guid HostUserId { get; set; }

    public Guid CourtId { get; set; }

    public DateTime MatchDate { get; set; }

    public TimeSpan MatchTime { get; set; }

    // Example: 1 hour or 90 minutes
    public TimeSpan Duration { get; set; }

    // How many players are needed (e.g., 1, 2, or 3)
    public int PlayersNeeded { get; set; }

    public MatchRequestStatus Status { get; set; }
}