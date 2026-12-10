using Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Queries
{
    public record GetProjekcijeQuery(DateTime? Datum, int? FilmId) : IRequest<List<ProjekcijaDto>>;

    public class GetProjekcijeQueryHandler : IRequestHandler<GetProjekcijeQuery, List<ProjekcijaDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetProjekcijeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ProjekcijaDto>> Handle(GetProjekcijeQuery request, CancellationToken ct)
        {
            var projekcije = await _uow.Projekcije.PretraziAsync(request.Datum, request.FilmId, ct);
            return projekcije.Select(ProjekcijaDto.Iz).ToList();
        }
    }
}
