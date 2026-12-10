using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth.Commands
{
    public class PrijavaCommandValidator : AbstractValidator<PrijavaCommand>
    {
        public PrijavaCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email je obavezan.");
            RuleFor(x => x.Lozinka).NotEmpty().WithMessage("Lozinka je obavezna.");
        }
    }
}
