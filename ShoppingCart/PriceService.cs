using System.Net;
using ShoppingCartService;
using System.Net.Http.Json;

public interface IPriceService
{
    Task<decimal> GetPriceAsync(Product product);
}

public class PriceResponse
{
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}

public class PriceApiService:  IPriceService
{
    
    private const string PriceUrlTemplate =
        "https://equalexperts.github.io/backend-take-home-test-data/{0}.json";

    private readonly HttpClient _httpClient;
    public PriceApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<decimal> GetPriceAsync(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Product name cannot be empty");

        var url = string.Format(PriceUrlTemplate, product.Name.ToLower());
        HttpResponseMessage response;

        try 
        {
              response = await _httpClient.GetAsync(url);
        }
        catch (TaskCanceledException ex)
        {
            throw new TimeoutException("Price API request timed out", ex);
        }
        catch (Exception ex)
        {
            throw new Exception("Error calling price API", ex);
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new Exception($"Product '{product.Name}' not found");
        }
        response.EnsureSuccessStatusCode();
        var priceString = await response.Content.ReadAsStringAsync();

        PriceResponse? priceResponse;
        try
    {
        priceResponse = await response.Content.ReadFromJsonAsync<PriceResponse>(
            );
    }
    catch (Exception ex)
    {
        throw new InvalidOperationException("Invalid JSON returned by price API", ex);
    }

    if (priceResponse == null)
        throw new InvalidOperationException("Empty response from price API");

    return priceResponse.Price;
     }
}