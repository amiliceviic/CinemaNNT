using Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Sale.Queries
{
    public record GetSaleQuery : IRequest<List<SalaDto>>;

    public class GetSaleQueryHandler : IRequestHandler<GetSaleQuery, List<SalaDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetSaleQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<SalaDto>> Handle(GetSaleQuery request, CancellationToken ct)
        {
            var sale = await _uow.Sale.GetAllAsync(ct);

            return sale
                .OrderBy(s => s.Id)
                .Select(s => new SalaDto(s.Id, s.Naziv))
                .ToList();
        }
    }
}
