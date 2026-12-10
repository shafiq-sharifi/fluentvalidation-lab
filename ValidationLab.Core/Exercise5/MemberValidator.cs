using FluentValidation;

namespace ValidationLab.Core.Exercise5;

// Validerar bibliotekets medlemmar.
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
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("E-post måste fyllas i.")
            .EmailAddress()
            .WithMessage("Ogiltig e-postadress.");

        RuleFor(m => m.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Telefonnummer måste fyllas i.")
            .Matches(@"^(?:07[02369][0-9]{7}|07[02369]-[0-9]{3} [0-9]{2} [0-9]{2}|\+467[02369][0-9]{7})$")
            .WithMessage("Ange ett giltigt svenskt mobilnummer.");

        RuleFor(m => m.PostalCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Postnummer måste fyllas i.")
            .Matches(@"^[0-9]{3} ?[0-9]{2}$")
            .WithMessage("Postnumret måste innehålla fem siffror.");

        // En medlem får låna högst fem böcker.
        RuleFor(m => m.BorrowedBooks)
            .Must(books => books.Count <= 5)
            .WithMessage("En medlem får låna högst fem böcker.");
    }
}