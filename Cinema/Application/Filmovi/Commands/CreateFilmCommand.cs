using Application.Abstractions;
using Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi.Commands
{
    public class CreateFilmCommand : IRequest<int>
    {
        public string Naziv { get; set; } = string.Empty;
        public int TrajanjeMinuta { get; set; }
        public string? Opis { get; set; }
    }

    public class CreateFilmCommandHandler : IRequestHandler<CreateFilmCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public CreateFilmCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(CreateFilmCommand request, CancellationToken ct)
        {
            var film = new Film
            {
                Naziv = request.Naziv,
                TrajanjeMinuta = request.TrajanjeMinuta,
                Opis = request.Opis
            };

            _uow.Filmovi.Add(film);
            await _uow.SaveChangesAsync(ct);

            return film.Id;
        }
    }
}
