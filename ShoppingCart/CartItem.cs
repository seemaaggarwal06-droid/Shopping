namespace ShoppingCartService;


public record CartTotals(decimal Subtotal, decimal Tax, decimal Total);
public class CartItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; }

    public CartItem(Product product, int quantity, decimal unitPrice)
    {
        if (product == null || string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentNullException(nameof(product));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));
        }

        if(quantity <= 0)
        {
            throw new ArgumentException("Quantity to increase must be greater than zero.");
        }

        Product = product;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }  

    public void IncreaseQuantity(int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentException("Quantity to increase must be greater than zero.");
        }
        Quantity += quantity;
    }

    public decimal TotalPrice()
    {
        return Math.Round(UnitPrice * Quantity, 2);
    }     
}

public record CartState(IReadOnlyCollection<CartItem> Items, CartTotals Totals);