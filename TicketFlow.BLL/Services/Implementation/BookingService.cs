using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.BookingDto;
using TicketFlow.Common.ResultDto;
using TicketFlow.DAL.Entities;
using TicketFlow.DAL.Entities.Enums;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.BLL.Services.Implementation
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateBookingDto>
           _createBookingValidator;
        public BookingService(IUnitOfWork unitOfWork, IValidator<CreateBookingDto> createBookingValidator)
        {
            _unitOfWork = unitOfWork;
            _createBookingValidator = createBookingValidator;
        }

        public async Task<ResultDto<BookingGetDto>> CreateAsync(
            CreateBookingDto dto,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var validatedto = await _createBookingValidator.ValidateAsync(dto, cancellationToken);
            if (!validatedto.IsValid)
            {
                var errors = validatedto.Errors
       .Select(error => error.ErrorMessage)
       .Distinct()
       .ToList();

                return ResultDto<BookingGetDto>.Fail(
                    "Validation failed.",
                    errors);
            }
            // 1. Get Event
            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    dto.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Event not found.");
            }

            // 2. Validate Event
            if (eventEntity.Status != EventStatus.Published)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "This event is not available for booking.");
            }

            if (eventEntity.StartDate <= DateTime.UtcNow)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "This event has already started.");
            }

            // 3. Group + Order Items
            var requestedItems = dto.Items
                .GroupBy(x => x.TicketTypeId)
                .Select(group => new
                {
                    TicketTypeId = group.Key,
                    Quantity = group.Sum(x => x.Quantity)
                })
                .OrderBy(x => x.TicketTypeId)
                .ToList();

            // 4. Empty Booking Protection
            if (requestedItems.Count == 0)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Booking must contain at least one ticket.");
            }

            // 5. Validate Quantity After Grouping
            if (requestedItems.Any(x => x.Quantity <= 0))
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Ticket quantity must be greater than zero.");
            }

            // 6. Get Ticket Type IDs
            var ticketTypeIds = requestedItems
                .Select(x => x.TicketTypeId)
                .ToList();

            // 7. Get Ticket Types
            var ticketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    x =>
                        ticketTypeIds.Contains(x.Id) &&
                        x.EventId == dto.EventId,
                    cancellationToken);

            // 8. Validate Ticket Types
            if (ticketTypes.Count != ticketTypeIds.Count)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "One or more ticket types are invalid for this event.");
            }

            // 9. Convert List to Dictionary
            var ticketTypeDictionary = ticketTypes
                .ToDictionary(x => x.Id);

            // 10. Calculate Total Amount
            decimal totalAmount = 0;

            foreach (var item in requestedItems)
            {
                if (!ticketTypeDictionary.TryGetValue(
                        item.TicketTypeId,
                        out var ticketType))
                {
                    return ResultDto<BookingGetDto>.Fail(
                        "One or more ticket types are invalid.");
                }

                totalAmount +=
                    ticketType.Price * item.Quantity;
            }

            // 11. Begin Transaction
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // 12. Reserve Tickets
                foreach (var item in requestedItems)
                {
                    var reserved =
                        await _unitOfWork.TicketInventory
                            .TryReserveAsync(
                                item.TicketTypeId,
                                item.Quantity,
                                cancellationToken);

                    if (!reserved)
                    {
                        await transaction.RollbackAsync(
                            cancellationToken);

                        return ResultDto<BookingGetDto>.Fail(
                            "Not enough tickets available.");
                    }
                }

                // 13. Create Booking
                var now = DateTime.UtcNow;

                var booking = new Booking
                {
                    UserId = userId,
                    EventId = dto.EventId,
                    CreatedAt = now,
                    ExpiresAt = now.AddMinutes(10),
                    TotalAmount = totalAmount,
                    Status = BookingStatus.Pending
                };

                await _unitOfWork
                    .Repository<Booking>()
                    .AddAsync(
                        booking,
                        cancellationToken);

                // 14. Create Booking Items
                var bookingItems = new List<BookingItem>();

                foreach (var item in requestedItems)
                {
                    if (!ticketTypeDictionary.TryGetValue(
                            item.TicketTypeId,
                            out var ticketType))
                    {
                        await transaction.RollbackAsync(
                            cancellationToken);

                        return ResultDto<BookingGetDto>.Fail(
                            "One or more ticket types are invalid.");
                    }

                    var bookingItem = new BookingItem
                    {
                        Booking = booking,
                        TicketTypeId = ticketType.Id,
                        Quantity = item.Quantity,
                        UnitPrice = ticketType.Price
                    };

                    bookingItems.Add(bookingItem);

                    await _unitOfWork
                        .Repository<BookingItem>()
                        .AddAsync(
                            bookingItem,
                            cancellationToken);
                }

                // 15. Save Changes
                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                // 16. Commit
                await transaction.CommitAsync(
                    cancellationToken);

                // 17. Build Response
                var result = new BookingGetDto
                {
                    Id = booking.Id,
                    EventName = eventEntity.Name,
                    CreatedAt = booking.CreatedAt,
                    ExpiresAt = booking.ExpiresAt,
                    TotalAmount = booking.TotalAmount,
                    Status = booking.Status.ToString(),

                    Items = bookingItems
                        .Select(item =>
                        {
                            var ticketType =
                                ticketTypeDictionary[
                                    item.TicketTypeId];

                            return new BookingItemGetDto
                            {
                                TicketTypeName =
                                    ticketType.Name,

                                Quantity =
                                    item.Quantity,

                                UnitPrice =
                                    item.UnitPrice,

                                TotalPrice =
                                    item.Quantity *
                                    item.UnitPrice
                            };
                        })
                        .ToList()
                };

                // 18. Return Success
                return ResultDto<BookingGetDto>.Ok(
                    result,
                    "Booking created successfully.");
            }
            catch
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                throw;
            }
        }
        public async Task<ResultDto> CancelAsync(
    int bookingId,
    string userId,
    CancellationToken cancellationToken = default)
        {
            // 1. Get Booking
            var booking = await _unitOfWork
                .Repository<Booking>()
                .GetByIdAsync(
                    bookingId,
                    cancellationToken);

            if (booking is null)
            {
                return ResultDto.Fail(
                    "Booking not found.");
            }

            // 2. Make sure the booking belongs to the current user
            if (booking.UserId != userId)
            {
                return ResultDto.Fail(
                    "You are not allowed to cancel this booking.");
            }

            // 3. Booking must be Pending
            if (booking.Status != BookingStatus.Pending)
            {
                return ResultDto.Fail(
                    "Only pending bookings can be cancelled.");
            }

            // 4. Get Booking Items
            var bookingItems = await _unitOfWork
                .Repository<BookingItem>()
                .GetAllAsync(
                    x => x.BookingId == bookingId,
                    cancellationToken);

            if (bookingItems.Count == 0)
            {
                return ResultDto.Fail(
                    "Booking contains no items.");
            }

            // 5. Begin Transaction
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // 6. Release reserved tickets
                foreach (var item in bookingItems)
                {
                    var released =
                        await _unitOfWork.TicketInventory
                            .TryReleaseAsync(
                                item.TicketTypeId,
                                item.Quantity,
                                cancellationToken);

                    if (!released)
                    {
                        await transaction.RollbackAsync(
                            cancellationToken);

                        return ResultDto.Fail(
                            "Failed to release tickets.");
                    }
                }

                // 7. Change booking status
                booking.Status = BookingStatus.Cancelled;

                _unitOfWork
                    .Repository<Booking>()
                    .Update(booking);

                // 8. Save
                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                // 9. Commit
                await transaction.CommitAsync(
                    cancellationToken);

                // 10. Return success
                return ResultDto.Ok(
                    "Booking cancelled successfully.");
            }
            catch
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                throw;
            }
        }
        public async Task<ResultDto> ExpireAsync(
    int bookingId,
    CancellationToken cancellationToken = default)
        {
            // 1. Get Booking
            var booking = await _unitOfWork
                .Repository<Booking>()
                .GetByIdAsync(
                    bookingId,
                    cancellationToken);

            if (booking is null)
            {
                return ResultDto.Fail(
                    "Booking not found.");
            }

            // 2. Make sure booking is still pending
            if (booking.Status != BookingStatus.Pending)
            {
                return ResultDto.Fail(
                    "Only pending bookings can expire.");
            }

            // 3. Check expiration time
            if (booking.ExpiresAt > DateTime.UtcNow)
            {
                return ResultDto.Fail(
                    "Booking has not expired yet.");
            }

            // 4. Get Booking Items
            var bookingItems = await _unitOfWork
                .Repository<BookingItem>()
                .GetAllAsync(
                    x => x.BookingId == bookingId,
                    cancellationToken);

            if (bookingItems.Count == 0)
            {
                return ResultDto.Fail(
                    "Booking contains no items.");
            }

            // 5. Begin Transaction
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // 6. Release reserved tickets
                foreach (var item in bookingItems)
                {
                    var released =
                        await _unitOfWork.TicketInventory
                            .TryReleaseAsync(
                                item.TicketTypeId,
                                item.Quantity,
                                cancellationToken);

                    if (!released)
                    {
                        await transaction.RollbackAsync(
                            cancellationToken);

                        return ResultDto.Fail(
                            "Failed to release tickets.");
                    }
                }

                // 7. Change status
                booking.Status = BookingStatus.Expired;

                _unitOfWork
                    .Repository<Booking>()
                    .Update(booking);

                // 8. Save
                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                // 9. Commit
                await transaction.CommitAsync(
                    cancellationToken);

                // 10. Return success
                return ResultDto.Ok(
                    "Booking expired successfully.");
            }
            catch
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                throw;
            }
        }

        public async Task<ResultDto<BookingGetDto>> GetByIdAsync(
    int bookingId,
    string userId,
    CancellationToken cancellationToken = default)
        {
            // 1. Validate booking id
            if (bookingId <= 0)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Invalid booking id.");
            }

            // 2. Validate user id
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Invalid user.");
            }

            // 3. Get booking
            var booking = await _unitOfWork
                .Repository<Booking>()
                .GetByIdAsync(
                    bookingId,
                    cancellationToken);

            // 4. Check booking exists and belongs to current user
            if (booking is null || booking.UserId != userId)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Booking not found.");
            }

            // 5. Get event
            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    booking.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Event not found.");
            }

            // 6. Get booking items
            var bookingItems = await _unitOfWork
                .Repository<BookingItem>()
                .GetAllAsync(
                    item => item.BookingId == booking.Id,
                    cancellationToken);

            if (bookingItems.Count == 0)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "Booking contains no items.");
            }

            // 7. Get distinct ticket type ids
            var ticketTypeIds = bookingItems
                .Select(item => item.TicketTypeId)
                .Distinct()
                .ToList();

            // 8. Get ticket types
            var ticketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    ticketType => ticketTypeIds.Contains(ticketType.Id),
                    cancellationToken);

            // 9. Make sure all ticket types exist
            if (ticketTypes.Count != ticketTypeIds.Count)
            {
                return ResultDto<BookingGetDto>.Fail(
                    "One or more ticket types were not found.");
            }

            // 10. Convert ticket types to dictionary
            var ticketTypeDictionary = ticketTypes
                .ToDictionary(ticketType => ticketType.Id);

            // 11. Map booking to BookingGetDto
            var result = new BookingGetDto
            {
                Id = booking.Id,

                EventName = eventEntity.Name,

                CreatedAt = booking.CreatedAt,

                ExpiresAt = booking.ExpiresAt,

                TotalAmount = booking.TotalAmount,

                Status = booking.Status.ToString(),

                Items = bookingItems
                    .Select(item =>
                    {
                        var ticketType =
                            ticketTypeDictionary[item.TicketTypeId];

                        return new BookingItemGetDto
                        {
                            TicketTypeName = ticketType.Name,

                            Quantity = item.Quantity,

                            UnitPrice = item.UnitPrice,

                            TotalPrice =
                                item.Quantity * item.UnitPrice
                        };
                    })
                    .ToList()
            };

            // 12. Return result
            return ResultDto<BookingGetDto>.Ok(
                result,
                "Booking retrieved successfully.");
        }
        public async Task<ResultDto<List<BookingGetDto>>> GetMyBookingsAsync(
    string userId,
    CancellationToken cancellationToken = default)
        {
            // 1. Validate user id
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultDto<List<BookingGetDto>>.Fail(
                    "Invalid user.");
            }

            // 2. Get user's bookings
            var bookings = await _unitOfWork
                .Repository<Booking>()
                .GetAllAsync(
                    booking => booking.UserId == userId,
                    cancellationToken);

            // 3. Return empty list if user has no bookings
            if (bookings.Count == 0)
            {
                return ResultDto<List<BookingGetDto>>.Ok(
                    new List<BookingGetDto>(),
                    "No bookings found.");
            }

            // 4. Get distinct event ids
            var eventIds = bookings
                .Select(booking => booking.EventId)
                .Distinct()
                .ToList();

            // 5. Get all related events in one query
            var events = await _unitOfWork
                .Repository<Event>()
                .GetAllAsync(
                    eventEntity => eventIds.Contains(eventEntity.Id),
                    cancellationToken);

            if (events.Count != eventIds.Count)
            {
                return ResultDto<List<BookingGetDto>>.Fail(
                    "One or more events were not found.");
            }

            // 6. Get booking ids
            var bookingIds = bookings
                .Select(booking => booking.Id)
                .ToList();

            // 7. Get all booking items in one query
            var bookingItems = await _unitOfWork
                .Repository<BookingItem>()
                .GetAllAsync(
                    item => bookingIds.Contains(item.BookingId),
                    cancellationToken);

            if (bookingItems.Count == 0)
            {
                return ResultDto<List<BookingGetDto>>.Fail(
                    "Bookings contain no items.");
            }

            // 8. Group items by booking id
            var itemsByBookingId = bookingItems
                .GroupBy(item => item.BookingId)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList());

            // 9. Make sure every booking has items
            var bookingWithoutItems = bookings.Any(
                booking => !itemsByBookingId.ContainsKey(booking.Id));

            if (bookingWithoutItems)
            {
                return ResultDto<List<BookingGetDto>>.Fail(
                    "One or more bookings contain no items.");
            }

            // 10. Get distinct ticket type ids
            var ticketTypeIds = bookingItems
                .Select(item => item.TicketTypeId)
                .Distinct()
                .ToList();

            // 11. Get all ticket types in one query
            var ticketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    ticketType => ticketTypeIds.Contains(ticketType.Id),
                    cancellationToken);

            if (ticketTypes.Count != ticketTypeIds.Count)
            {
                return ResultDto<List<BookingGetDto>>.Fail(
                    "One or more ticket types were not found.");
            }

            // 12. Convert events to dictionary
            var eventDictionary = events
                .ToDictionary(eventEntity => eventEntity.Id);

            // 13. Convert ticket types to dictionary
            var ticketTypeDictionary = ticketTypes
                .ToDictionary(ticketType => ticketType.Id);

            // 14. Map bookings to DTOs
            var result = bookings
                .OrderByDescending(booking => booking.CreatedAt)
                .Select(booking =>
                {
                    var eventEntity =
                        eventDictionary[booking.EventId];

                    var currentBookingItems =
                        itemsByBookingId[booking.Id];

                    return new BookingGetDto
                    {
                        Id = booking.Id,

                        EventName = eventEntity.Name,

                        CreatedAt = booking.CreatedAt,

                        ExpiresAt = booking.ExpiresAt,

                        TotalAmount = booking.TotalAmount,

                        Status = booking.Status.ToString(),

                        Items = currentBookingItems
                            .Select(item =>
                            {
                                var ticketType =
                                    ticketTypeDictionary[
                                        item.TicketTypeId];

                                return new BookingItemGetDto
                                {
                                    TicketTypeName =
                                        ticketType.Name,

                                    Quantity =
                                        item.Quantity,

                                    UnitPrice =
                                        item.UnitPrice,

                                    TotalPrice =
                                        item.Quantity *
                                        item.UnitPrice
                                };
                            })
                            .ToList()
                    };
                })
                .ToList();

            // 15. Return result
            return ResultDto<List<BookingGetDto>>.Ok(
                result,
                "Bookings retrieved successfully.");
        }
    }
}
