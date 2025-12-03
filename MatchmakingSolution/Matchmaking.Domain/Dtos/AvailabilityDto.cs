namespace Matchmaking.Domain.Dtos;

public class AvailabilityDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public Guid CourtId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    // Example: 18:00 - 21:00
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public bool IsActive { get; set; } = true;
}