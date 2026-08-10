using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.TicketTypeDto;
using TicketFlow.Common.ResultDto;
using TicketFlow.DAL.Entities;
using TicketFlow.DAL.Entities.Enums;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.BLL.Services.Implementation
{
    public class TicketTypeService
         : ITicketTypeService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IValidator<TicketTypeAddDto>
            _addValidator;

        private readonly IValidator<TicketTypeUpdateDto>
            _updateValidator;

        public TicketTypeService(
            IUnitOfWork unitOfWork,
            IValidator<TicketTypeAddDto> addValidator,
            IValidator<TicketTypeUpdateDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _addValidator = addValidator;
            _updateValidator = updateValidator;
        }
        public async Task<ResultDto<TicketTypeGetDto>> AddAsync(
    TicketTypeAddDto dto,
    CancellationToken cancellationToken = default)
        {
            var validationResult =
                await _addValidator.ValidateAsync(
                    dto,
                    cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToList();

                return ResultDto<TicketTypeGetDto>.Fail(
                    "Validation failed.",
                    errors);
            }

            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    dto.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Event not found.");
            }

            if (eventEntity.Status != EventStatus.Draft)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Ticket types can only be added while the event is in draft.");
            }

            var normalizedName = dto.Name.Trim();

            var duplicateTicketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    ticketType =>
                        ticketType.EventId == dto.EventId &&
                        ticketType.Name == normalizedName,
                    cancellationToken);

            if (duplicateTicketTypes.Count > 0)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "A ticket type with the same name already exists for this event.");
            }

            var ticketType = new TicketType
            {
                EventId = dto.EventId,
                Name = normalizedName,
                Price = dto.Price
            };

            ticketType.InitializeInventory(
                dto.TotalQuantity);

            await _unitOfWork
                .Repository<TicketType>()
                .AddAsync(
                    ticketType,
                    cancellationToken);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto<TicketTypeGetDto>.Ok(
     MapToGetDto(
         ticketType,
         eventEntity.Name),
     "Ticket type created successfully.");
        }
        public async Task<ResultDto<TicketTypeGetDto>> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Invalid ticket type id.");
            }

            var ticketType = await _unitOfWork
                .Repository<TicketType>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (ticketType is null)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Ticket type not found.");
            }

            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    ticketType.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Event not found.");
            }

            var result = MapToGetDto(
                ticketType,
                eventEntity.Name);

            return ResultDto<TicketTypeGetDto>.Ok(result);
        }

        public async Task<ResultDto<List<TicketTypeGetDto>>>
               GetByEventIdAsync(
        int eventId,
        CancellationToken cancellationToken = default)
        {
            if (eventId <= 0)
            {
                return ResultDto<List<TicketTypeGetDto>>.Fail(
                    "Invalid event id.");
            }

            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    eventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<List<TicketTypeGetDto>>.Fail(
                    "Event not found.");
            }

            var ticketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    ticketType =>
                        ticketType.EventId == eventId,
                    cancellationToken);

            var result = ticketTypes
                .OrderBy(ticketType => ticketType.Price)
                .ThenBy(ticketType => ticketType.Name)
                .Select(ticketType =>
                    MapToGetDto(
                        ticketType,
                        eventEntity.Name))
                .ToList();

            return ResultDto<List<TicketTypeGetDto>>.Ok(
                result);
        }
        public async Task<ResultDto<TicketTypeGetDto>> UpdateAsync(
    int id,
    TicketTypeUpdateDto dto,
    CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Invalid ticket type id.");
            }

            var validationResult =
                await _updateValidator.ValidateAsync(
                    dto,
                    cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToList();

                return ResultDto<TicketTypeGetDto>.Fail(
                    "Validation failed.",
                    errors);
            }

            var ticketType = await _unitOfWork
                .Repository<TicketType>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (ticketType is null)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Ticket type not found.");
            }

            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    ticketType.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Event not found.");
            }

            if (eventEntity.Status != EventStatus.Draft)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Ticket types can only be updated while the event is in draft.");
            }

            var normalizedName = dto.Name.Trim();

            var duplicateTicketTypes = await _unitOfWork
                .Repository<TicketType>()
                .GetAllAsync(
                    otherTicketType =>
                        otherTicketType.EventId ==
                            ticketType.EventId &&
                        otherTicketType.Id != id &&
                        otherTicketType.Name ==
                            normalizedName,
                    cancellationToken);

            if (duplicateTicketTypes.Count > 0)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "A ticket type with the same name already exists for this event.");
            }

            var quantityChanged =
                ticketType.TryChangeTotalQuantity(
                    dto.TotalQuantity);

            if (!quantityChanged)
            {
                return ResultDto<TicketTypeGetDto>.Fail(
                    "Total quantity cannot be less than the reserved quantity.");
            }

            ticketType.Name = normalizedName;
            ticketType.Price = dto.Price;

            _unitOfWork
                .Repository<TicketType>()
                .Update(ticketType);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto<TicketTypeGetDto>.Ok(
                MapToGetDto(
                    ticketType,
                    eventEntity.Name),
                "Ticket type updated successfully.");
        }

        public async Task<ResultDto> DeleteAsync(
    int id,
    CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ResultDto.Fail(
                    "Invalid ticket type id.");
            }

            var ticketType = await _unitOfWork
                .Repository<TicketType>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (ticketType is null)
            {
                return ResultDto.Fail(
                    "Ticket type not found.");
            }

            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    ticketType.EventId,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto.Fail(
                    "Event not found.");
            }

            if (eventEntity.Status != EventStatus.Draft)
            {
                return ResultDto.Fail(
                    "Ticket types can only be deleted while the event is in draft.");
            }

            var bookingItems = await _unitOfWork
                .Repository<BookingItem>()
                .GetAllAsync(
                    bookingItem =>
                        bookingItem.TicketTypeId == id,
                    cancellationToken);

            if (bookingItems.Count > 0)
            {
                return ResultDto.Fail(
                    "Ticket type cannot be deleted because it is used in a booking.");
            }

            _unitOfWork
                .Repository<TicketType>()
                .Delete(ticketType);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto.Ok(
                "Ticket type deleted successfully.");
        }
        private static TicketTypeGetDto MapToGetDto(
    TicketType ticketType,
    string eventName)
        {
            return new TicketTypeGetDto
            {
                Id = ticketType.Id,
                EventName = eventName,
                Name = ticketType.Name,
                Price = ticketType.Price,
                TotalQuantity = ticketType.TotalQuantity,
                AvailableQuantity = ticketType.AvailableQuantity
            };
        }


    }
}
