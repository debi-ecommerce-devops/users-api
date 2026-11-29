
using eCommerce.Core.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(model => model.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email address");

        RuleFor(model => model.Password)
            .NotEmpty().WithMessage("Password is required");

        RuleFor(model => model.PersonName)
            .NotEmpty().WithMessage("Person Name is required")
            .Length(1, 50).WithMessage("Should be between 1 and 50 characters long");


        RuleFor(model => model.Gender)
            .IsInEnum().WithMessage("Invalid Gender");

    }
}
