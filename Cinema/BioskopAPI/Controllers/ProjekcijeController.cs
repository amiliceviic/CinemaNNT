using Application.Projekcije;
using Application.Projekcije.Commands;
using Application.Projekcije.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Auth;
using Microsoft.AspNetCore.Authorization;

namespace CinemaAPI.Controllers
{
    [Route("api/projekcije")]
    [ApiController]
    public class ProjekcijeController : ControllerBase
    {
        private readonly ISender _sender;

        public ProjekcijeController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProjekcijaDto>>> Pretrazi(
            [FromQuery] DateTime? datum, [FromQuery] int? filmId, CancellationToken ct)
            => Ok(await _sender.Send(new GetProjekcijeQuery(datum, filmId), ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProjekcijaDto>> GetById(int id, CancellationToken ct)
            => Ok(await _sender.Send(new GetProjekcijaByIdQuery(id), ct));

        [HttpGet("{id:int}/slobodna-mesta")]
        public async Task<ActionResult<SlobodnaMestaDto>> SlobodnaMesta(int id, CancellationToken ct)
            => Ok(await _sender.Send(new GetSlobodnaMestaQuery(id), ct));

        [HttpPost]
        [Authorize(Roles = Uloge.Admin)]
        public async Task<IActionResult> Create(CreateProjekcijaCommand command, CancellationToken ct)
        {
            var id = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
    }
}
