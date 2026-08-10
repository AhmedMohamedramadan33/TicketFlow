using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.BookingDto;

namespace TicketFlow.BLL.Validators
{
    public class CreateBookingDtoValidator
     : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingDtoValidator()
        {
            RuleFor(x => x.EventId)
                .GreaterThan(0)
                .WithMessage("Event is required.");

            RuleFor(x => x.Items)
                .NotEmpty()
                .WithMessage("At least one ticket is required.");

            RuleForEach(x => x.Items)
                .SetValidator(new CreateBookingItemDtoValidator());
        }
    }

    public class CreateBookingItemDtoValidator
        : AbstractValidator<CreateBookingItemDto>
    {
        public CreateBookingItemDtoValidator()
        {
            RuleFor(x => x.TicketTypeId)
                .GreaterThan(0)
                .WithMessage("Ticket type is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than zero.");
        }
    }
}
