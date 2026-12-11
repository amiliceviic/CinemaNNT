using Application.Abstractions;
using Application.Exceptions;
using Domain;
using MediatR;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Karte.Commands
{
    public record KupiKartuCommand(int ProjekcijaId, int SedisteId, string KupacId) : IRequest<int>;

    public class KupiKartuCommandHandler : IRequestHandler<KupiKartuCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public KupiKartuCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(KupiKartuCommand request, CancellationToken ct)
        {
            var projekcija = await _uow.Projekcije.GetByIdAsync(request.ProjekcijaId, ct)
                ?? throw new NotFoundException($"Projekcija sa id {request.ProjekcijaId} ne postoji.");

            if (projekcija.Pocetak <= DateTime.Now)
            {
                throw new ConflictException("Projekcija je već počela, karte se više ne prodaju.");
            }

            var sediste = await _uow.Sedista.GetByIdAsync(request.SedisteId, ct)
                ?? throw new NotFoundException($"Sedište sa id {request.SedisteId} ne postoji.");

            if (sediste.SalaId != projekcija.SalaId)
            {
                throw new ValidationException(new[]
                {
                new ValidationFailure(nameof(request.SedisteId), "Sedište nije u sali u kojoj je projekcija.")
            });
            }

            if (await _uow.Karte.SedisteProdatoAsync(request.ProjekcijaId, request.SedisteId, ct))
                throw new ConflictException("Sedište je već prodato za ovu projekciju.");

            var karta = new Karta
            {
                ProjekcijaId = projekcija.Id,
                SedisteId = sediste.Id,
                KupacId = request.KupacId,
                Cena = sediste.CenaZa(projekcija),
                VremeKupovine = DateTime.Now
            };

            _uow.Karte.Add(karta);
            await _uow.SaveChangesAsync(ct);

            return karta.Id;
        }
    }
}
