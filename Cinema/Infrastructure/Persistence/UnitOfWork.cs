using Application.Abstractions;
using Infrastructure.Persistence.Repositories;
using Application.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CinemaDbContext _context;

        public UnitOfWork(CinemaDbContext context)
        {
            _context = context;

            Filmovi = new FilmRepository(context);
            Sale = new SalaRepository(context);
            Sedista = new SedisteRepository(context);
            Projekcije = new ProjekcijaRepository(context);
            Karte = new KartaRepository(context);
        }

        public IFilmRepository Filmovi { get; }
        public ISalaRepository Sale { get; }
        public ISedisteRepository Sedista { get; }
        public IProjekcijaRepository Projekcije { get; }
        public IKartaRepository Karte { get; }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new DuplikatException("Upis bi prekršio jedinstveni indeks.", ex);
            }
        }
    }
}
