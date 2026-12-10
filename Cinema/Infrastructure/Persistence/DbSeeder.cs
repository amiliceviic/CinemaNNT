using Application.Auth;
using Domain;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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

        public const string AdminEmail = "admin@bioskop.rs";
        public const string AdminLozinka = "Admin123!";
        public const int BrojTestKupaca = 100;
        public const string LozinkaTestKupaca = "Test123!";

        private static readonly TimeSpan[] Termini =
        [
            new(12, 0, 0), new(14, 30, 0), new(17, 0, 0), new(19, 30, 0), new(22, 0, 0)
        ];

        public static async Task SeedAsync(CinemaDbContext db, CancellationToken ct = default)
        {
            if (!await db.Filmovi.AnyAsync(ct)) DodajPodatke(db);
            if (!await db.Users.AnyAsync(ct)) DodajKorisnike(db);
            await db.SaveChangesAsync(ct);
        }

        public static void Seed(CinemaDbContext db)
        {
            if (!db.Filmovi.Any()) DodajPodatke(db);
            if (!db.Users.Any()) DodajKorisnike(db);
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

        private static void DodajKorisnike(CinemaDbContext db)
        {
            var adminUloga = new IdentityRole(Uloge.Admin) { NormalizedName = Uloge.Admin.ToUpperInvariant() };
            var kupacUloga = new IdentityRole(Uloge.Kupac) { NormalizedName = Uloge.Kupac.ToUpperInvariant() };
            db.Roles.AddRange(adminUloga, kupacUloga);

            var hasher = new PasswordHasher<ApplicationUser>();

            var admin = NapraviKorisnika(AdminEmail, "Admin", "Bioskopa");
            admin.PasswordHash = hasher.HashPassword(admin, AdminLozinka);
            db.Users.Add(admin);
            db.UserRoles.Add(new IdentityUserRole<string> { UserId = admin.Id, RoleId = adminUloga.Id });

            var hesTestLozinke = hasher.HashPassword(new ApplicationUser(), LozinkaTestKupaca);

            for (int i = 1; i <= BrojTestKupaca; i++)
            {
                var kupac = NapraviKorisnika($"kupac{i:000}@test.rs", "Test", $"Kupac {i}");
                kupac.PasswordHash = hesTestLozinke;
                db.Users.Add(kupac);
                db.UserRoles.Add(new IdentityUserRole<string> { UserId = kupac.Id, RoleId = kupacUloga.Id });
            }
        }

        private static ApplicationUser NapraviKorisnika(string email, string ime, string prezime) => new()
        {
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            Ime = ime,
            Prezime = prezime
        };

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
                        Sediste sediste = vipRed
                            ? new VipSediste { Red = red, Broj = broj, Doplata = VipDoplata }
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
