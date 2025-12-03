
using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.MatchRequests
{
    public class GetAllMatchesUseCase
    {
        private readonly IMatchRequestService _service;

        public GetAllMatchesUseCase(IMatchRequestService service)
        {
            _service = service?? throw new ArgumentNullException(nameof(service));
        }

        public async Task<IEnumerable<MatchRequestDto>> ExecuteAsync()
        {
            return await _service.GetAllMatchRequestAsync();
        }
    }
}