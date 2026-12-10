using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi
{
    public record FilmDto(int Id, string Naziv, int TrajanjeMinuta, string? Opis);
}
