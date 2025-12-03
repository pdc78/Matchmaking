using Matchmaking.Application.Interfaces;

namespace Matchmaking.Application.UseCases.Invitations
{
    public class DeclineInvitationUseCase
    {
        private readonly IInvitationService _service;

        public DeclineInvitationUseCase(IInvitationService service)
        {
            _service = service;
        }

        public async Task ExecuteAsync(Guid invitationId)
        {
            await _service.RejectInvitationAsync(invitationId);
        }
    }
}
