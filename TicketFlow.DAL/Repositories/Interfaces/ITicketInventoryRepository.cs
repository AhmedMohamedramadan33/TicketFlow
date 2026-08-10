using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.DAL.Repositories.Interfaces
{
    public interface ITicketInventoryRepository
    {
        Task<bool> TryReserveAsync(
            int ticketTypeId,
            int quantity,
            CancellationToken cancellationToken = default);

        Task<bool> TryReleaseAsync(
            int ticketTypeId,
            int quantity,
            CancellationToken cancellationToken = default);
    }
}
