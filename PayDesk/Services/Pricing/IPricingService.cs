using PayDesk.Models;

namespace PayDesk.Services.Pricing;

public interface IPricingService
{
    MoneySummary Calculate(List<CartItem> items, string discountCode);
}