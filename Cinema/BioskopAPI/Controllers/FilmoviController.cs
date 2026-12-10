using Application.Filmovi;
using Application.Filmovi.Commands;
using Application.Filmovi.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Auth;
using Microsoft.AspNetCore.Authorization;

namespace CinemaAPI.Controllers
{
    [Route("api/filmovi")]
    [ApiController]
    public class FilmoviController : ControllerBase
    {
        private readonly ISender _sender;

        public FilmoviController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<ActionResult<List<FilmDto>>> GetAll(CancellationToken ct)
            => Ok(await _sender.Send(new GetFilmoviQuery(), ct));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FilmDto>> GetById(int id, CancellationToken ct)
            => Ok(await _sender.Send(new GetFilmByIdQuery(id), ct));

        [HttpPost]
        [Authorize(Roles = Uloge.Admin)]
        public async Task<IActionResult> Create(CreateFilmCommand command, CancellationToken ct)
        {
            var id = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = Uloge.Admin)]
        public async Task<IActionResult> Update(int id, UpdateFilmCommand command, CancellationToken ct)
        {
            command.Id = id;
            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Uloge.Admin)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new DeleteFilmCommand(id), ct);
            return NoContent();
        }
    }
}
