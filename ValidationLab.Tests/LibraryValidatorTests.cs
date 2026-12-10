using FluentValidation;
using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise5;
using Xunit;

namespace ValidationLab.Tests;

public class LibraryValidatorTests
{
    [Fact]
    public void ValidBook_ShouldPassValidation()
    {
        var validator = new BookValidator();

        var book = new Book
        {
            Title = "Clean Code",
            Author = "Robert Martin",
            Year = 2008,
            ISBN = "9780132350884"
        };

        var result = validator.TestValidate(book);

        result.ShouldNotHaveAnyValidationErrors();
    }
    [Fact]
public void EmptyTitle_ShouldFailValidation()
{
    var validator = new BookValidator();

    var book = new Book
    {
        Title = "",
        Author = "Robert Martin",
        Year = 2008,
        ISBN = "9780132350884"
    };

    var result = validator.TestValidate(book);

    result.ShouldHaveValidationErrorFor(b => b.Title);
}

[Fact]
public void EmptyAuthor_ShouldFailValidation()
{
    var validator = new BookValidator();

    var book = new Book
    {
        Title = "Clean Code",
        Author = "",
        Year = 2008,
        ISBN = "9780132350884"
    };

    var result = validator.TestValidate(book);

    result.ShouldHaveValidationErrorFor(b => b.Author);
}

[Fact]
public void InvalidIsbn_ShouldFailValidation()
{
    var validator = new BookValidator();

    var book = new Book
    {
        Title = "Clean Code",
        Author = "Robert Martin",
        Year = 2008,
        ISBN = "9780132350885"
    };

    var result = validator.TestValidate(book);

    result.ShouldHaveValidationErrorFor(b => b.ISBN);
}
[Fact]
public void ValidMagazine_ShouldPassValidation()
{
    var validator = new MagazineValidator();

    var magazine = new Magazine
    {
        Title = "Illustrerad Vetenskap",
        Year = 2025,
        IssueNumber = 5
    };

    var result = validator.TestValidate(magazine);

    result.ShouldNotHaveAnyValidationErrors();
}

[Fact]
public void InvalidIssueNumber_ShouldFailValidation()
{
    var validator = new MagazineValidator();

    var magazine = new Magazine
    {
        Title = "Illustrerad Vetenskap",
        Year = 2025,
        IssueNumber = 0
    };

    var result = validator.TestValidate(magazine);

    result.ShouldHaveValidationErrorFor(m => m.IssueNumber);
}

[Fact]
public void FutureYear_ShouldFailValidation()
{
    var validator = new MagazineValidator();

    var magazine = new Magazine
    {
        Title = "Illustrerad Vetenskap",
        Year = DateTime.Now.Year + 1,
        IssueNumber = 5
    };

    var result = validator.TestValidate(magazine);

    result.ShouldHaveValidationErrorFor(m => m.Year);
}
[Theory]
[InlineData(0)]
[InlineData(5)]
public void ValidMember_ShouldPassValidation(int bookCount)
{
    var validator = new MemberValidator();

    var member = new Member
    {
        FirstName = "Anna",
        LastName = "Andersson",
        Email = "anna@example.com",
        PhoneNumber = "0701234567",
        PostalCode = "41566"
    };

    for (int i = 0; i < bookCount; i++)
    {
        member.BorrowedBooks.Add(new Book());
    }

    var result = validator.TestValidate(member);

    result.ShouldNotHaveAnyValidationErrors();
}

[Fact]
public void TooManyBooks_ShouldFailValidation()
{
    var validator = new MemberValidator();

    var member = new Member
    {
        FirstName = "Anna",
        LastName = "Andersson",
        Email = "anna@example.com",
        PhoneNumber = "0701234567",
        PostalCode = "41566"
    };

    for (int i = 0; i < 6; i++)
    {
        member.BorrowedBooks.Add(new Book());
    }

    var result = validator.TestValidate(member);

    result.ShouldHaveValidationErrorFor(
        m => m.BorrowedBooks);
}
[Fact]
public void InvalidBook_ShouldThrowValidationException()
{
    var library = new Library();

    var book = new Book();

    Assert.Throws<FluentValidation.ValidationException>(
        () => library.AddBook(book));

    Assert.Empty(library.Books);
}

[Fact]
public void DuplicateIsbn_ShouldThrowValidationException()
{
    var library = new Library();

    var firstBook = new Book
    {
        Title = "Clean Code",
        Author = "Robert Martin",
        Year = 2008,
        ISBN = "9780132350884"
    };

    var secondBook = new Book
    {
        Title = "Clean Code",
        Author = "Robert Martin",
        Year = 2008,
        ISBN = "9780132350884"
    };

    library.AddBook(firstBook);

    Assert.Throws<FluentValidation.ValidationException>(
        () => library.AddBook(secondBook));

    Assert.Single(library.Books);
}
[Fact]
public void InvalidMember_ShouldThrowValidationException()
{
    var library = new Library();

    var member = new Member();

    Assert.Throws<FluentValidation.ValidationException>(
        () => library.AddMember(member));

    Assert.Empty(library.Members);
}
}