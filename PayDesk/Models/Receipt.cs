namespace PayDesk.Models;

public class Receipt
{
    public string ReceiptNumber { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public List<CartItem> Items { get; set; } = [];

    public MoneySummary Summary { get; set; } = new();
}