namespace Matchmaking.Domain.Entities;

public class Court
{
    public Court(Guid id, string name, string location)
    {
        Id = id;
        Name = name;
        Location = location;
    }

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }

    // Navigation
    public List<Availability> Availabilities { get; set; } = new();
    public List<MatchRequest> Matches { get; set; } = new();
}