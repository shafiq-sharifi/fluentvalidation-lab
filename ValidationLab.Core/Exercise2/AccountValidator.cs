using FluentValidation;

namespace ValidationLab.Core.Exercise2;

// Klassen kontrollerar att användarkontot är giltigt.
public class AccountValidator : AbstractValidator<Account>
{
    // Lista över användarnamn som redan är upptagna.
    private readonly HashSet<string> _takenUsernames =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "admin",
            "anna",
            "test"
        };

    public AccountValidator()
    {
        RuleFor(a => a.Username)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Användarnamn måste fyllas i.")
            .Must(username => !_takenUsernames.Contains(username))
            .WithMessage("Användarnamnet är redan upptaget.");

        // Stoppar vid första felet i lösenordets regelkedja.
        RuleFor(a => a.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Lösenord måste fyllas i.")
            .Must(p => p.Length >= 8)
            .WithMessage("Lösenordet måste innehålla minst 8 tecken.")
            .Must(p => p.Any(char.IsDigit))
            .WithMessage("Lösenordet måste innehålla minst en siffra.")
            .Must(p => p.Any(char.IsUpper))
            .WithMessage("Lösenordet måste innehålla minst en stor bokstav.")
            .Must(p => p.Any(char.IsLower))
            .WithMessage("Lösenordet måste innehålla minst en liten bokstav.")
            .Must(p => p.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
            .WithMessage("Lösenordet måste innehålla minst ett specialtecken.")
            .Must((account, password) =>
                string.IsNullOrWhiteSpace(account.Username) ||
                !password.Contains(account.Username,
                    StringComparison.OrdinalIgnoreCase))
            .WithMessage("Lösenordet får inte innehålla användarnamnet.");

        RuleFor(a => a.ConfirmPassword)
            .Equal(a => a.Password)
            .WithMessage("Lösenorden matchar inte.");
    }
}