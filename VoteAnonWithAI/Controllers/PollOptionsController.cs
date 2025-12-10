using Microsoft.AspNetCore.Mvc;
using VoteAnonWithAI.Domain.Commands.PollOption;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VoteAnonWithAI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollOptionController : ControllerBase
    {
        private readonly IPollOptionRepository _pollOptionRepository;

        public PollOptionController(IPollOptionRepository pollOptionRepository)
        {
            _pollOptionRepository = pollOptionRepository;
        }

        // GET: api/PollOption
        [HttpGet]
        public IActionResult Get()
        {
            GetAllPollOptionsQuery request = new GetAllPollOptionsQuery();
            var requestResult = _pollOptionRepository.Execute(request);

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
                return NotFound("No poll options found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/PollOption/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            GetPollOptionByIdQuery request = new GetPollOptionByIdQuery(id);
            var requestResult = _pollOptionRepository.Execute(request);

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
                return NotFound($"Poll option with ID {id} not found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/PollOption/poll/5
        [HttpGet("poll/{pollId}")]
        public IActionResult GetByPollId(int pollId)
        {
            if (pollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            GetPollOptionsByPollIdQuery request = new GetPollOptionsByPollIdQuery(pollId);
            var requestResult = _pollOptionRepository.Execute(request);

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
                return NotFound($"No poll options found for poll ID {pollId}");
            }

            return Ok(requestResult.Content);
        }

        // POST: api/PollOption
        [HttpPost]
        public IActionResult Post([FromBody] AddPollOptionCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid poll option data");
            }

            if (command.PollId <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            if (string.IsNullOrWhiteSpace(command.OptionText))
            {
                return BadRequest("Option text is required");
            }

            if (command.DisplayOrder < 0)
            {
                return BadRequest("Display order must be non-negative");
            }

            var requestResult = _pollOptionRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                // Check if it's a poll not found error
                if (requestResult.ErrorMessage?.Contains("Poll not found") == true)
                {
                    return NotFound(requestResult.ErrorMessage);
                }
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return CreatedAtAction(nameof(Get), new { id = command.OptionText }, command);
        }

        // PUT: api/PollOption/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UpdatePollOptionCommand command)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            if (command == null)
            {
                return BadRequest("Invalid poll option data");
            }

            if (command.OptionId != id)
            {
                return BadRequest("Poll option ID mismatch");
            }

            if (string.IsNullOrWhiteSpace(command.OptionText))
            {
                return BadRequest("Option text is required");
            }

            if (command.DisplayOrder < 0)
            {
                return BadRequest("Display order must be non-negative");
            }

            var requestResult = _pollOptionRepository.Execute(command);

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

        // DELETE: api/PollOption/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll option ID");
            }

            DeletePollOptionCommand command = new DeletePollOptionCommand(id);
            var requestResult = _pollOptionRepository.Execute(command);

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
