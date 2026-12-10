using Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly CinemaDbContext Context;
        protected readonly DbSet<T> Set;

        public Repository(CinemaDbContext context)
        {
            Context = context;
            Set = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
            => await Set.FindAsync(new object[] { id }, ct);

        public Task<List<T>> GetAllAsync(CancellationToken ct = default)
            => Set.ToListAsync(ct);

        public void Add(T entity) => Set.Add(entity);

        public void Remove(T entity) => Set.Remove(entity);
    }
}
