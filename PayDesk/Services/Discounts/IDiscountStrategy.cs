using PayDesk.Models;

namespace PayDesk.Services.Discounts;

public interface IDiscountStrategy
{
    bool CanApply(string discountCode);

    DiscountResult Apply(decimal subtotal);
}