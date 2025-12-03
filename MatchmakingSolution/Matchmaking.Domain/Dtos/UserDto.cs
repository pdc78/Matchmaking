namespace Matchmaking.Domain.Dtos;

public class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }

    // Indicates whether user accepts invitations (optional future use)
    public bool IsActive { get; set; } = true;
}
