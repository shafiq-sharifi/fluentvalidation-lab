using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class MagazineValidator : AbstractValidator<Magazine>
{
    public MagazineValidator()
    {
        Include(new LibraryItemValidator<Magazine>());

        RuleFor(magazine => magazine.IssueNumber)
            .GreaterThan(0)
            .WithMessage("Utgåvenumret måste vara större än 0.");
    }
}