using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.DAL.Repositories.Implementation
{
    public class TicketInventoryRepository : ITicketInventoryRepository
    {
        private readonly AppDbContext _context;

        public TicketInventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> TryReserveAsync(
            int ticketTypeId,
            int quantity,
            CancellationToken cancellationToken = default)
        {
            if (quantity <= 0)
                return false;

            var affectedRows = await _context.TicketTypes
                .Where(x =>
                    x.Id == ticketTypeId &&
                    x.AvailableQuantity >= quantity)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            x => x.AvailableQuantity,
                            x => x.AvailableQuantity - quantity),
                    cancellationToken);

            return affectedRows == 1;
        }

        public async Task<bool> TryReleaseAsync(
            int ticketTypeId,
            int quantity,
            CancellationToken cancellationToken = default)
        {
            if (quantity <= 0)
                return false;

            var affectedRows = await _context.TicketTypes
                .Where(x =>
                    x.Id == ticketTypeId &&
                    x.AvailableQuantity + quantity <= x.TotalQuantity)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            x => x.AvailableQuantity,
                            x => x.AvailableQuantity + quantity),
                    cancellationToken);

            return affectedRows == 1;
        }
    }
}
