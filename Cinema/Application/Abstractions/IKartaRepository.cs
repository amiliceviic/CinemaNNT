using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IKartaRepository : IRepository<Karta>
    {
        Task<bool> SedisteProdatoAsync(int projekcijaId, int sedisteId, CancellationToken ct = default);
        Task<List<int>> GetProdataSedistaAsync(int projekcijaId, CancellationToken ct = default);
        Task<List<Karta>> GetZaKupcaAsync(string kupacId, CancellationToken ct = default);
    }
}
