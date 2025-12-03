using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(UserDto dto);
        Task<UserDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<UserDto>> GetAllAsync();
    }
}