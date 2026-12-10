using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class LibraryItemValidator<T> : AbstractValidator<T>
    where T : LibraryItem
{
    public LibraryItemValidator()
    {
        RuleFor(item => item.Title)
            .NotEmpty()
            .WithMessage("Titeln måste anges.");

        RuleFor(item => item.Year)
            .InclusiveBetween(1, DateTime.Now.Year)
            .WithMessage("Utgivningsåret måste vara giltigt och får inte ligga i framtiden.");
    }
}