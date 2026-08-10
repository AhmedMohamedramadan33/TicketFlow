using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.DAL.Entities
{
    public class TicketType
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public int TotalQuantity { get; set; }

        public int AvailableQuantity { get; private set; }

        public Event Event { get; set; } = null!;
        public void InitializeInventory(int totalQuantity)
        {
            if (totalQuantity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(totalQuantity),
                    "Total quantity must be greater than zero.");
            }

            TotalQuantity = totalQuantity;
            AvailableQuantity = totalQuantity;
        }

        public bool TryChangeTotalQuantity(
            int newTotalQuantity)
        {
            if (newTotalQuantity <= 0)
            {
                return false;
            }

            var reservedQuantity =
                TotalQuantity - AvailableQuantity;

            if (newTotalQuantity < reservedQuantity)
            {
                return false;
            }

            TotalQuantity = newTotalQuantity;

            AvailableQuantity =
                newTotalQuantity - reservedQuantity;

            return true;
        }
    } 


}
