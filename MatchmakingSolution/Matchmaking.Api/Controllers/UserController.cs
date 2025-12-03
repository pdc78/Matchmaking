using Matchmaking.Application.UseCases.Users;
using Matchmaking.Domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matchmaking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly CreateUserUseCase _createUserUseCase;
        private readonly GetUserByIdUseCase _getUserByIdUseCase;
        private readonly GetAllUsersUseCase _getAllUsersUseCase;

        public UserController(
            CreateUserUseCase createUserUseCase,
            GetUserByIdUseCase getUserByIdUseCase,
            GetAllUsersUseCase getAllUsersUseCase)
        {
            _createUserUseCase = createUserUseCase;
            _getUserByIdUseCase = getUserByIdUseCase;
            _getAllUsersUseCase = getAllUsersUseCase;
        }

        // ------------------------------
        // CREATE USER
        // ------------------------------
        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] UserDto dto)
        {
            var createdUser = await _createUserUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }

        // ------------------------------
        // GET A SINGLE USER
        // ------------------------------
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id)
        {
            var user = await _getUserByIdUseCase.ExecuteAsync(id);

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // ------------------------------
        // GET ALL USERS
        // ------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _getAllUsersUseCase.ExecuteAsync();
            return Ok(users);
        }
    }
}
