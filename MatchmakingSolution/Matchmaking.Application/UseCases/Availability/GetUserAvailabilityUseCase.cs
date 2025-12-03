using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Availability
{
    public class GetUserAvailabilityUseCase
    {
        private readonly IAvailabilityService _service;

        public GetUserAvailabilityUseCase(IAvailabilityService service)
        {
            _service = service;
        }

        public async Task<IEnumerable<AvailabilityDto>> ExecuteAsync(Guid userId)
        {
            return await _service.GetUserAvailabilityAsync(userId);
        }
    }
}