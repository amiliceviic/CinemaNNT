using Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Karte.Queries
{
    public record GetMojeKarteQuery(string KupacId) : IRequest<List<KartaDto>>;

    public class GetMojeKarteQueryHandler : IRequestHandler<GetMojeKarteQuery, List<KartaDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetMojeKarteQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<KartaDto>> Handle(GetMojeKarteQuery request, CancellationToken ct)
        {
            var karte = await _uow.Karte.GetZaKupcaAsync(request.KupacId, ct);
            return karte.Select(KartaDto.Iz).ToList();
        }
    }
}
