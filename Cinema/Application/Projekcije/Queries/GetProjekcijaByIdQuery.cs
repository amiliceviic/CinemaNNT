using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Queries
{
    public record GetProjekcijaByIdQuery(int Id) : IRequest<ProjekcijaDto>;

    public class GetProjekcijaByIdQueryHandler : IRequestHandler<GetProjekcijaByIdQuery, ProjekcijaDto>
    {
        private readonly IUnitOfWork _uow;

        public GetProjekcijaByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProjekcijaDto> Handle(GetProjekcijaByIdQuery request, CancellationToken ct)
        {
            var projekcija = await _uow.Projekcije.GetSaDetaljimaAsync(request.Id, ct)
                ?? throw new NotFoundException($"Projekcija sa Id {request.Id} ne postoji.");

            return ProjekcijaDto.Iz(projekcija);
        }
    }
}
