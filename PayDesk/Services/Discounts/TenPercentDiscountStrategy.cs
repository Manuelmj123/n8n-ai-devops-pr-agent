using PayDesk.Models;

namespace PayDesk.Services.Discounts;

public class TenPercentDiscountStrategy : IDiscountStrategy
{
    private const string DiscountCode = "PAYDESK10";

    public bool CanApply(string discountCode)
    {
        return string.Equals(discountCode, DiscountCode, StringComparison.OrdinalIgnoreCase);
    }

    public DiscountResult Apply(decimal subtotal)
    {
        return new DiscountResult
        {
            Code = DiscountCode,
            Label = "10% demo discount",
            Amount = Math.Round(subtotal * 0.10m, 2)
        };
    }
}