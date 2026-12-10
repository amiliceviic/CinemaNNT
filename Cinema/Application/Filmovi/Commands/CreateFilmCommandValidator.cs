using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Filmovi.Commands
{
    public class CreateFilmCommandValidator : AbstractValidator<CreateFilmCommand>
    {
        public CreateFilmCommandValidator()
        {
            RuleFor(x => x.Naziv)
                .NotEmpty().WithMessage("Naziv filma je obavezan.")
                .MaximumLength(200).WithMessage("Naziv može imati najviše 200 karaktera.");

            RuleFor(x => x.TrajanjeMinuta)
                .InclusiveBetween(1, 400).WithMessage("Trajanje mora biti između 1 i 400 minuta.");

            RuleFor(x => x.Opis)
                .MaximumLength(2000).WithMessage("Opis može imati najviše 2000 karaktera.");
        }
    }
}
