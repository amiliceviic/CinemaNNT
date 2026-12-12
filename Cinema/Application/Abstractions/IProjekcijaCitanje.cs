using Application.Projekcije;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IProjekcijaCitanje
    {
        Task<SlobodnaMestaDto?> SlobodnaMestaAsync(int projekcijaId, CancellationToken ct = default);
    }
}
