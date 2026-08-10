using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.BookingDto
{
    public class BookingGetDto
    {
        public int Id { get; set; }

        public string EventName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public List<BookingItemGetDto> Items { get; set; } = new();
    }

    public class BookingItemGetDto
    {
        public string TicketTypeName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
