using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.TicketTypeDto;

namespace TicketFlow.BLL.Validators
{
    public class TicketTypeUpdateDtoValidator
        : AbstractValidator<TicketTypeUpdateDto>
    {
        public TicketTypeUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(
                    "Ticket type name is required.")
                .MaximumLength(100)
                .WithMessage(
                    "Ticket type name cannot exceed 100 characters.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage(
                    "Price cannot be negative.");

            RuleFor(x => x.TotalQuantity)
                .GreaterThan(0)
                .WithMessage(
                    "Total quantity must be greater than zero.");
        }
    }
}
