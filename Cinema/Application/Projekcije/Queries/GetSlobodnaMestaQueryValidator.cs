using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Projekcije.Queries
{
    public class GetSlobodnaMestaQueryValidator : AbstractValidator<GetSlobodnaMestaQuery>
    {
        public GetSlobodnaMestaQueryValidator()
        {
            RuleFor(x => x.ProjekcijaId)
                .GreaterThan(0).WithMessage("Id projekcije mora biti pozitivan broj.");
        }
    }
}
