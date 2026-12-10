using Application.Abstractions;
using Application.Exceptions;
using Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Queries
{
    public record GetSlobodnaMestaQuery(int ProjekcijaId) : IRequest<SlobodnaMestaDto>;

    public class GetSlobodnaMestaQueryHandler : IRequestHandler<GetSlobodnaMestaQuery, SlobodnaMestaDto>
    {
        private readonly IUnitOfWork _uow;

        public GetSlobodnaMestaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SlobodnaMestaDto> Handle(GetSlobodnaMestaQuery request, CancellationToken ct)
        {
            var projekcija = await _uow.Projekcije.GetSaDetaljimaAsync(request.ProjekcijaId, ct)
                ?? throw new NotFoundException($"Projekcija sa Id {request.ProjekcijaId} ne postoji.");

            var sedista = await _uow.Sedista.GetZaSaluAsync(projekcija.SalaId, ct);

            var prodata = (await _uow.Karte.GetProdataSedistaAsync(projekcija.Id, ct)).ToHashSet();

            var slobodna = sedista
                .Where(s => !prodata.Contains(s.Id))
                .Select(s => new SedisteDto(
                    s.Id,
                    s.Red,
                    s.Broj,
                    s is VipSediste ? "VIP" : "Standardno",
                    s.CenaZa(projekcija)))
                .ToList();

            return new SlobodnaMestaDto(
                projekcija.Id,
                projekcija.Film.Naziv,
                projekcija.Sala.Naziv,
                projekcija.Pocetak,
                slobodna.Count,
                slobodna);
        }
    }
}
