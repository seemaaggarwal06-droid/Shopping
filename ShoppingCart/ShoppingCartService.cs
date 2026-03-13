using System.Text.RegularExpressions;

namespace ShoppingCartService;


public class ShoppingCartService
{
    private readonly Dictionary<string, CartItem> _cartItems =new(StringComparer.OrdinalIgnoreCase); 
   private readonly ITaxPolicy _taxPolicy;

   private readonly IPriceService _priceService;
    public ShoppingCartService(IPriceService priceService, ITaxPolicy taxPolicy)
    {
        _priceService = priceService;
        _taxPolicy = taxPolicy;
    }

    public  async Task AddProductAsync(Product product, int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
        if(_cartItems.ContainsKey(product.Name))
        {
            _cartItems[product.Name].IncreaseQuantity(quantity);
            return;
        }
       
            var price = await _priceService.GetPriceAsync(product);
           
            _cartItems[product.Name] = new CartItem(product, quantity, (decimal)price);
            
    }

    public CartTotals GetCartTotal()
    {
        decimal subtotal= _cartItems.Values.Sum(item => item.TotalPrice());
        decimal tax = _taxPolicy.CalculateTax(subtotal);
        decimal total =Math.Round(subtotal + tax, 2);
        return new CartTotals(subtotal, tax, total);
    }
    public IReadOnlyCollection<CartItem> CartItems => _cartItems.Values;
    
    public CartState GetCartState()
    {
        var totals = GetCartTotal();
        return new CartState(CartItems.ToList(), totals);
    }

}

