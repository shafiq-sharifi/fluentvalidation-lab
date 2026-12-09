using FluentValidation.TestHelper;
using ValidationLab.Core.Exercise4;
using Xunit;

namespace ValidationLab.Tests;

public class OrderValidatorTests
{
    private readonly OrderValidator _validator = new();

    // Skapar en giltig order som kan återanvändas i testerna.
    private static Order CreateValidOrder()
    {
        return new Order
        {
            Customer = new Customer
            {
                Name = "Testkund",
                Email = "test@example.com",
                IsCompany = false,
                Address = new Address
                {
                    Street = "Testgatan 10",
                    PostalCode = "415 66",
                    City = "Göteborg",
                    Country = "Sverige"
                }
            },
            Lines = new List<OrderLine>
            {
                new OrderLine
                {
                    ProductName = "Dator",
                    Quantity = 1,
                    UnitPrice = 10000m
                }
            }
        };
    }

    // Kontrollerar att en giltig order accepteras.
    [Fact]
    public void Order_ShouldNotHaveError_WhenValid()
    {
        var order = CreateValidOrder();

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }

    // Kontrollerar att en order måste innehålla orderrader.
    [Fact]
    public void Order_ShouldHaveError_WhenLinesAreEmpty()
    {
        var order = CreateValidOrder();
        order.Lines.Clear();

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(o => o.Lines);
    }

    // Kontrollerar att kunden måste anges.
    [Fact]
    public void Order_ShouldHaveError_WhenCustomerIsNull()
    {
        var order = CreateValidOrder();
        order.Customer = null!;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(o => o.Customer);
    }
        // Kontrollerar att företagsnamn krävs för företagskunder.
    [Fact]
    public void Order_ShouldHaveError_WhenCompanyNameIsEmpty()
    {
        var order = CreateValidOrder();
        order.Customer.IsCompany = true;
        order.Customer.CompanyName = "";
        order.Customer.OrganizationNumber = "556000-0000";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            o => o.Customer.CompanyName);
    }

    // Kontrollerar att organisationsnummer krävs.
    [Fact]
    public void Order_ShouldHaveError_WhenOrganizationNumberIsEmpty()
    {
        var order = CreateValidOrder();
        order.Customer.IsCompany = true;
        order.Customer.CompanyName = "Testföretag AB";
        order.Customer.OrganizationNumber = "";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            o => o.Customer.OrganizationNumber);
    }

    // Kontrollerar att en giltig företagskund accepteras.
    [Fact]
    public void Order_ShouldNotHaveError_WhenCompanyIsValid()
    {
        var order = CreateValidOrder();
        order.Customer.IsCompany = true;
        order.Customer.CompanyName = "Testföretag AB";
        order.Customer.OrganizationNumber = "556000-0000";

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }

    // Kontrollerar att kundens adress också valideras.
    [Fact]
    public void Order_ShouldHaveError_WhenStreetIsEmpty()
    {
        var order = CreateValidOrder();
        order.Customer.Address.Street = "";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            o => o.Customer.Address.Street);
    }
        // Kontrollerar att produktnamnet inte får vara tomt.
    [Fact]
    public void Order_ShouldHaveError_WhenProductNameIsEmpty()
    {
        var order = CreateValidOrder();
        order.Lines[0].ProductName = "";

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[0].ProductName");
    }

    // Kontrollerar att antalet måste vara större än noll.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Order_ShouldHaveError_WhenQuantityIsInvalid(int quantity)
    {
        var order = CreateValidOrder();
        order.Lines[0].Quantity = quantity;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[0].Quantity");
    }

    // Kontrollerar att priset inte får vara negativt.
    [Fact]
    public void Order_ShouldHaveError_WhenPriceIsNegative()
    {
        var order = CreateValidOrder();
        order.Lines[0].UnitPrice = -100m;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[0].UnitPrice");
    }

    // Kontrollerar att en gratis produkt accepteras.
    [Fact]
    public void Order_ShouldNotHaveError_WhenPriceIsZero()
    {
        var order = CreateValidOrder();
        order.Lines[0].UnitPrice = 0m;

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }
        // VG: Kontrollerar att orderbelopp över 50 000 kr inte accepteras.
    [Fact]
    public void Order_ShouldHaveError_WhenTotalExceedsLimit()
    {
        var order = CreateValidOrder();
        order.Lines[0].Quantity = 6;

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            o => o.TotalAmount);
    }

    // VG: Kontrollerar att exakt 50 000 kr accepteras.
    [Fact]
    public void Order_ShouldNotHaveError_WhenTotalIsAtLimit()
    {
        var order = CreateValidOrder();
        order.Lines[0].Quantity = 5;

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }

    // VG: Kontrollerar att samma produkt inte får förekomma flera gånger.
    [Theory]
    [InlineData("Dator")]
    [InlineData("dator")]
    [InlineData(" DATOR ")]
    public void Order_ShouldHaveError_WhenProductsAreDuplicated(
        string productName)
    {
        var order = CreateValidOrder();

        order.Lines.Add(new OrderLine
        {
            ProductName = productName,
            Quantity = 1,
            UnitPrice = 10000m
        });

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(o => o.Lines);
    }

    // Kontrollerar att fel på den andra orderraden identifieras.
    [Fact]
    public void Order_ShouldIdentifyError_OnSecondOrderLine()
    {
        var order = CreateValidOrder();

        order.Lines.Add(new OrderLine
        {
            ProductName = "Mus",
            Quantity = 0,
            UnitPrice = 250m
        });

        var result = _validator.TestValidate(order);

        result.ShouldHaveValidationErrorFor(
            "Lines[1].Quantity");
    }

    // Kontrollerar att flera olika produkter accepteras.
    [Fact]
    public void Order_ShouldNotHaveError_WhenProductsAreDifferent()
    {
        var order = CreateValidOrder();

        order.Lines.Add(new OrderLine
        {
            ProductName = "Tangentbord",
            Quantity = 2,
            UnitPrice = 500m
        });

        var result = _validator.TestValidate(order);

        result.ShouldNotHaveAnyValidationErrors();
    }
}