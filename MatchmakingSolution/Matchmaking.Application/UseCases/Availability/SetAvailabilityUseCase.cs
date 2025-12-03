using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Availability
{
    public class SetAvailabilityUseCase
    {
        private readonly IAvailabilityService _service;

        public SetAvailabilityUseCase(IAvailabilityService service)
        {
            _service = service;
        }

        public async Task ExecuteAsync(AvailabilityDto dto)
        {
            await _service.CreateAvailabilityAsync(dto);
        }
    }
}