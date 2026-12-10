using Application.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth.Commands
{
    public class RegistracijaCommand : IRequest<string>
    {
        public string Email { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
    }

    public class RegistracijaCommandHandler : IRequestHandler<RegistracijaCommand, string>
    {
        private readonly IIdentityService _identity;

        public RegistracijaCommandHandler(IIdentityService identity)
        {
            _identity = identity;
        }

        public Task<string> Handle(RegistracijaCommand request, CancellationToken ct)
            => _identity.RegistrujAsync(request.Email, request.Lozinka, request.Ime, request.Prezime);
    }
}
