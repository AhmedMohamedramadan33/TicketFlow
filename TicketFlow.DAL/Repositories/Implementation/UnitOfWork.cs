using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using TicketFlow.DAL.Repositories.Interfaces;

namespace TicketFlow.DAL.Repositories.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private readonly Dictionary<Type, object> _repositories = new();
        private ITicketInventoryRepository? _ticketInventory;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public ITicketInventoryRepository TicketInventory =>
         _ticketInventory ??=
        new TicketInventoryRepository(_context);

        public IGenericRepository<T> Repository<T>()
            where T : class
        {
            var type = typeof(T);

            if (_repositories.TryGetValue(type, out var repository))
            {
                return (IGenericRepository<T>)repository;
            }

            var newRepository = new GenericRepository<T>(_context);

            _repositories[type] = newRepository;

            return newRepository;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync(
       CancellationToken cancellationToken = default)
        {
            return await _context.Database.BeginTransactionAsync(
                cancellationToken);
        }
    }
}
