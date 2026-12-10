using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth.Commands
{
    public class RegistracijaCommandValidator : AbstractValidator<RegistracijaCommand>
    {
        public RegistracijaCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije ispravan.")
                .MaximumLength(256);

            RuleFor(x => x.Lozinka)
                .MinimumLength(8).WithMessage("Lozinka mora imati najmanje 8 karaktera.");

            RuleFor(x => x.Ime)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(100);

            RuleFor(x => x.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(100);
        }
    }
}
