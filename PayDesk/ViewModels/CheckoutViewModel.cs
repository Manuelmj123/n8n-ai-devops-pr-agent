using PayDesk.Models;

namespace PayDesk.ViewModels;

public class CheckoutViewModel
{
    public List<Product> Products { get; set; } = [];

    public List<CartItem> CartItems { get; set; } = [];

    public MoneySummary Summary { get; set; } = new();

    public string DiscountCode { get; set; } = string.Empty;
}