using Application.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions
{
    public interface IJwtTokenGenerator
    {
        TokenDto NapraviToken(KorisnikInfo korisnik);
    }
}
