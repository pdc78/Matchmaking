using Matchmaking.Application.UseCases.MatchRequests;
using Matchmaking.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Matchmaking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchRequestController : ControllerBase
    {
        private readonly GetPendingMatchesUseCase _getPendingMatchesUseCase;
        private readonly GetAllMatchesUseCase _getAllMatchesUseCase;
        private readonly CreateMatchRequestUseCase _createMatchRequestUseCase;

        public MatchRequestController(
            GetPendingMatchesUseCase getPendingMatchesUseCase,
            GetAllMatchesUseCase getAllMatchesUseCase,
            CreateMatchRequestUseCase createMatchRequestUseCase)
        {
            _getPendingMatchesUseCase = getPendingMatchesUseCase ?? throw new ArgumentNullException(nameof(getPendingMatchesUseCase));
            _getAllMatchesUseCase = getAllMatchesUseCase ?? throw new ArgumentNullException(nameof(getAllMatchesUseCase));
            _createMatchRequestUseCase = createMatchRequestUseCase ?? throw new ArgumentNullException(nameof(createMatchRequestUseCase));
        }

        [HttpGet("pending")]
        public async Task<IEnumerable<MatchRequestDto>> GetAllPendingMatchRequests()
        {
            return await _getPendingMatchesUseCase.ExecuteAsync();
        }

        [HttpGet("all")]
        public async Task<IEnumerable<MatchRequestDto>> GetAllMatchRequests()
        {
            return await _getAllMatchesUseCase.ExecuteAsync();
        }

        [HttpPost]
        public async Task<Guid> CreateMatchRequest([FromBody] MatchRequestDto dto)
        {
            return await _createMatchRequestUseCase.ExecuteAsync(dto);
        }
    }
}
