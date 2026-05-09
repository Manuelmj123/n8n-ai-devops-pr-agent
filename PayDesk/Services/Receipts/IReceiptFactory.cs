using PayDesk.Models;

namespace PayDesk.Services.Receipts;

public interface IReceiptFactory
{
    Receipt Create(List<CartItem> items, MoneySummary summary);
}