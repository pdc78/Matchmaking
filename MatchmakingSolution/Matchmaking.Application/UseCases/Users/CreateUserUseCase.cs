using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Users
{
    public class CreateUserUseCase
    {
        private readonly IUserService _service;

        public CreateUserUseCase(IUserService service)
        {
            _service = service;
        }

        public async Task<UserDto> ExecuteAsync(UserDto dto)
        {
            return await _service.CreateAsync(dto);
        }
    }
}