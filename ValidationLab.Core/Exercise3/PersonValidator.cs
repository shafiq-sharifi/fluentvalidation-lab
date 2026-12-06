using FluentValidation;

namespace ValidationLab.Core.Exercise3;

// Klassen validerar svenska personnummer.
public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        RuleFor(p => p.Pnr)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Personnummer måste fyllas i.")
            .Must(SwedishRules.HasValidFormat)
            .WithMessage("Personnumret har fel format.")
            .Must(SwedishRules.HasValidDate)
            .WithMessage("Personnumret innehåller ett ogiltigt datum.")
            .Must(pnr => SwedishRules.IsValidLuhn(
                SwedishRules.NormalizePnr(pnr)))
            .WithMessage("Personnumret har en felaktig kontrollsiffra.");
    }
}