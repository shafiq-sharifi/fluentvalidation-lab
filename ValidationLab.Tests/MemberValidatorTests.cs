using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise1;
using Xunit;

namespace ValidationLab.Tests;

public class MemberValidatorTests
{
    private readonly MemberValidator _validator = new();

    // Testar att ett tomt förnamn underkänns.
    [Fact]
    public void EmptyFirstName_ShouldHaveError()
    {
        var member = new Member
        {
            FirstName = ""
        };

        var result = _validator.TestValidate(member);

        result.ShouldHaveValidationErrorFor(m => m.FirstName);
    }

    // Testar att ett giltigt förnamn godkänns.
    [Fact]
    public void ValidFirstName_ShouldNotHaveError()
    {
        var member = new Member
        {
            FirstName = "Anna"
        };

        var result = _validator.TestValidate(member);

        result.ShouldNotHaveValidationErrorFor(m => m.FirstName);
    }
    // Testar giltiga svenska mobilnummer.
[Theory]
[InlineData("0701234567")]
[InlineData("070-123 45 67")]
[InlineData("+46701234567")]
public void ValidPhoneNumber_ShouldNotHaveError(string phone)
{
    var member = new Member
    {
        PhoneNumber = phone
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.PhoneNumber);
}

// Testar ogiltiga mobilnummer.
[Theory]
[InlineData("12345")]
[InlineData("ABC123")]
[InlineData("")]
public void InvalidPhoneNumber_ShouldHaveError(string phone)
{
    var member = new Member
    {
        PhoneNumber = phone
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.PhoneNumber);
}
// Testar giltiga svenska postnummer.
[Theory]
[InlineData("41557")]
[InlineData("415 57")]
public void ValidPostalCode_ShouldNotHaveError(string postalCode)
{
    var member = new Member
    {
        PostalCode = postalCode
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.PostalCode);
}

// Testar ogiltiga postnummer.
[Theory]
[InlineData("123")]
[InlineData("123456")]
[InlineData("ABCDE")]
[InlineData("")]
public void InvalidPostalCode_ShouldHaveError(string postalCode)
{
    var member = new Member
    {
        PostalCode = postalCode
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.PostalCode);
}
// Testar giltig ålder för studentmedlemskap.
[Theory]
[InlineData(16)]
[InlineData(25)]
[InlineData(29)]
public void ValidStudentAge_ShouldNotHaveError(int age)
{
    var member = new Member
    {
        Age = age,
        MembershipType = MembershipType.Student
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.Age);
}

// Testar ogiltig ålder för studentmedlemskap.
[Theory]
[InlineData(30)]
[InlineData(35)]
[InlineData(50)]
public void InvalidStudentAge_ShouldHaveError(int age)
{
    var member = new Member
    {
        Age = age,
        MembershipType = MembershipType.Student
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.Age);
}
// Testar giltiga e-postadresser.
[Theory]
[InlineData("anna@example.com")]
[InlineData("test@gmail.com")]
[InlineData("info@hotmail.com")]
public void ValidEmail_ShouldNotHaveError(string email)
{
    var member = new Member
    {
        Email = email
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.Email);
}

// Testar ogiltiga e-postadresser.
[Theory]
[InlineData("anna123")]
[InlineData("@gmail.com")]
[InlineData("anna@")]
[InlineData("")]
public void InvalidEmail_ShouldHaveError(string email)
{
    var member = new Member
    {
        Email = email
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.Email);
}
// Testar giltiga medlemskap.
[Theory]
[InlineData(MembershipType.Bas)]
[InlineData(MembershipType.Premium)]
[InlineData(MembershipType.Student)]
public void ValidMembership_ShouldNotHaveError(
    MembershipType membershipType)
{
    var member = new Member
    {
        MembershipType = membershipType
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(
        m => m.MembershipType);
}

// Testar ogiltiga medlemskap.
[Theory]
[InlineData(0)]
[InlineData(4)]
[InlineData(5)]
[InlineData(-1)]
public void InvalidMembership_ShouldHaveError(int type)
{
    var member = new Member
    {
        MembershipType = (MembershipType)type
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(
        m => m.MembershipType);
}
// Testar giltigt efternamn.
[Fact]
public void ValidLastName_ShouldNotHaveError()
{
    var member = new Member
    {
        LastName = "Svensson"
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.LastName);
}

// Testar tomt efternamn.
[Fact]
public void EmptyLastName_ShouldHaveError()
{
    var member = new Member
    {
        LastName = ""
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.LastName);
}
// Testar giltiga åldrar för basmedlemskap.
[Theory]
[InlineData(16)]
[InlineData(30)]
[InlineData(65)]
[InlineData(120)]
public void ValidAge_ShouldNotHaveError(int age)
{
    var member = new Member
    {
        Age = age,
        MembershipType = MembershipType.Bas
    };

    var result = _validator.TestValidate(member);

    result.ShouldNotHaveValidationErrorFor(m => m.Age);
}

// Testar ogiltiga åldrar.
[Theory]
[InlineData(-1)]
[InlineData(0)]
[InlineData(15)]
[InlineData(121)]
public void InvalidAge_ShouldHaveError(int age)
{
    var member = new Member
    {
        Age = age,
        MembershipType = MembershipType.Bas
    };

    var result = _validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(m => m.Age);
}
}