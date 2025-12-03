using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Users
{
    public class GetUserByIdUseCase
    {
        private readonly IUserService _service;

        public GetUserByIdUseCase(IUserService service)
        {
            _service = service;
        }

        public async Task<UserDto?> ExecuteAsync(Guid id)
        {
            return await _service.GetByIdAsync(id);
        }
    }
}
