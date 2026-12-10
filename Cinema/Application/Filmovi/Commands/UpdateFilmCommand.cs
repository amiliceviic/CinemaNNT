using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.Filmovi.Commands
{
    public class UpdateFilmCommand : IRequest
    {
        [JsonIgnore]
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;
        public int TrajanjeMinuta { get; set; }
        public string? Opis { get; set; }
    }

    public class UpdateFilmCommandHandler : IRequestHandler<UpdateFilmCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateFilmCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(UpdateFilmCommand request, CancellationToken ct)
        {
            var film = await _uow.Filmovi.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException($"Film sa Id {request.Id} ne postoji.");

            film.Naziv = request.Naziv;
            film.TrajanjeMinuta = request.TrajanjeMinuta;
            film.Opis = request.Opis;

            await _uow.SaveChangesAsync(ct);
        }
    }
}
