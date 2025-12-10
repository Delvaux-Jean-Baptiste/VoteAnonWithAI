using Microsoft.AspNetCore.Mvc;
using VoteAnonWithAI.Domain.Commands.Vote;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VoteAnonWithAI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoteController : ControllerBase
    {
        private readonly IVoteRepository _voteRepository;

        public VoteController(IVoteRepository voteRepository)
        {
            _voteRepository = voteRepository;
        }

        // GET: api/Vote
        [HttpGet]
        public IActionResult Get()
        {
            GetAllVotesQuery request = new GetAllVotesQuery();
            var requestResult = _voteRepository.Execute(request);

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
                return NotFound("No votes found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Vote/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid vote ID");
            }

            GetVoteByIdQuery request = new GetVoteByIdQuery(id);
            var requestResult = _voteRepository.Execute(request);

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
                return NotFound($"Vote with ID {id} not found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Vote/option/5
        [HttpGet("option/{pollOptionId}")]
        public IActionResult GetByPollOptionId(int pollOptionId)
        {
            if (pollOptionId <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            GetVotesByPollOptionIdQuery request = new GetVotesByPollOptionIdQuery(pollOptionId);
            var requestResult = _voteRepository.Execute(request);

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
                return NotFound($"No votes found for poll option ID {pollOptionId}");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Vote/option/5/count
        [HttpGet("option/{pollOptionId}/count")]
        public IActionResult GetVoteCount(int pollOptionId)
        {
            if (pollOptionId <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            GetVoteCountByPollOptionIdQuery request = new GetVoteCountByPollOptionIdQuery(pollOptionId);
            var requestResult = _voteRepository.Execute(request);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return Ok(new { pollOptionId, voteCount = requestResult.Content });
        }

        // POST: api/Vote/cast
        [HttpPost("cast")]
        public IActionResult CastVote([FromBody] CastVoteCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid vote data");
            }

            if (command.UserId <= 0)
            {
                return BadRequest("Invalid user ID");
            }

            if (command.PollOptionId <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            var requestResult = _voteRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check for specific error types
                if (requestResult.ErrorMessage?.Contains("Poll option not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("not active") == true)
                {
                    return BadRequest(requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("closed") == true)
                {
                    return BadRequest(requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("does not have permission") == true)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, requestResult.ErrorMessage);
                }
                if (requestResult.ErrorMessage?.Contains("already voted") == true)
                {
                    return Conflict(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return CreatedAtAction(nameof(Get), new { id = command.PollOptionId }, new { /*voteId = command.VoteId,*/ userId = command.UserId, pollOptionId = command.PollOptionId });
        }

        // DELETE: api/Vote/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid vote ID");
            }

            DeleteVoteCommand command = new DeleteVoteCommand(id);
            var requestResult = _voteRepository.Execute(command);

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

        // DELETE: api/Vote/option/5
        [HttpDelete("option/{pollOptionId}")]
        public IActionResult DeleteByOption(int pollOptionId)
        {
            if (pollOptionId <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            DeleteVotesByOptionCommand command = new DeleteVotesByOptionCommand(pollOptionId);
            var requestResult = _voteRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return NoContent();
        }
    }
}
