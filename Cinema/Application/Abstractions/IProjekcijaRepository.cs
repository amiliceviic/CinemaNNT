using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IProjekcijaRepository : IRepository<Projekcija>
    {
        Task<Projekcija?> GetSaDetaljimaAsync(int id, CancellationToken ct = default);
        Task<List<Projekcija>> PretraziAsync(DateTime? datum, int? filmId, CancellationToken ct = default);
        Task<bool> PostojiPreklapanjeAsync(int salaId, DateTime pocetak, DateTime kraj, CancellationToken ct = default);
    }
}
