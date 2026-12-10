using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface ISedisteRepository : IRepository<Sediste>
    {
        Task<List<Sediste>> GetZaSaluAsync(int salaId, CancellationToken ct = default);
    }
}
