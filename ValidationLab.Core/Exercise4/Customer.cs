namespace ValidationLab.Core.Exercise4;

// Representerar en privatkund eller företagskund.
public class Customer
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsCompany { get; set; }
    public string CompanyName { get; set; } = "";
    public string OrganizationNumber { get; set; } = "";
    public Address Address { get; set; } = new();
}