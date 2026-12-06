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
[InlineData("20000101+2384")]
[InlineData("19900101+2385")]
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
[InlineData("900101-2385")]
[InlineData("9001012385")]
[InlineData("19900101-2385")]
[InlineData("199001012385")]
[InlineData("20000101-2384")]
[InlineData("000101-2384")]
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
[InlineData("000101+9801")]
[InlineData("19000101+9801")]
[InlineData("19000102+9818")]
[InlineData("19000103+9809")]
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
[InlineData("900101-2385", true)]
[InlineData("19900101-2385", true)]
[InlineData("19000101+9801", true)]
[InlineData("20000101-2384", true)]
[InlineData("000101-2384", true)]
[InlineData("900101-2380", false)]
[InlineData("901332-2385", false)]
[InlineData("900101-ABCD", false)]
[InlineData("", false)]
public void IsValidPersonnummer_ShouldReturnExpectedResult(
    string pnr, bool expected)
{
    bool result = SwedishRules.IsValidPersonnummer(pnr);

    Assert.Equal(expected, result);
}
}