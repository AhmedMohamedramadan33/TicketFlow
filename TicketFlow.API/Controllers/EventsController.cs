using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.EventDto;

namespace TicketFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        // GET: api/events
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _eventService.GetAllAsync(
                cancellationToken);

            return Ok(result);
        }

        // GET: api/events/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _eventService.GetByIdAsync(
                id,
                cancellationToken);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        // POST: api/events
        [HttpPost]
        public async Task<IActionResult> Add(
            [FromBody] EventAddDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _eventService.AddAsync(
                dto,
                cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // PUT: api/events/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] EventUpdateDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _eventService.UpdateAsync(
                id,
                dto,
                cancellationToken);

            if (!result.Success)
            {
                if (result.Message == "Event not found.")
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        // PATCH: api/events/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(
            int id,
            [FromBody] EventStatusDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _eventService.ChangeStatusAsync(
                id,
                dto,
                cancellationToken);

            if (!result.Success)
            {
                if (result.Message == "Event not found.")
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        // DELETE: api/events/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await _eventService.DeleteAsync(
                id,
                cancellationToken);

            if (!result.Success)
            {
                if (result.Message == "Event not found.")
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
