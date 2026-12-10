using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije
{
    public record ProjekcijaDto(int Id, int FilmId, string Film, int SalaId, string Sala, DateTime Pocetak, decimal OsnovnaCena)
    {
        public static ProjekcijaDto Iz(Projekcija p)
            => new(p.Id, p.FilmId, p.Film.Naziv, p.SalaId, p.Sala.Naziv, p.Pocetak, p.OsnovnaCena);
    }

    public record SedisteDto(int Id, int Red, int Broj, string Tip, decimal Cena);

    public record SlobodnaMestaDto(int ProjekcijaId, string Film, string Sala, DateTime Pocetak, int BrojSlobodnih,
        List<SedisteDto> Sedista);
}
