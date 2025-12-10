using Microsoft.AspNetCore.Mvc;
using VoteAnonWithAI.Domain.Entities;
using VoteAnonWithAI.Domain.Commands;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;
using VoteAnonWithAI.Domain.Commands.User;

namespace VoteAnonWithAI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // GET: api/User
        [HttpGet]
        public IActionResult Get()
        {
            GetAllUsersQuery request = new GetAllUsersQuery();
            var requestResult = _userRepository.Execute(request);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            if (requestResult.Content == null || !requestResult.Content.Any())
            {
                return NotFound("No users found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            GetUserByIdQuery request = new GetUserByIdQuery(id);
            var requestResult = _userRepository.Execute(request);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            if (requestResult.Content == null)
            {
                return NotFound($"User with ID {id} not found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/User/email/{email}
        [HttpGet("email/{email}")]
        public IActionResult GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Email cannot be empty");
            }

            GetUserByEmailQuery request = new GetUserByEmailQuery(email);
            var requestResult = _userRepository.Execute(request);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            if (requestResult.Content == null)
            {
                return NotFound($"User with email {email} not found");
            }

            return Ok(requestResult.Content);
        }

        // POST: api/User
        [HttpPost]
        public IActionResult Post([FromBody] AddUserCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid user data");
            }

            if (string.IsNullOrWhiteSpace(command.Email))
            {
                return BadRequest("Email is required");
            }

            var requestResult = _userRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check if it's a duplicate email error
                if (requestResult.ErrorMessage?.Contains("already exists") == true)
                {
                    return Conflict(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return CreatedAtAction(nameof(Get), new { email = command.Email }, command);
        }

        // PUT: api/User/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UpdateUserCommand command)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (command == null)
            {
                return BadRequest("Invalid user data");
            }

            if (command.UserId != id)
            {
                return BadRequest("User ID mismatch");
            }

            if (string.IsNullOrWhiteSpace(command.Email))
            {
                return BadRequest("Email is required");
            }

            var requestResult = _userRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check if it's a duplicate email error
                if (requestResult.ErrorMessage?.Contains("already exists") == true)
                {
                    return Conflict(requestResult.ErrorMessage);
                }
                // Check if it's a not found error
                if (requestResult.ErrorMessage?.Contains("not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return NoContent();
        }

        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            DeleteUserCommand command = new DeleteUserCommand(id);
            var requestResult = _userRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check if it's a not found error
                if (requestResult.ErrorMessage?.Contains("not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return NoContent();
        }
    }
}