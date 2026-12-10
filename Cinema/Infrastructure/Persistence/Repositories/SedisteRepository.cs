using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class SedisteRepository : Repository<Sediste>, ISedisteRepository
    {
        public SedisteRepository(CinemaDbContext context) : base(context)
        {
        }

        public Task<List<Sediste>> GetZaSaluAsync(int salaId, CancellationToken ct = default)
            => Set.Where(s => s.SalaId == salaId)
                  .OrderBy(s => s.Red)
                  .ThenBy(s => s.Broj)
                  .ToListAsync(ct);
    }
}
