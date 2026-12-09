using FluentValidation;

namespace ValidationLab.Core.Exercise4;

// Validerar varje enskild orderrad.
public class OrderLineValidator : AbstractValidator<OrderLine>
{
    public OrderLineValidator()
    {
        RuleFor(o => o.ProductName)
            .NotEmpty()
            .WithMessage("Produktnamn måste fyllas i.");

        RuleFor(o => o.Quantity)
            .GreaterThan(0)
            .WithMessage("Antal måste vara större än 0.");

        RuleFor(o => o.UnitPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Priset får inte vara negativt.");
    }
}