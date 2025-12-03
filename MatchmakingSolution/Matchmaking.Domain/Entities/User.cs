namespace Matchmaking.Domain.Entities;

public class User
{
    public User(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation
    public List<Availability> Availabilities { get; set; } = new();
    public List<MatchRequest> HostedMatches { get; set; } = new();
    public List<Invitation> Invitations { get; set; } = new();
}