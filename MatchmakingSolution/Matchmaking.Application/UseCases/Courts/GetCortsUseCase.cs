using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matchmaking.Application.UseCases.Courts;

public class GetCortsUseCase
{
    private readonly ICourtService _service;
    public GetCortsUseCase(ICourtService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }
    public async Task<IEnumerable<CourtDto>> ExecuteAsync()
    {
        return await _service.GetAllAsync();
    }
    public async Task<CourtDto> ExecuteAsync(Guid id)
    {
        return await _service.GetByIdAsync(id);
    }
}
