using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.DAL.Entities.Enums;

namespace TicketFlow.DAL.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int EventId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public decimal TotalAmount { get; set; }

        public BookingStatus Status { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public Event Event { get; set; } = null!;

        public ICollection<BookingItem> Items { get; set; }
            = new List<BookingItem>();
    }
}
