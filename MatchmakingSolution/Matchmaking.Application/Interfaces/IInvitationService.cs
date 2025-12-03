using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.Interfaces
{
    public interface IInvitationService
    {
        Task<InvitationDto> SendInvitationAsync(InvitationDto dto);
        Task<bool> AcceptInvitationAsync(Guid invitationId);
        Task<bool> RejectInvitationAsync(Guid invitationId);
    }
}