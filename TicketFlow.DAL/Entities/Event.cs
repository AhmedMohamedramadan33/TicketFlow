using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using TicketFlow.DAL.Entities.Enums;

namespace TicketFlow.DAL.Entities
{
    public class Event
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public EventStatus Status { get; set; }

        public ICollection<TicketType> TicketTypes { get; set; }
            = new List<TicketType>();

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();
    }
}
