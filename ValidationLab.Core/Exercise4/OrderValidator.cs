using FluentValidation;

namespace ValidationLab.Core.Exercise4;

// Validerar hela webbshopsordern.
public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        // Validerar kunden och kundens adress.
        RuleFor(o => o.Customer)
            .NotNull()
            .WithMessage("Kund måste anges.")
            .SetValidator(new CustomerValidator());

        // En order måste innehålla minst en orderrad.
        RuleFor(o => o.Lines)
            .NotEmpty()
            .WithMessage("Ordern måste innehålla minst en orderrad.");

        // Validerar varje enskild orderrad.
        RuleForEach(o => o.Lines)
            .NotNull()
            .WithMessage("Orderraden får inte vara tom.")
            .SetValidator(new OrderLineValidator());

        When(o => o.Lines != null &&
                  o.Lines.All(line => line != null), () =>
        {
            // VG: Orderns totalbelopp får vara högst 50 000 kr.
            RuleFor(o => o.TotalAmount)
                .LessThanOrEqualTo(50000m)
                .WithMessage("Orderns totalbelopp får inte överstiga 50 000 kr.");

            // VG: Samma produkt får inte förekomma flera gånger.
            RuleFor(o => o.Lines)
                .Must(lines => lines
                    .Select(line => line.ProductName?.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == lines.Count)
                .WithMessage("Samma produkt får inte förekomma på flera orderrader.");
        });
    }
}