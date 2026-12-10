using Application.Sale;
using Application.Sale.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAPI.Controllers
{
    [Route("api/sale")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISender _sender;

        public SaleController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<ActionResult<List<SalaDto>>> GetAll(CancellationToken ct)
            => Ok(await _sender.Send(new GetSaleQuery(), ct));
    }
}
