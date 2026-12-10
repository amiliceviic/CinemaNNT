using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi.Queries
{
    public record GetFilmByIdQuery(int Id) : IRequest<FilmDto>;

    public class GetFilmByIdQueryHandler : IRequestHandler<GetFilmByIdQuery, FilmDto>
    {
        private readonly IUnitOfWork _uow;

        public GetFilmByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FilmDto> Handle(GetFilmByIdQuery request, CancellationToken ct)
        {
            var film = await _uow.Filmovi.GetByIdAsync(request.Id, ct)
                ?? throw new NotFoundException($"Film sa Id {request.Id} ne postoji.");

            return new FilmDto(film.Id, film.Naziv, film.TrajanjeMinuta, film.Opis);
        }
    }
}
