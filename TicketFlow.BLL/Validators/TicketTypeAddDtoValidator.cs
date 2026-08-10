using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.Common.Dtos.TicketTypeDto;

namespace TicketFlow.BLL.Validators
{
    public class TicketTypeAddDtoValidator
        : AbstractValidator<TicketTypeAddDto>
    {
        public TicketTypeAddDtoValidator()
        {
            RuleFor(x => x.EventId)
                .GreaterThan(0)
                .WithMessage(
                    "Event is required.");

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
