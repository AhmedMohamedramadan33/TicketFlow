using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace TicketFlow.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        ITicketInventoryRepository TicketInventory { get; }
        IGenericRepository<T> Repository<T>()
            where T : class;

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<IDbContextTransaction> BeginTransactionAsync(
         CancellationToken cancellationToken = default);
    }
}
