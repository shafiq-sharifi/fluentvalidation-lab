using FluentValidation;

namespace ValidationLab.Core.Exercise4;

// Validerar kundens adressuppgifter.
public class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(a => a.Street)
            .NotEmpty()
            .WithMessage("Gatuadress måste fyllas i.");

        RuleFor(a => a.PostalCode)
            .NotEmpty()
            .WithMessage("Postnummer måste fyllas i.");

        RuleFor(a => a.City)
            .NotEmpty()
            .WithMessage("Ort måste fyllas i.");

        RuleFor(a => a.Country)
            .NotEmpty()
            .WithMessage("Land måste fyllas i.");
    }
}