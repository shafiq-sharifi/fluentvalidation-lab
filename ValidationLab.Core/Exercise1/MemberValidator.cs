using FluentValidation;

namespace ValidationLab.Core.Exercise1;

// Klassen kontrollerar att medlemmens uppgifter är giltiga.
public class MemberValidator : AbstractValidator<Member>
{
    public MemberValidator()
    {
        RuleFor(m => m.FirstName)
            .NotEmpty()
            .WithMessage("Förnamn måste fyllas i.");

        RuleFor(m => m.LastName)
            .NotEmpty()
            .WithMessage("Efternamn måste fyllas i.");

        RuleFor(m => m.Email)
            .NotEmpty()
            .WithMessage("E-post måste fyllas i.")
            .EmailAddress()
            .WithMessage("Ogiltig e-postadress.");

        // Kontrollerar svenska mobilnummer i olika format.
        RuleFor(m => m.PhoneNumber)
       .Cascade(CascadeMode.Stop)
       .NotEmpty()
       .WithMessage("Telefonnummer måste fyllas i.")
       .Matches(@"^(?:07[02369][0-9]{7}|07[02369]-[0-9]{3} [0-9]{2} [0-9]{2}|\+467[02369][0-9]{7})$")
       .WithMessage("Ange ett giltigt svenskt mobilnummer.");
        RuleFor(m => m.Age)
            .InclusiveBetween(16, 120)
            .WithMessage("Åldern måste vara mellan 16 och 120.");

        RuleFor(m => m.PostalCode)
            .NotEmpty()
            .WithMessage("Postnummer måste fyllas i.")
            .Matches(@"^[0-9]{3} ?[0-9]{2}$")
            .WithMessage("Postnumret måste innehålla fem siffror.");
            // Kontrollerar att medlemskapet är giltigt.
RuleFor(m => m.MembershipType)
    .IsInEnum()
    .WithMessage("Välj ett giltigt medlemskap.");

// Studentmedlemmar måste vara under 30 år.
RuleFor(m => m.Age)
    .LessThan(30)
    .When(m => m.MembershipType == MembershipType.Student)
    .WithMessage("Studentmedlemmar måste vara under 30 år.");
    }
}