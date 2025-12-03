using Matchmaking.Application.UseCases.Courts;
using Matchmaking.Application.UseCases.Users;
using Matchmaking.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Matchmaking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourtController : ControllerBase
    {
        private readonly CreateCourtUseCase _createCourtUseCase;
        private readonly GetCortsUseCase _getCourtsUseCase; // Fix: Use correct type name

        public CourtController(
            CreateCourtUseCase createCourtUseCase,
            GetCortsUseCase getCourtsUseCase) // Fix: Use correct type name
        {
            _createCourtUseCase = createCourtUseCase;
            _getCourtsUseCase = getCourtsUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courts = await _getCourtsUseCase.ExecuteAsync();
            return Ok(courts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var court = await _getCourtsUseCase.ExecuteAsync(id);
            if (court == null)
                return NotFound();
            return Ok(court);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourtDto dto)
        {
            var created = await _createCourtUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}
