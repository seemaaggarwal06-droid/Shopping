using Xunit;
using ShoppingCartService;

public class CartItemTests
{
    [Fact]
    public void Constructor_ShouldInitializeProperties()
    {
        var product = new Product("cheerios");

        var item = new CartItem(product, 2, 8.43m);

        Assert.Equal(product, item.Product);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(8.43m, item.UnitPrice);
    }

    [Fact]
    public void IncreaseQuantity_ShouldIncreaseQuantity()
    {
        var product = new Product("cheerios");
        var item = new CartItem(product, 1, 8.43m);

        item.IncreaseQuantity(2);

        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void TotalPrice_ShouldReturnCorrectValue()
    {
        var product = new Product("cheerios");
        var item = new CartItem(product, 2, 8.43m);

        var total = item.TotalPrice();

        Assert.Equal(16.86m, total);
    }

    [Fact]
    public void TotalPrice_ShouldRoundToTwoDecimals()
    {
        var product = new Product("test");
        var item = new CartItem(product, 1, 8.437m);

        var total = item.TotalPrice();

        Assert.Equal(8.44m, total);
    }

    [Fact]
    public void IncreaseQuantity_ShouldAllowMultipleCalls()
    {
        var product = new Product("cheerios");
        var item = new CartItem(product, 1, 8.43m);

        item.IncreaseQuantity(2);
        item.IncreaseQuantity(3);

        Assert.Equal(6, item.Quantity);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenProductIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new CartItem(null!, 1, 8.43m));
    }

    [Fact]
public void Constructor_ShouldThrow_WhenPriceNegative()
{
    var product = new Product("cheerios");

    Assert.Throws<ArgumentException>(() =>
        new CartItem(product, 1, -1m));
}

    [Fact]
    public void IncreaseQuantity_ShouldThrow_WhenQuantityNegative()
    {
        var product = new Product("cheerios");
        var item = new CartItem(product, 1, 8.43m);

        Assert.Throws<ArgumentException>(() =>
            item.IncreaseQuantity(-1));
    }
}