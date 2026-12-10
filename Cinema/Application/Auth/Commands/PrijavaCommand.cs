using Application.Abstractions;
using Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth.Commands
{
    public class PrijavaCommand : IRequest<TokenDto>
    {
        public string Email { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
    }

    public class PrijavaCommandHandler : IRequestHandler<PrijavaCommand, TokenDto>
    {
        private readonly IIdentityService _identity;
        private readonly IJwtTokenGenerator _tokeni;

        public PrijavaCommandHandler(IIdentityService identity, IJwtTokenGenerator tokeni)
        {
            _identity = identity;
            _tokeni = tokeni;
        }

        public async Task<TokenDto> Handle(PrijavaCommand request, CancellationToken ct)
        {
            var korisnik = await _identity.ProveriLozinkuAsync(request.Email, request.Lozinka)
                ?? throw new UnauthorizedException("Pogrešan email ili lozinka.");

            return _tokeni.NapraviToken(korisnik);
        }
    }
}
