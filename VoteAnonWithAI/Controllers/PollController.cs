using Microsoft.AspNetCore.Mvc;
using VoteAnonWithAI.Domain.Commands.Poll;
using VoteAnonWithAI.Domain.Queries;
using VoteAnonWithAI.Domain.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VoteAnonWithAI.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollController : ControllerBase
    {
        private readonly IPollRepository _pollRepository;

        public PollController(IPollRepository pollRepository)
        {
            _pollRepository = pollRepository;
        }

        // GET: api/Poll
        [HttpGet]
        public IActionResult Get()
        {
            GetAllPollsQuery request = new GetAllPollsQuery();
            var requestResult = _pollRepository.Execute(request);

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
                return NotFound("No polls found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Poll/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            GetPollByIdQuery request = new GetPollByIdQuery(id);
            var requestResult = _pollRepository.Execute(request);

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
                return NotFound($"Poll with ID {id} not found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Poll/active
        [HttpGet("active")]
        public IActionResult GetActive()
        {
            GetActivePollsQuery request = new GetActivePollsQuery();
            var requestResult = _pollRepository.Execute(request);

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
                return NotFound("No active polls found");
            }

            return Ok(requestResult.Content);
        }

        // GET: api/Poll/open
        [HttpGet("open")]
        public IActionResult GetOpen()
        {
            GetOpenPollsQuery request = new GetOpenPollsQuery();
            var requestResult = _pollRepository.Execute(request);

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
                return NotFound("No open polls found");
            }

            return Ok(requestResult.Content);
        }

        // POST: api/Poll
        [HttpPost]
        public IActionResult Post([FromBody] AddPollCommand command)
        {
            if (command == null)
            {
                return BadRequest("Invalid poll data");
            }

            if (string.IsNullOrWhiteSpace(command.Title))
            {
                return BadRequest("Poll title is required");
            }

            // Validate closes_at is in the future if provided
            if (command.ClosesAt.HasValue && command.ClosesAt.Value < DateTime.Now)
            {
                return BadRequest("Poll closing date must be in the future");
            }

            var requestResult = _pollRepository.Execute(command);

            if (requestResult == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "Service unavailable");
            }

            if (requestResult.IsFailure)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, requestResult.ErrorMessage);
            }

            return CreatedAtAction(nameof(Get), new { title = command.Title }, command);
        }

        // PUT: api/Poll/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UpdatePollCommand command)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            if (command == null)
            {
                return BadRequest("Invalid poll data");
            }

            if (command.PollId != id)
            {
                return BadRequest("Poll ID mismatch");
            }

            if (string.IsNullOrWhiteSpace(command.Title))
            {
                return BadRequest("Poll title is required");
            }

            // Validate closes_at is in the future if provided
            if (command.ClosesAt.HasValue && command.ClosesAt.Value < DateTime.Now)
            {
                return BadRequest("Poll closing date must be in the future");
            }

            var requestResult = _pollRepository.Execute(command);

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

        // DELETE: api/Poll/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid poll ID");
            }

            DeletePollCommand command = new DeletePollCommand(id);
            var requestResult = _pollRepository.Execute(command);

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
