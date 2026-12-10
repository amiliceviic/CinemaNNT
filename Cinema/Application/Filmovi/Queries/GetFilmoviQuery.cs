using Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi.Queries
{
    public record GetFilmoviQuery : IRequest<List<FilmDto>>;

    public class GetFilmoviQueryHandler : IRequestHandler<GetFilmoviQuery, List<FilmDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetFilmoviQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<FilmDto>> Handle(GetFilmoviQuery request, CancellationToken ct)
        {
            var filmovi = await _uow.Filmovi.GetAllAsync(ct);

            return filmovi
                .OrderBy(f => f.Naziv)
                .Select(f => new FilmDto(f.Id, f.Naziv, f.TrajanjeMinuta, f.Opis))
                .ToList();
        }
    }
}
