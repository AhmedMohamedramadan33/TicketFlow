using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace TicketFlow.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T>
     where T : class
    {
        Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<T>> GetAllAsync(
           Expression<Func<T, bool>>? predicate = null,
           CancellationToken cancellationToken = default);


        Task AddAsync(
            T entity,
            CancellationToken cancellationToken = default);

        void Update(T entity);

        void Delete(T entity);
    }
}
