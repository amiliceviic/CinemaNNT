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
        private readonly IProjekcijaCitanje _citanje;

        public GetSlobodnaMestaQueryHandler(IProjekcijaCitanje citanje)
        {
            _citanje = citanje;
        }

        public async Task<SlobodnaMestaDto> Handle(GetSlobodnaMestaQuery request, CancellationToken ct)
        {
            return await _citanje.SlobodnaMestaAsync(request.ProjekcijaId, ct)
                ?? throw new NotFoundException($"Projekcija sa id {request.ProjekcijaId} ne postoji.");
        }
    }
}
