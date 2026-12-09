namespace ValidationLab.Core.Exercise4;

// Representerar en produktrad i en order.
public class OrderLine
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Beräknar orderradens totala pris.
    public decimal TotalPrice => Quantity * UnitPrice;
}