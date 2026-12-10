using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Commands
{
    public class CreateProjekcijaCommandValidator : AbstractValidator<CreateProjekcijaCommand>
    {
        public CreateProjekcijaCommandValidator()
        {
            RuleFor(x => x.FilmId)
                .GreaterThan(0).WithMessage("FilmId mora biti pozitivan broj.");

            RuleFor(x => x.SalaId)
                .GreaterThan(0).WithMessage("SalaId mora biti pozitivan broj.");

            RuleFor(x => x.Pocetak)
                .GreaterThan(_ => DateTime.Now).WithMessage("Projekcija mora da počne u budućnosti.");

            RuleFor(x => x.OsnovnaCena)
                .InclusiveBetween(1, 5000).WithMessage("Cena mora biti između 1 i 5000 dinara.");
        }
    }
}
