using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class KartaRepository : Repository<Karta>, IKartaRepository
    {
        public KartaRepository(CinemaDbContext context) : base(context)
        {
        }

        public Task<bool> SedisteProdatoAsync(int projekcijaId, int sedisteId, CancellationToken ct = default)
            => Set.AnyAsync(k => k.ProjekcijaId == projekcijaId && k.SedisteId == sedisteId, ct);

        public Task<List<int>> GetProdataSedistaAsync(int projekcijaId, CancellationToken ct = default)
            => Set.Where(k => k.ProjekcijaId == projekcijaId)
                  .Select(k => k.SedisteId)
                  .ToListAsync(ct);

        public Task<List<Karta>> GetZaKupcaAsync(string kupacId, CancellationToken ct = default)
            => Set.Include(k => k.Projekcija).ThenInclude(p => p.Film)
                  .Include(k => k.Projekcija).ThenInclude(p => p.Sala)
                  .Include(k => k.Sediste)
                  .Where(k => k.KupacId == kupacId)
                  .OrderByDescending(k => k.VremeKupovine)
                  .ToListAsync(ct);
    }
}
