using Application.Exceptions;
using Application.Karte;
using Application.Karte.Commands;
using Application.Karte.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CinemaAPI.Controllers
{
    public record KupovinaZahtev(int ProjekcijaId, int SedisteId);

    [Route("api/karte")]
    [ApiController]
    [Authorize]
    public class KarteController : ControllerBase
    {
        private readonly ISender _sender;

        public KarteController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Kupi(KupovinaZahtev zahtev, CancellationToken ct)
        {
            var command = new KupiKartuCommand(zahtev.ProjekcijaId, zahtev.SedisteId, KupacId());
            var id = await _sender.Send(command, ct);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }

        [HttpGet("moje")]
        public async Task<ActionResult<List<KartaDto>>> Moje(CancellationToken ct)
            => Ok(await _sender.Send(new GetMojeKarteQuery(KupacId()), ct));

        private string KupacId()
            => User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
               ?? throw new UnauthorizedException("Token ne sadrži id korisnika.");
    }
}
