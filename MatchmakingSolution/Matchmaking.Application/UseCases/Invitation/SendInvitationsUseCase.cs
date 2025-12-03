using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Invitations
{
    public class SendInvitationsUseCase
    {
        private readonly IInvitationService _service;

        public SendInvitationsUseCase(IInvitationService service)
        {
            _service = service;
        }

        public async Task ExecuteAsync(InvitationDto dto)
        {
            await _service.SendInvitationAsync(dto);
        }
    }
}
