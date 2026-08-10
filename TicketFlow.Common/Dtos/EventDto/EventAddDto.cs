using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.EventDto
{
    public class EventUpdateDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
