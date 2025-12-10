using Microsoft.AspNetCore.Mvc;
using VoteAnonWithAI.Domain.Commands.UserPollPermission;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VoteAnonWithAI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPollPermissionController : ControllerBase
    {
        private readonly IUserPollPermissionRepository _userPollPermissionRepository;

        public UserPollPermissionController(IUserPollPermissionRepository userPollPermissionRepository)
        {
            _userPollPermissionRepository = userPollPermissionRepository;
        }

        // GET: api/UserPollPermission
        [HttpGet]
        public IActionResult Get()
        {
            GetAllUserPollPermissionsQuery request = new GetAllUserPollPermissionsQuery();
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound("No user poll permissions found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/UserPollPermission/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid permission ID");
            }

            GetUserPollPermissionByIdQuery request = new GetUserPollPermissionByIdQuery(id);
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound($"Permission with ID {id} not found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/UserPollPermission/user/5
        [HttpGet("user/{userId}")]
        public IActionResult GetByUserId(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            GetPermissionsByUserIdQuery request = new GetPermissionsByUserIdQuery(userId);
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound($"No permissions found for user ID {userId}");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/UserPollPermission/poll/5
        [HttpGet("poll/{pollId}")]
        public IActionResult GetByPollId(int pollId)
        {
            if (pollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            GetPermissionsByPollIdQuery request = new GetPermissionsByPollIdQuery(pollId);
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound($"No permissions found for poll ID {pollId}");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/UserPollPermission/user/5/poll/10
        [HttpGet("user/{userId}/poll/{pollId}")]
        public IActionResult GetUserPollPermission(int userId, int pollId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (pollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            GetUserPollPermissionQuery request = new GetUserPollPermissionQuery(userId, pollId);
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound($"No permission found for user ID {userId} and poll ID {pollId}");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/UserPollPermission/eligibility/user/5/poll/10
        [HttpGet("eligibility/user/{userId}/poll/{pollId}")]
        public IActionResult CheckVotingEligibility(int userId, int pollId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (pollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            CheckVotingEligibilityQuery request = new CheckVotingEligibilityQuery(userId, pollId);
            var requestResult = _userPollPermissionRepository.Execute(request);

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
                return NotFound($"Could not check eligibility for user ID {userId} and poll ID {pollId}");
            }

            return Ok(requestResult.Content);
        }

        // POST: api/UserPollPermission/grant
        [HttpPost("grant")]
        public IActionResult GrantPermission([FromBody] GrantPollPermissionCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid permission data");
            }

            if (command.UserId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (command.PollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            var requestResult = _userPollPermissionRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check for specific errors
                if (requestResult.ErrorMessage?.Contains("User not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("Poll not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("already exists") == true)
                {
                    return Conflict(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return CreatedAtAction(nameof(GetUserPollPermission),
                new { userId = command.UserId, pollId = command.PollId },
                command);
        }

        // DELETE: api/UserPollPermission/revoke
        [HttpDelete("revoke")]
        public IActionResult RevokePermission([FromQuery] int userId, [FromQuery] int pollId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (pollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            RevokePollPermissionCommand command = new RevokePollPermissionCommand(userId, pollId);
            var requestResult = _userPollPermissionRepository.Execute(command);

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

        // PUT: api/UserPollPermission/mark-voted
        [HttpPut("mark-voted")]
        public IActionResult MarkAsVoted([FromBody] MarkUserAsVotedCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid command data");
            }

            if (command.UserId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (command.PollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            var requestResult = _userPollPermissionRepository.Execute(command);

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
