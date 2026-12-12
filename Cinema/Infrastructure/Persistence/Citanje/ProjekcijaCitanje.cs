using Application.Abstractions;
using Application.Projekcije;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Citanje
{
    public class ProjekcijaCitanje : IProjekcijaCitanje
    {
        private readonly CinemaDbContext _db;

        public ProjekcijaCitanje(CinemaDbContext db)
        {
            _db = db;
        }

        public async Task<SlobodnaMestaDto?> SlobodnaMestaAsync(int projekcijaId, CancellationToken ct = default)
        {
            var rezultat = await _db.Projekcije
                .AsNoTracking()
                .Where(p => p.Id == projekcijaId)
                .Select(p => new
                {
                    p.Id,
                    Film = p.Film.Naziv,
                    Sala = p.Sala.Naziv,
                    p.Pocetak,
                    Sedista = p.Sala.Sedista
                        .Where(s => !p.Karte.Any(k => k.SedisteId == s.Id))
                        .OrderBy(s => s.Red).ThenBy(s => s.Broj)
                        .Select(s => new SedisteDto(
                            s.Id,
                            s.Red,
                            s.Broj,
                            s is VipSediste ? "VIP" : "Standardno",
                            s is VipSediste ? p.OsnovnaCena + ((VipSediste)s).Doplata : p.OsnovnaCena))
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            return rezultat is null
                ? null
                : new SlobodnaMestaDto(rezultat.Id, rezultat.Film, rezultat.Sala, rezultat.Pocetak,
                    rezultat.Sedista.Count, rezultat.Sedista);
        }
    }
}
