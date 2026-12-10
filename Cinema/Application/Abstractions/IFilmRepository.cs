using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IFilmRepository : IRepository<Film>
    {
        Task<bool> ImaProjekcijaAsync(int filmId, CancellationToken ct = default);
    }
}
