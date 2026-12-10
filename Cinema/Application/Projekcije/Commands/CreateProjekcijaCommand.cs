using Application.Abstractions;
using Application.Exceptions;
using Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Commands
{
    public class CreateProjekcijaCommand : IRequest<int>
    {
        public int FilmId { get; set; }
        public int SalaId { get; set; }
        public DateTime Pocetak { get; set; }
        public decimal OsnovnaCena { get; set; }
    }

    public class CreateProjekcijaCommandHandler : IRequestHandler<CreateProjekcijaCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public CreateProjekcijaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(CreateProjekcijaCommand request, CancellationToken ct)
        {
            var film = await _uow.Filmovi.GetByIdAsync(request.FilmId, ct)
                ?? throw new NotFoundException($"Film sa Id {request.FilmId} ne postoji.");

            _ = await _uow.Sale.GetByIdAsync(request.SalaId, ct)
                ?? throw new NotFoundException($"Sala sa Id {request.SalaId} ne postoji.");

            var kraj = request.Pocetak.AddMinutes(film.TrajanjeMinuta);

            if (await _uow.Projekcije.PostojiPreklapanjeAsync(request.SalaId, request.Pocetak, kraj, ct))
            {
                throw new ConflictException("Sala je u tom terminu zauzeta drugom projekcijom.");
            }

            var projekcija = new Projekcija
            {
                FilmId = request.FilmId,
                SalaId = request.SalaId,
                Pocetak = request.Pocetak,
                OsnovnaCena = request.OsnovnaCena
            };

            _uow.Projekcije.Add(projekcija);
            await _uow.SaveChangesAsync(ct);

            return projekcija.Id;
        }
    }
}
