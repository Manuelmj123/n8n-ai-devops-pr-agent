using PayDesk.Models;

namespace PayDesk.Services.Receipts;

public class ReceiptFactory : IReceiptFactory
{
    public Receipt Create(List<CartItem> items, MoneySummary summary)
    {
        return new Receipt
        {
            ReceiptNumber = $"PD-{DateTime.UtcNow:yyyyMMddHHmmss}",
            CreatedDate = DateTime.Now,
            Items = items,
            Summary = summary
        };
    }
}