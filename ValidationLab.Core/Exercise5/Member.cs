namespace ValidationLab.Core.Exercise5;

public class Member
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string PostalCode { get; set; } = "";

    public List<Book> BorrowedBooks { get; } = new();
}