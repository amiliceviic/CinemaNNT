using Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public static class DbSeeder
    {
        private const int BrojSala = 8;
        private const int RedovaPoSali = 12;
        private const int SedistaPoRedu = 15;
        private const int VipRedova = 2;
        private const decimal VipDoplata = 300m;
        private const int BrojDana = 14;

        private static readonly TimeSpan[] Termini =
        [
            new(12, 0, 0), 
            new(14, 30, 0),
            new(17, 0, 0), 
            new(19, 30, 0), 
            new(22, 0, 0)
        ];

        public static async Task SeedAsync(CinemaDbContext db, CancellationToken ct = default)
        {
            if (await db.Filmovi.AnyAsync(ct)) return;
            DodajPodatke(db);
            await db.SaveChangesAsync(ct);
        }

        public static void Seed(CinemaDbContext db)
        {
            if (db.Filmovi.Any()) return;
            DodajPodatke(db);
            db.SaveChanges();
        }

        private static void DodajPodatke(CinemaDbContext db)
        {
            var filmovi = NapraviFilmove();
            var sale = NapraviSale();
            db.Filmovi.AddRange(filmovi);
            db.Sale.AddRange(sale);
            db.Projekcije.AddRange(NapraviProjekcije(filmovi, sale));
        }

        private static List<Film> NapraviFilmove() =>
        [
            new() { Naziv = "Poslednji voz za Beograd", TrajanjeMinuta = 118, Opis = "Drama" },
            new() { Naziv = "Senke nad Dunavom", TrajanjeMinuta = 104, Opis = "Triler" },
            new() { Naziv = "Leto u Grockoj", TrajanjeMinuta = 96, Opis = "Komedija" },
            new() { Naziv = "Orbita", TrajanjeMinuta = 135, Opis = "Naučna fantastika" },
            new() { Naziv = "Tiha luka", TrajanjeMinuta = 112, Opis = "Drama" },
            new() { Naziv = "Brza traka", TrajanjeMinuta = 101, Opis = "Akcija" },
            new() { Naziv = "Kuća na kraju ulice", TrajanjeMinuta = 94, Opis = "Horor" },
            new() { Naziv = "Treći potez", TrajanjeMinuta = 127, Opis = "Drama" },
            new() { Naziv = "Mali astronaut", TrajanjeMinuta = 88, Opis = "Animirani" },
            new() { Naziv = "Grad bez sna", TrajanjeMinuta = 122, Opis = "Krimi" },
            new() { Naziv = "Planina", TrajanjeMinuta = 109, Opis = "Avantura" },
            new() { Naziv = "Pet minuta do ponoći", TrajanjeMinuta = 99, Opis = "Triler" },
        ];

        private static List<Sala> NapraviSale()
        {
            var sale = new List<Sala>();
            for (int s = 1; s <= BrojSala; s++)
            {
                var sala = new Sala { Naziv = $"Sala {s}" };
                for (int red = 1; red <= RedovaPoSali; red++)
                {
                    bool vipRed = red > RedovaPoSali - VipRedova;
                    for (int broj = 1; broj <= SedistaPoRedu; broj++)
                    {
                        Sediste sediste = vipRed ? new VipSediste { Red = red, Broj = broj, Doplata = VipDoplata }
                            : new StandardnoSediste { Red = red, Broj = broj };
                        sala.Sedista.Add(sediste);
                    }
                }
                sale.Add(sala);
            }
            return sale;
        }

        private static List<Projekcija> NapraviProjekcije(List<Film> filmovi, List<Sala> sale)
        {
            var projekcije = new List<Projekcija>();
            var prviDan = DateTime.Today.AddDays(1);
            int i = 0;

            for (int dan = 0; dan < BrojDana; dan++)
            {
                foreach (var sala in sale)
                {
                    foreach (var termin in Termini)
                    {
                        projekcije.Add(new Projekcija
                        {
                            Film = filmovi[i % filmovi.Count],
                            Sala = sala,
                            Pocetak = prviDan.AddDays(dan) + termin,
                            OsnovnaCena = termin.Hours >= 19 ? 700m : 550m
                        });
                        i++;
                    }
                }
            }
            return projekcije;
        }
    }
}
