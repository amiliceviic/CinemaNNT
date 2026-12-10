using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class FilmRepository : Repository<Film>, IFilmRepository
    {
        public FilmRepository(CinemaDbContext context) : base(context)
        {
        }
        public Task<bool> ImaProjekcijaAsync(int filmId, CancellationToken ct = default)
            => Context.Projekcije.AnyAsync(p => p.FilmId == filmId, ct);
    }
}
