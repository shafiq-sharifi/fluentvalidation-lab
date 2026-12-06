using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise3;
using Xunit;

namespace ValidationLab.Tests;

public class PersonValidatorTests
{
    private readonly PersonValidator _validator = new();

    // Kontrollerar att ett tomt personnummer inte accepteras.
    [Fact]
    public void Pnr_ShouldHaveError_WhenEmpty()
    {
        var person = new Person
        {
            Pnr = ""
        };

        var result = _validator.TestValidate(person);

        result.ShouldHaveValidationErrorFor(p => p.Pnr);
    }
    // Kontrollerar att personnummer med felaktigt format inte accepteras.
[Theory]
[InlineData("12345")]
[InlineData("abcdefghij")]
[InlineData("900101/1234")]
public void Pnr_ShouldHaveError_WhenFormatIsInvalid(string pnr)
{
    var person = new Person
    {
        Pnr = pnr
    };

    var result = _validator.TestValidate(person);

    result.ShouldHaveValidationErrorFor(p => p.Pnr);
}
// Kontrollerar att ogiltiga födelsedatum inte accepteras.
[Theory]
[InlineData("901301-1234")]
[InlineData("900232-1234")]
[InlineData("19900230-1234")]
public void Pnr_ShouldHaveError_WhenDateIsInvalid(string pnr)
{
    var person = new Person
    {
        Pnr = pnr
    };

    var result = _validator.TestValidate(person);

    result.ShouldHaveValidationErrorFor(p => p.Pnr)
        .WithErrorMessage("Personnumret innehåller ett ogiltigt datum.");
}
// Kontrollerar att en felaktig kontrollsiffra inte accepteras.
[Theory]
[InlineData("900101-1230")]
[InlineData("19900101-1230")]
[InlineData("9001011230")]
public void Pnr_ShouldHaveError_WhenChecksumIsInvalid(string pnr)
{
    var person = new Person
    {
        Pnr = pnr
    };

    var result = _validator.TestValidate(person);

    result.ShouldHaveValidationErrorFor(p => p.Pnr)
        .WithErrorMessage("Personnumret har en felaktig kontrollsiffra.");
}
// Kontrollerar att giltiga personnummer accepteras.
[Theory]
[InlineData("900101-1239")]
[InlineData("9001011239")]
[InlineData("19900101-1239")]
[InlineData("199001011239")]
public void Pnr_ShouldNotHaveError_WhenValid(string pnr)
{
    var person = new Person
    {
        Pnr = pnr
    };

    var result = _validator.TestValidate(person);

    result.ShouldNotHaveAnyValidationErrors();
}
// Kontrollerar att personnummer med plustecken accepteras.
[Theory]
[InlineData("200101+1234")]
[InlineData("19200101+1234")]
public void Pnr_ShouldNotHaveError_WhenPlusSignIsUsed(string pnr)
{
    var person = new Person
    {
        Pnr = pnr
    };

    var result = _validator.TestValidate(person);

    result.ShouldNotHaveAnyValidationErrors();
}
// Testar den gemensamma metoden för personnummervalidering.
[Theory]
[InlineData("900101-1239", true)]
[InlineData("19900101-1239", true)]
[InlineData("19200101+1234", true)]
[InlineData("900101-1234", false)]
[InlineData("901332-1239", false)]
[InlineData("900101-ABCD", false)]
[InlineData("", false)]
public void IsValidPersonnummer_ShouldReturnExpectedResult(
    string pnr, bool expected)
{
    bool result = SwedishRules.IsValidPersonnummer(pnr);

    Assert.Equal(expected, result);
}
}