using System.Collections.Generic;
using System.Threading.Tasks;

namespace Matchmaking.Application.UseCases.Courts;

public class GetssCourtsUseCase
{
    private readonly ICourtService _service;

    public GetssCourtsUseCase(ICourtService service)
    {
        _service = service ?? throw new System.ArgumentNullException(nameof(service));
    }

    public async Task<IEnumerable<CourtDto>> ExecuteAsync()
    {
        return await _service.GetAllAsync();
    }
}