using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.MatchRequests
{
    public class CreateMatchRequestUseCase
    {
        private readonly IMatchRequestService _service;

        public CreateMatchRequestUseCase(IMatchRequestService service)
        {
            _service = service;
        }

        public async Task<Guid> ExecuteAsync(MatchRequestDto dto)
        {
            return await _service.CreateMatchRequestAsync(dto);
        }
    }
}