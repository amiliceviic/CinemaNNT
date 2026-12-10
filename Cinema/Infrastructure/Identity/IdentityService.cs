using Application.Abstractions;
using Application.Auth;
using Application.Exceptions;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<string> RegistrujAsync(string email, string lozinka, string ime, string prezime)
        {
            if (await _userManager.FindByEmailAsync(email) is not null) 
                throw new ConflictException($"Korisnik sa email adresom {email} već postoji.");

            var korisnik = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Ime = ime,
                Prezime = prezime
            };

            var rezultat = await _userManager.CreateAsync(korisnik, lozinka);
            if (!rezultat.Succeeded) 
                throw new ValidationException(rezultat.Errors.Select(e => new ValidationFailure("Lozinka", e.Description)));

            await _userManager.AddToRoleAsync(korisnik, Uloge.Kupac);
            return korisnik.Id;
        }

        public async Task<KorisnikInfo?> ProveriLozinkuAsync(string email, string lozinka)
        {
            var korisnik = await _userManager.FindByEmailAsync(email);
            if (korisnik is null || !await _userManager.CheckPasswordAsync(korisnik, lozinka)) return null;

            var uloge = await _userManager.GetRolesAsync(korisnik);
            return new KorisnikInfo(korisnik.Id, korisnik.Email!, uloge);
        }
    }
}
