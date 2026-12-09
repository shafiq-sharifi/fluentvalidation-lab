namespace ValidationLab.Core.Exercise4;

// Representerar en komplett webbshopsorder.
public class Order
{
    public Customer Customer { get; set; } = new();

    public List<OrderLine> Lines { get; set; } = new();

    // Beräknar det totala priset för alla orderrader.
    public decimal TotalAmount => Lines.Sum(line => line.TotalPrice);
}