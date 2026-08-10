using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.TicketTypeDto
{
    public class TicketTypeAddDto
    {
        public int EventId { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public decimal Price { get; set; }

        public int TotalQuantity { get; set; }
    }
}
