using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.TicketTypeDto;
using TicketFlow.Common.ResultDto;

namespace TicketFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TicketTypesController : ControllerBase
    {
        private readonly ITicketTypeService
            _ticketTypeService;

        public TicketTypesController(
            ITicketTypeService ticketTypeService)
        {
            _ticketTypeService = ticketTypeService;
        }

        // GET: api/tickettypes/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _ticketTypeService
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (!result.Success)
            {
                return HandleFailure(result);
            }

            return Ok(result);
        }

        // GET: api/tickettypes/event/5
        [HttpGet("event/{eventId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByEventId(
            int eventId,
            CancellationToken cancellationToken)
        {
            var result = await _ticketTypeService
                .GetByEventIdAsync(
                    eventId,
                    cancellationToken);

            if (!result.Success)
            {
                return HandleFailure(result);
            }

            return Ok(result);
        }

        // POST: api/tickettypes
        [HttpPost]
        public async Task<IActionResult> Add(
            [FromBody] TicketTypeAddDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _ticketTypeService
                .AddAsync(
                    dto,
                    cancellationToken);

            if (!result.Success)
            {
                return HandleFailure(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.Id },
                result);
        }

        // PUT: api/tickettypes/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TicketTypeUpdateDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _ticketTypeService
                .UpdateAsync(
                    id,
                    dto,
                    cancellationToken);

            if (!result.Success)
            {
                return HandleFailure(result);
            }

            return Ok(result);
        }

        // DELETE: api/tickettypes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _ticketTypeService
                .DeleteAsync(
                    id,
                    cancellationToken);

            if (!result.Success)
            {
                return HandleFailure(result);
            }

            return Ok(result);
        }

        private IActionResult HandleFailure(
            ResultDto result)
        {
            if (result.Message.Contains(
                    "not found",
                    StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(result);
            }

            return BadRequest(result);
        }
    }
}