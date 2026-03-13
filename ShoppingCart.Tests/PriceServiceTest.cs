using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ShoppingCartService.Tests;

public class PriceApiServiceTests
{
    private PriceApiService CreateService(HttpResponseMessage response)
    {
        var handler = new MockHttpMessageHandler(_ => response);

        var httpClient = new HttpClient(handler);

        return new PriceApiService(httpClient);
    }

    private static HttpResponseMessage SuccessResponse(decimal price)
    {
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                $"{{\"title\":\"Test\",\"price\":{price}}}")
        };
    }

    [Fact]
    public async Task GetPriceAsync_ShouldReturnPrice_WhenApiReturnsValidResponse()
    {
        var service = CreateService(SuccessResponse(8.43m));

        var price = await service.GetPriceAsync(new Product("cheerios"));

        Assert.Equal(8.43m, price);
    }

    [Fact]
    public async Task GetPriceAsync_ShouldThrow_WhenProductNotFound()
    {
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        var service = CreateService(response);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetPriceAsync(new Product("unknown")));
    }

    [Fact]
    public async Task GetPriceAsync_ShouldThrow_WhenJsonInvalid()
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("invalid-json")
        };

        var service = CreateService(response);
            var product = new Product("cheerios");
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetPriceAsync(product));
    }

    [Fact]
    public async Task GetPriceAsync_ShouldThrow_WhenProductNameEmpty()
    {
        var service = CreateService(SuccessResponse(5m));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetPriceAsync(new Product("")));
    }

    [Fact]
    public async Task GetPriceAsync_ShouldThrow_WhenApiReturnsServerError()
    {
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        var service = CreateService(response);
        var product = new Product("cheerios");
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetPriceAsync(product));
    }
}

public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

    public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
    {
        _handler = handler;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(_handler(request));
    }
}