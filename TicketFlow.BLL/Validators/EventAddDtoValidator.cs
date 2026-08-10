using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.EventDto;

namespace TicketFlow.BLL.Validators
{
    public class EventAddDtoValidator : AbstractValidator<EventAddDto>
    {
        public EventAddDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Event name is required.")
                .MaximumLength(200)
                .WithMessage("Event name cannot exceed 200 characters.");

            RuleFor(x => x.StartDate)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("Start date must be in the future.");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be greater than start date.");
        }
    }
}
