using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.DAL.Entities.Enums
{
    public enum BookingStatus
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3,
        Expired = 4
    }
}
