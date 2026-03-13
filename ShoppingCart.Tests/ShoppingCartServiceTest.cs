namespace ShoppingCart.Tests;

using Xunit;
using Moq;
using ShoppingCartService;
using Microsoft.VisualBasic;

public class ShoppingCartServiceTests
{
    private readonly Mock<IPriceService> _priceServiceMock;
    private readonly ITaxPolicy _taxPolicy;
    private readonly ShoppingCartService _shoppingCart;

    public ShoppingCartServiceTests()
    {
        _priceServiceMock = new Mock<IPriceService>();
        _taxPolicy = new TaxPolicy();
        _shoppingCart = new ShoppingCartService(_priceServiceMock.Object, _taxPolicy);
    }

    [Fact]
    public async Task AddProduct_ShouldAddNewItem()
    {
        var product = new Product("cheerios");
        _priceServiceMock.Setup(p => p.GetPriceAsync(product)).ReturnsAsync(8.43m);
          await _shoppingCart.AddProductAsync(product, 1);

        Assert.Single(_shoppingCart.CartItems);
    }


    [Fact]
public async Task AddProduct_ShouldIncreaseQuantity_WhenProductAlreadyExists()
{
    var product = new Product("cheerios");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ReturnsAsync(8.43m);

    await _shoppingCart.AddProductAsync(product, 1);
    await _shoppingCart.AddProductAsync(product, 2);

    var item = _shoppingCart.CartItems.First();

    Assert.Equal(3, item.Quantity);
}
[Fact]
public async Task AddProduct_ShouldCallPriceApiOnlyOnce_ForSameProduct()
{
    var product = new Product( "cheerios");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ReturnsAsync(8.43m);

    await _shoppingCart.AddProductAsync(product, 1);
    await _shoppingCart.AddProductAsync(product, 2);

    _priceServiceMock.Verify(
        p => p.GetPriceAsync(product),
        Times.Once);
}

[Fact]
public void GetTotals_ShouldReturnZero_WhenCartEmpty()
{
    var totals = _shoppingCart.GetCartTotal();

    Assert.Equal(0, totals.Subtotal);
    Assert.Equal(0, totals.Tax);
    Assert.Equal(0, totals.Total);
}


[Fact]
public async Task GetTotals_ShouldReturnCorrectSubtotal()
{
    var product = new Product( "cheerios");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ReturnsAsync(10m);

    await _shoppingCart.AddProductAsync(product, 2);

    var totals = _shoppingCart.GetCartTotal();

    Assert.Equal(20m, totals.Subtotal);
}

[Fact]
public async Task GetTotals_ShouldReturnCorrectTotal()
{
    var product = new Product( "cheerios");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ReturnsAsync(10m);

    await _shoppingCart.AddProductAsync(product, 2);

    var totals = _shoppingCart.GetCartTotal();

    Assert.Equal(20m, totals.Subtotal);
    Assert.Equal(2.5m, totals.Tax);
    Assert.Equal(22.5m, totals.Total);
}

[Fact]
public async Task GetTotals_ShouldCalculateTotalsForMultipleProducts()
{
    var p1 = new Product("cheerios");
        var p2 = new Product("cornflakes");
    _priceServiceMock.Setup(p => p.GetPriceAsync(p1))
        .ReturnsAsync(10m);

    _priceServiceMock.Setup(p => p.GetPriceAsync(p2))
        .ReturnsAsync(5m);

    await _shoppingCart.AddProductAsync(p1, 2);
    await _shoppingCart.AddProductAsync(p2, 3);

    var totals = _shoppingCart.GetCartTotal();

    Assert.Equal(35m, totals.Subtotal);
}

[Fact]
public async Task AddProduct_ShouldThrow_WhenPriceServiceFails()
{
    var product = new Product( "junk");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ThrowsAsync(new InvalidOperationException($"Product '{product.Name}' not found"));

    await Assert.ThrowsAsync<InvalidOperationException>(
        () => _shoppingCart.AddProductAsync(product, 1));
}

[Fact]
public async Task AddProduct_ShouldThrow_WhenQuantityIsZero()
{
    var product = new Product( "cheerios");

    await Assert.ThrowsAsync<ArgumentException>(
        () => _shoppingCart.AddProductAsync(product, 0));
}

[Fact]
public async Task GetTotals_ShouldRoundTaxToTwoDecimals()
{
    var product = new Product( "cheerios");

    _priceServiceMock
        .Setup(p => p.GetPriceAsync(product))
        .ReturnsAsync(8.43m);

    await _shoppingCart.AddProductAsync(product, 1);
    //subtotal 8.43, tax 1.05375 , rounded tax 1.05, total 9.48

    var totals = _shoppingCart.GetCartTotal();

    Assert.Equal(1.05m, totals.Tax);
}

[Fact]
public async Task AddProduct_ShouldMergeItems_WhenProductNameDiffersOnlyByCase()
{
    var product1 = new Product("cheerios");
    var product2 = new Product("CHEERIOS");


    _priceServiceMock       
        .Setup(p => p.GetPriceAsync(It.IsAny<Product>()))
        .ReturnsAsync(8.43m);

    await _shoppingCart.AddProductAsync(product1, 1);
    await _shoppingCart.AddProductAsync(product2, 2);

    Assert.Single(_shoppingCart.CartItems);

    var item = _shoppingCart.CartItems.First();
       

    Assert.Equal(3, item.Quantity);
      _priceServiceMock.Verify(
        p => p.GetPriceAsync(It.IsAny<Product>()),
        Times.Once);
}
}