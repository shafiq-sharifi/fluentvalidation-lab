using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise2;
using Xunit;

namespace ValidationLab.Tests;

// Testar valideringsreglerna för kontoregistrering.
public class AccountValidatorTests
{
    private readonly AccountValidator _validator = new();

    // Skapar ett giltigt konto för testerna.
    private Account CreateValidAccount()
    {
        return new Account
        {
            Username = "Anna2026",
            Password = "Test1234!",
            ConfirmPassword = "Test1234!"
        };
    }

    // Kontrollerar att ett giltigt konto accepteras.
    [Fact]
    public void ValidAccount_ShouldNotHaveErrors()
    {
        var account = CreateValidAccount();

        var result = _validator.TestValidate(account);

        result.ShouldNotHaveAnyValidationErrors();
    }

    // Kontrollerar att ett tomt användarnamn avvisas.
    [Fact]
    public void EmptyUsername_ShouldHaveError()
    {
        var account = CreateValidAccount();
        account.Username = "";

        var result = _validator.TestValidate(account);

        result.ShouldHaveValidationErrorFor(a => a.Username);
    }
    // Testar lösenord som inte uppfyller kraven.
[Theory]
[InlineData("Ab1!")]
[InlineData("test1234!")]
[InlineData("TEST1234!")]
[InlineData("Testabcd!")]
[InlineData("Test12345")]
public void InvalidPassword_ShouldHaveError(string password)
{
    var account = CreateValidAccount();

    account.Password = password;
    account.ConfirmPassword = password;

    var result = _validator.TestValidate(account);

    result.ShouldHaveValidationErrorFor(a => a.Password);
}
// Kontrollerar att upptagna användarnamn inte godkänns.
[Theory]
[InlineData("admin")]
[InlineData("anna")]
[InlineData("test")]
[InlineData("ADMIN")]
[InlineData("Anna")]
[InlineData("TEST")]
public void TakenUsername_ShouldHaveError(string username)
{
    var account = CreateValidAccount();

    account.Username = username;

    var result = _validator.TestValidate(account);

    result.ShouldHaveValidationErrorFor(a => a.Username);
}
// Kontrollerar att olika lösenord inte godkänns.
[Fact]
public void DifferentPasswords_ShouldHaveError()
{
    var account = CreateValidAccount();

    account.ConfirmPassword = "Different123!";

    var result = _validator.TestValidate(account);

    result.ShouldHaveValidationErrorFor(a => a.ConfirmPassword);
}
// Kontrollerar att lösenordet inte innehåller användarnamnet.
[Theory]
[InlineData("Erik123!")]
[InlineData("ERIK123!a")]
[InlineData("erik123!A")]
public void PasswordContainsUsername_ShouldHaveError(string password)
{
    var account = CreateValidAccount();

    account.Username = "Erik";
    account.Password = password;
    account.ConfirmPassword = password;

    var result = _validator.TestValidate(account);

    result.ShouldHaveValidationErrorFor(a => a.Password)
        .WithErrorMessage("Lösenordet får inte innehålla användarnamnet.");
}
// Kontrollerar att ett giltigt lösenord med åtta tecken godkänns.
[Fact]
public void MinimumLengthPassword_ShouldBeValid()
{
    var account = CreateValidAccount();

    account.Username = "Erik";
    account.Password = "Abc1234!";
    account.ConfirmPassword = "Abc1234!";

    var result = _validator.TestValidate(account);

    result.ShouldNotHaveAnyValidationErrors();
}
}