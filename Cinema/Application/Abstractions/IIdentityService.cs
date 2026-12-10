using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public record KorisnikInfo(string Id, string Email, IList<string> Uloge);

    public interface IIdentityService
    {
        Task<string> RegistrujAsync(string email, string lozinka, string ime, string prezime);

        Task<KorisnikInfo?> ProveriLozinkuAsync(string email, string lozinka);
    }
}
