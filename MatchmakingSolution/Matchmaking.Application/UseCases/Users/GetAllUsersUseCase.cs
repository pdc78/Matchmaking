using Matchmaking.Application.Interfaces;
using Matchmaking.Domain.Dtos;

namespace Matchmaking.Application.UseCases.Users
{
    public class GetAllUsersUseCase
    {
        private readonly IUserService _userService;

        public GetAllUsersUseCase(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IEnumerable<UserDto>> ExecuteAsync()
        {
            return await _userService.GetAllAsync();
        }
    }
}
