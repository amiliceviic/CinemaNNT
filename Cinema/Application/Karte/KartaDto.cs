using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Karte
{
    public record KartaDto(int Id, int ProjekcijaId, string Film, string Sala, DateTime Pocetak, int Red, int Broj,
        string Tip, decimal Cena, DateTime VremeKupovine)
    {
        public static KartaDto Iz(Karta k) => new(
            k.Id,
            k.ProjekcijaId,
            k.Projekcija.Film.Naziv,
            k.Projekcija.Sala.Naziv,
            k.Projekcija.Pocetak,
            k.Sediste.Red,
            k.Sediste.Broj,
            k.Sediste is VipSediste ? "VIP" : "Standardno",
            k.Cena,
            k.VremeKupovine);
    }
}
