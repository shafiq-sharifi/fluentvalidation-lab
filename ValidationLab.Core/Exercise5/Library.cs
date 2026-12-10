using FluentValidation;

namespace ValidationLab.Core.Exercise5;

public class Library
{
    private readonly List<Book> _books = new();
    private readonly List<Member> _members = new();

    public IReadOnlyList<Book> Books => _books.AsReadOnly();
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    public void AddBook(Book book)
{
    var validator = new BookValidator();

    // Kontrollerar att ISBN inte redan finns.
    validator.RuleFor(b => b.ISBN)
        .Must(isbn => !_books.Any(existingBook =>
            existingBook.ISBN.Replace("-", "").Replace(" ", "") ==
            (isbn ?? "").Replace("-", "").Replace(" ", "")))
        .WithMessage("ISBN-numret finns redan i biblioteket.");

    validator.ValidateAndThrow(book);

    _books.Add(book);
}

    public void AddMember(Member member)
    {
        var validator = new MemberValidator();

        validator.ValidateAndThrow(member);

        _members.Add(member);
    }
}