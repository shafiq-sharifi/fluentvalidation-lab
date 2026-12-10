using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class BookValidator : AbstractValidator<Book>
{
    public BookValidator()
    {
        Include(new LibraryItemValidator<Book>());

        RuleFor(book => book.Author)
            .NotEmpty()
            .WithMessage("Författaren måste anges.");

        RuleFor(book => book.ISBN)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("ISBN måste anges.")
            .Must(IsbnRules.IsValidIsbn13)
            .WithMessage("ISBN måste vara ett giltigt ISBN-13.");
    }
}