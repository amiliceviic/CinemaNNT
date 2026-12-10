using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth
{
    public record TokenDto(string AccessToken, DateTime IsticeUtc, string Email, IList<string> Uloge);
}
