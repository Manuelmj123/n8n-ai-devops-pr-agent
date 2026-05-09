namespace PayDesk.Services.Discounts;

public interface IDiscountStrategyFactory
{
    IDiscountStrategy Create(string discountCode);
}

public class DiscountStrategyFactory : IDiscountStrategyFactory
{
    private readonly List<IDiscountStrategy> _strategies =
    [
        new TenPercentDiscountStrategy(),
        new NoDiscountStrategy()
    ];

    public IDiscountStrategy Create(string discountCode)
    {
        return _strategies.FirstOrDefault(strategy => strategy.CanApply(discountCode))
            ?? new NoDiscountStrategy();
    }
}