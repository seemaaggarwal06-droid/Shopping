namespace ShoppingCartService;
public interface ITaxPolicy
{
    decimal CalculateTax(decimal amount);
}

public class TaxPolicy : ITaxPolicy
{
    private const decimal TAX_RATE = 0.125M; 

    public decimal CalculateTax(decimal amount)
    {
        return Math.Round(amount * TAX_RATE, 2);
    }
}