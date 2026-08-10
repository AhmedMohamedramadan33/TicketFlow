using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.BLL.Services.Interfaces;
using TicketFlow.Common.Dtos.EventDto;
using TicketFlow.Common.ResultDto;
using TicketFlow.DAL.Entities;
using TicketFlow.DAL.Entities.Enums;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.BLL.Services.Implementation
{
    public class EventService : IEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<EventAddDto> _addValidator;
        private readonly IValidator<EventUpdateDto> _updateValidator;

        public EventService(IUnitOfWork unitOfWork, IValidator<EventAddDto> addValidator, IValidator<EventUpdateDto> updateValidator)
        {
            _unitOfWork = unitOfWork;
            _addValidator = addValidator;
            _updateValidator = updateValidator;
        }

        public async Task<ResultDto<EventGetDto>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto<EventGetDto>.Fail(
                    "Event not found.");
            }

            return ResultDto<EventGetDto>.Ok(
                MapToGetDto(eventEntity));
        }

        public async Task<ResultDto<List<EventGetDto>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var events = await _unitOfWork
                .Repository<Event>()
                .GetAllAsync(
                    cancellationToken: cancellationToken);

            var result = events
                .Select(MapToGetDto)
                .ToList();

            return ResultDto<List<EventGetDto>>.Ok(result);
        }

        public async Task<ResultDto<EventGetDto>> AddAsync(
            EventAddDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _addValidator.ValidateAsync(
                dto,
                cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return ResultDto<EventGetDto>.Fail(
                    "Validation failed.",
                    errors);
            }
            var normalizedName = dto.Name.Trim();

            var duplicateEvents = await _unitOfWork
                .Repository<Event>()
                .GetAllAsync(
                    x => x.Name == normalizedName,
                    cancellationToken);

            if (duplicateEvents.Count > 0)
            {
                return ResultDto<EventGetDto>.Fail(
                    "An event with the same name already exists.");
            }
            var eventEntity = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,

                Status = EventStatus.Draft
            };

            await _unitOfWork
                .Repository<Event>()
                .AddAsync(
                    eventEntity,
                    cancellationToken);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto<EventGetDto>.Ok(
                MapToGetDto(eventEntity),
                "Event created successfully.");
        }

        public async Task<ResultDto<EventGetDto>> UpdateAsync(
            int id,
            EventUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _updateValidator.ValidateAsync(
                dto,
                cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();
            }
         var normalizedName = dto.Name.Trim();

            var duplicateEvents = await _unitOfWork
                .Repository<Event>()
                .GetAllAsync(
                    x => x.Id != id &&
                         x.Name == normalizedName,
                    cancellationToken);

            if (duplicateEvents.Count > 0)
            {
                return ResultDto<EventGetDto>.Fail(
                    "An event with the same name already exists.");
            }
            var eventEntity = await _unitOfWork
                    .Repository<Event>()
                    .GetByIdAsync(
                        id,
                        cancellationToken);

                if (eventEntity is null)
                {
                    return ResultDto<EventGetDto>.Fail(
                        "Event not found.");
                }

                // Cancelled events cannot be updated
                if (eventEntity.Status == EventStatus.Cancelled)
                {
                    return ResultDto<EventGetDto>.Fail(
                        "Cancelled event cannot be updated.");
                }

                eventEntity.Name = dto.Name;
                eventEntity.Description = dto.Description;
                eventEntity.StartDate = dto.StartDate;
                eventEntity.EndDate = dto.EndDate;

                _unitOfWork
                    .Repository<Event>()
                    .Update(eventEntity);

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                return ResultDto<EventGetDto>.Ok(
                    MapToGetDto(eventEntity),
                    "Event updated successfully.");
            }
        

        public async Task<ResultDto> ChangeStatusAsync(
            int id,
            EventStatusDto dto,
            CancellationToken cancellationToken = default)
        {
            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto.Fail(
                    "Event not found.");
            }

            var newStatus = (EventStatus)dto.Status;

            // Current status → New status
            switch (eventEntity.Status)
            {
                case EventStatus.Draft:

                    if (newStatus == EventStatus.Published)
                    {
                        eventEntity.Status = EventStatus.Published;
                    }
                    else if (newStatus == EventStatus.Cancelled)
                    {
                        eventEntity.Status = EventStatus.Cancelled;
                    }
                    else
                    {
                        return ResultDto.Fail(
                            "Invalid status transition.");
                    }

                    break;

                case EventStatus.Published:

                    if (newStatus == EventStatus.Cancelled)
                    {
                        eventEntity.Status = EventStatus.Cancelled;
                    }
                    else
                    {
                        return ResultDto.Fail(
                            "Invalid status transition.");
                    }

                    break;

                case EventStatus.Cancelled:

                    return ResultDto.Fail(
                        "Cancelled event cannot change status.");

                default:

                    return ResultDto.Fail(
                        "Invalid current event status.");
            }

            _unitOfWork
                .Repository<Event>()
                .Update(eventEntity);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto.Ok(
                $"Event status changed to {eventEntity.Status}.");
        }

        public async Task<ResultDto> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var eventEntity = await _unitOfWork
                .Repository<Event>()
                .GetByIdAsync(
                    id,
                    cancellationToken);

            if (eventEntity is null)
            {
                return ResultDto.Fail(
                    "Event not found.");
            }

            // Don't delete an event that is already published
            if (eventEntity.Status == EventStatus.Published)
            {
                return ResultDto.Fail(
                    "Published event cannot be deleted.");
            }

            _unitOfWork
                .Repository<Event>()
                .Delete(eventEntity);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return ResultDto.Ok(
                "Event deleted successfully.");
        }

        private static EventGetDto MapToGetDto(
            Event eventEntity)
        {
            return new EventGetDto
            {
                Id = eventEntity.Id,
                Name = eventEntity.Name,
                Description = eventEntity.Description,
                StartDate = eventEntity.StartDate,
                EndDate = eventEntity.EndDate,
                Status = eventEntity.Status.ToString()
            };
        }
    }
}