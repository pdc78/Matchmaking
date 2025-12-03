using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.Interfaces
{
    public interface ICourtService
    {
        Task<CourtDto> CreateAsync(CourtDto dto);
        Task<CourtDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<CourtDto>> GetAllAsync();
    }
}