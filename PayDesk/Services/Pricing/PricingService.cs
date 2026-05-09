using PayDesk.Models;
using PayDesk.Services.Discounts;

namespace PayDesk.Services.Pricing;

public class PricingService : IPricingService
{
    private const decimal TaxRate = 0.0825m;

    private readonly IDiscountStrategyFactory _discountStrategyFactory;

    public PricingService(IDiscountStrategyFactory discountStrategyFactory)
    {
        _discountStrategyFactory = discountStrategyFactory;
    }

    public MoneySummary Calculate(List<CartItem> items, string discountCode)
    {
        var subtotal = items.Sum(item => item.LineTotal);
        var discountStrategy = _discountStrategyFactory.Create(discountCode);
        var discount = discountStrategy.Apply(subtotal);

        var taxableAmount = Math.Max(0, subtotal - discount.Amount);
        var tax = Math.Round(taxableAmount * TaxRate, 2);
        var total = taxableAmount + tax;

        return new MoneySummary
        {
            Subtotal = subtotal,
            DiscountAmount = discount.Amount,
            DiscountLabel = discount.Label,
            DiscountCode = discount.Code,
            Tax = tax,
            Total = total
        };
    }
}