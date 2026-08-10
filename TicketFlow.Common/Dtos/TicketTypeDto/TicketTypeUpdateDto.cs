using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.Common.Dtos.TicketTypeDto
{
    public class TicketTypeUpdateDto
    {
        public string Name { get; set; }
            = string.Empty;

        public decimal Price { get; set; }

        public int TotalQuantity { get; set; }
    }
}
