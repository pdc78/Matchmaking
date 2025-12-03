
using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.MatchRequests
{
    public class GetPendingMatchesUseCase
    {
        private readonly IMatchRequestService _service;

        public GetPendingMatchesUseCase(IMatchRequestService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<MatchRequestDto>> ExecuteAsync()
        {
            return await _service.GetAllPendingMatchRequestAsync();
        }
    }
}