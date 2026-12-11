using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Karte.Commands
{
    public class KupiKartuCommandValidator : AbstractValidator<KupiKartuCommand>
    {
        public KupiKartuCommandValidator()
        {
            RuleFor(x => x.ProjekcijaId)
                .GreaterThan(0).WithMessage("Id projekcije mora biti pozitivan broj.");

            RuleFor(x => x.SedisteId)
                .GreaterThan(0).WithMessage("Id sedišta mora biti pozitivan broj.");
        }
    }
}
