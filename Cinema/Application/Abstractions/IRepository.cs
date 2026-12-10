using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<T>> GetAllAsync(CancellationToken ct = default);
        void Add(T entity);
        void Remove(T entity);
    }
}
