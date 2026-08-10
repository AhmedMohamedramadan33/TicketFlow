using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.TicketTypeDto
{
    public class TicketTypeGetDto
    {
        public int Id { get; set; }

        public string EventName { get; set; }
            = string.Empty;

        public string Name { get; set; }
            = string.Empty;

        public decimal Price { get; set; }

        public int TotalQuantity { get; set; }

        public int AvailableQuantity { get; set; }
    }
}
