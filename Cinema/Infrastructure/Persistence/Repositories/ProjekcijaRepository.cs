using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class ProjekcijaRepository : Repository<Projekcija>, IProjekcijaRepository
    {
        public ProjekcijaRepository(CinemaDbContext context) : base(context)
        {
        }

        public Task<Projekcija?> GetSaDetaljimaAsync(int id, CancellationToken ct = default)
            => Set.Include(p => p.Film)
                  .Include(p => p.Sala)
                  .FirstOrDefaultAsync(p => p.Id == id, ct);

        public Task<List<Projekcija>> PretraziAsync(DateTime? datum, int? filmId, CancellationToken ct = default)
        {
            IQueryable<Projekcija> upit = Set.Include(p => p.Film).Include(p => p.Sala);

            if (datum.HasValue)
            {
                var dan = datum.Value.Date;
                upit = upit.Where(p => p.Pocetak >= dan && p.Pocetak < dan.AddDays(1));
            }

            if (filmId.HasValue)
            {
                upit = upit.Where(p => p.FilmId == filmId.Value);
            }

            return upit.OrderBy(p => p.Pocetak).ToListAsync(ct);
        }

        public Task<bool> PostojiPreklapanjeAsync(int salaId, DateTime pocetak, DateTime kraj, CancellationToken ct = default)
            => Set.AnyAsync(p => p.SalaId == salaId && p.Pocetak < kraj && pocetak < p.Pocetak.AddMinutes(p.Film.TrajanjeMinuta), ct);
    }
}
