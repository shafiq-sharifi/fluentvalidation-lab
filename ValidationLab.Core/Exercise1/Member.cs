namespace ValidationLab.Core.Exercise1;

// Klassen representerar en medlem i gymmet.
public class Member
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public int Age { get; set; }
    public string PostalCode { get; set; } = "";
    public MembershipType MembershipType { get; set; }
}