using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.BookingDto
{
    public class CreateBookingDto
    {
        public int EventId { get; set; }

        public List<CreateBookingItemDto> Items { get; set; } = new();
    }

    public class CreateBookingItemDto
    {
        public int TicketTypeId { get; set; }

        public int Quantity { get; set; }
    }
}
