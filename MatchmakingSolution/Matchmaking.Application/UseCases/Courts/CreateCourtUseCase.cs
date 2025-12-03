using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Courts;

public class CreateCourtUseCase
{
    private readonly ICourtService _service;

    public CreateCourtUseCase(ICourtService service)
    {
        _service = service ?? throw new System.ArgumentNullException(nameof(service));
    }

    public async Task<CourtDto> ExecuteAsync(CourtDto dto)
    {
        return await _service.CreateAsync(dto);
    }
}
