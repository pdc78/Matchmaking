using Matchmaking.Application.Interfaces;

namespace Matchmaking.Application.UseCases.Invitations
{
    public class AcceptInvitationUseCase
    {
        private readonly IInvitationService _service;

        public AcceptInvitationUseCase(IInvitationService service)
        {
            _service = service;
        }

        public async Task ExecuteAsync(Guid invitationId)
        {
            await _service.AcceptInvitationAsync(invitationId);
        }
    }
}
