using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.BookingDto;
using TicketFlow.Common.ResultDto;

namespace TicketFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService
            _bookingService;

        public BookingsController(
            IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        [HttpPost]
        public async Task<IActionResult> Create(
    [FromBody] CreateBookingDto dto,
    CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    ResultDto.Fail(
                        "User identity was not found."));
            }

            var result = await _bookingService
                .CreateAsync(
                    dto,
                    userId,
                    cancellationToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }
        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(
    int id,
    CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    ResultDto.Fail(
                        "User identity was not found."));
            }

            var result = await _bookingService
                .CancelAsync(
                    id,
                    userId,
                    cancellationToken);

            if (!result.Success)
            {
                if (result.Message == "Booking not found.")
                {
                    return NotFound(result);
                }

                if (result.Message ==
                    "You are not allowed to cancel this booking.")
                {
                    return StatusCode(
                        StatusCodes.Status403Forbidden,
                        result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
    int id,
    CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    ResultDto.Fail(
                        "User identity was not found."));
            }

            var result = await _bookingService
                .GetByIdAsync(
                    id,
                    userId,
                    cancellationToken);

            if (!result.Success)
            {
                if (result.Message == "Invalid booking id.")
                {
                    return BadRequest(result);
                }

                if (result.Message == "Booking not found.")
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }
        [HttpGet("my")]
        public async Task<IActionResult> GetMyBookings(
    CancellationToken cancellationToken)
        {
            // 1. Get current user id from JWT
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            // 2. Validate user identity
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    ResultDto.Fail(
                        "User identity was not found."));
            }

            // 3. Get current user's bookings
            var result = await _bookingService
                .GetMyBookingsAsync(
                    userId,
                    cancellationToken);

            // 4. Handle failure
            if (!result.Success)
            {
                return BadRequest(result);
            }

            // 5. Return bookings
            return Ok(result);
        }
    }
}

