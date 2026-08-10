using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.EventDto;

namespace TicketFlow.BLL.Validators
{
    public class EventUpdateDtoValidator
       : AbstractValidator<EventUpdateDto>
    {
        public EventUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Event name is required.")
                .MaximumLength(200)
                .WithMessage(
                    "Event name cannot exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage(
                    "Event description cannot exceed 2000 characters.");

            RuleFor(x => x.StartDate)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage(
                    "Start date must be in the future.");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage(
                    "End date must be greater than start date.");
        }
    }
}
