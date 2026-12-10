using Application.Auth;
using Application.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ISender _sender;

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("registracija")]
        public async Task<IActionResult> Registracija(RegistracijaCommand command, CancellationToken ct)
        {
            var id = await _sender.Send(command, ct);
            return StatusCode(StatusCodes.Status201Created, new { id });
        }

        [HttpPost("prijava")]
        public async Task<ActionResult<TokenDto>> Prijava(PrijavaCommand command, CancellationToken ct)
            => Ok(await _sender.Send(command, ct));
    }
}
