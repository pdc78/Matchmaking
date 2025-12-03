using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Enums;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Application.Services
{
    public class InvitationService : IInvitationService
    {
        private readonly IInvitationRepository _repository;

        public InvitationService(IInvitationRepository repository)
        {
            _repository = repository;
        }

        public async Task<InvitationDto> SendInvitationAsync(InvitationDto dto)
        {
            var invitation = new Invitation
            {
                Id = Guid.NewGuid(),
                MatchRequestId = dto.MatchRequestId,
                PlayerUserId = dto.PlayerUserId,
                Status = InvitationStatus.Pending,
                SentAt = DateTime.UtcNow
            };

            await _repository.AddAsync(invitation);

            return new InvitationDto
            {
                Id = invitation.Id,
                MatchRequestId = invitation.MatchRequestId,
                PlayerUserId = invitation.PlayerUserId,
                Status = invitation.Status,
                SentAt = invitation.SentAt,
                RespondedAt = invitation.RespondedAt
            };
        }

        public async Task<bool> AcceptInvitationAsync(Guid invitationId)
        {
            var invitation = await _repository.GetByIdAsync(invitationId);
            if (invitation == null)
                return false;

            invitation.Status = InvitationStatus.Accepted;
            invitation.RespondedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(invitation);
            return true;
        }

        public async Task<bool> RejectInvitationAsync(Guid invitationId)
        {
            var invitation = await _repository.GetByIdAsync(invitationId);
            if (invitation == null)
                return false;

            invitation.Status = InvitationStatus.Rejected;
            invitation.RespondedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(invitation);
            return true;
        }
    }
}
