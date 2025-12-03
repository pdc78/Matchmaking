using Matchmaking.Domain.Entities;

namespace Matchmaking.Domain.Interfaces;

public interface IInvitationRepository
{
    Task<Invitation> AddAsync(Invitation invitation);
    Task<Invitation?> GetByIdAsync(Guid id);
    Task UpdateAsync(Invitation invitation);
}