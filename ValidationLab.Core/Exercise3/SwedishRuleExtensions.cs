using FluentValidation;

namespace ValidationLab.Core.Exercise3;

// Innehåller återanvändbara valideringsregler för svenska personnummer.
public static class SwedishRuleExtensions
{
    // Validerar personnumrets format, födelsedatum och kontrollsiffra.
    public static IRuleBuilderOptions<T, string> Personnummer<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(SwedishRules.IsValidPersonnummer)
            .WithMessage("Personnumret är ogiltigt.");
    }
}