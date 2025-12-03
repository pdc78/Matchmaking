using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;
using Matchmaking.Domain.Entities;
using Matchmaking.Domain.Interfaces;

namespace Matchmaking.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserDto> CreateAsync(UserDto dto)
        {
            var entity = new User(
                id: Guid.NewGuid(),
                name: dto.Name
            );

            await _repo.AddAsync(entity);

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name
            };
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name
            });
        }
    }
}