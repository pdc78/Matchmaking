namespace Matchmaking.Domain.Dtos;

public class CourtDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Example: city or neighborhood
    public string Location { get; set; } = string.Empty;

    public string? Address { get; set; }
}