using PayDesk.Models;

namespace PayDesk.Services.Discounts;

public class NoDiscountStrategy : IDiscountStrategy
{
    public bool CanApply(string discountCode)
    {
        return string.IsNullOrWhiteSpace(discountCode);
    }

    public DiscountResult Apply(decimal subtotal)
    {
        return new DiscountResult
        {
            Code = string.Empty,
            Label = "No discount",
            Amount = 0m
        };
    }
}