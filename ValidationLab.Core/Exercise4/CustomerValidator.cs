using FluentValidation;

namespace ValidationLab.Core.Exercise4;

// Validerar privatkunder och företagskunder.
public class CustomerValidator : AbstractValidator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .WithMessage("Kundens namn måste fyllas i.");

        RuleFor(c => c.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("E-postadress måste fyllas i.")
            .EmailAddress()
            .WithMessage("E-postadressen är ogiltig.");

        // Använder en separat validator för kundens adress.
        RuleFor(c => c.Address)
            .NotNull()
            .WithMessage("Kundens adress måste anges.")
            .SetValidator(new AddressValidator());

        // Dessa regler gäller endast företagskunder.
        When(c => c.IsCompany, () =>
        {
            RuleFor(c => c.CompanyName)
                .NotEmpty()
                .WithMessage("Företagsnamn måste fyllas i.");

            RuleFor(c => c.OrganizationNumber)
                .NotEmpty()
                .WithMessage("Organisationsnummer måste fyllas i.");
        });
    }
}