using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IUnitOfWork
    {
        IFilmRepository Filmovi { get; }
        ISalaRepository Sale { get; }
        ISedisteRepository Sedista { get; }
        IProjekcijaRepository Projekcije { get; }
        IKartaRepository Karte { get; }

        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
