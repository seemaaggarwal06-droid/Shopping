
using ShoppingCartService;
using Xunit;

public class TaxPolicyTests
{
    private readonly TaxPolicy _taxPolicy = new();

    [Fact]
    public void CalculateTax_ShouldReturnCorrectTax()
    {
        var subtotal = 100m;

        var tax = _taxPolicy.CalculateTax(subtotal);

        Assert.Equal(12.50m, tax);
    }

    [Fact]
public void CalculateTax_ShouldReturnZero_WhenSubtotalIsZero()
{
    var subtotal = 0m;

    var tax = _taxPolicy.CalculateTax(subtotal);

    Assert.Equal(0m, tax);
}

[Fact]
public void CalculateTax_ShouldRoundToTwoDecimals()
{
    var subtotal = 8.43m;

    var tax = _taxPolicy.CalculateTax(subtotal);

    Assert.Equal(1.05m, tax);
}

[Fact]
public void CalculateTax_ShouldHandleLargeValues()
{
    var subtotal = 10000m;

    var tax = _taxPolicy.CalculateTax(subtotal);

    Assert.Equal(1250m, tax);
}


}