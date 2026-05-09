namespace PayDesk.Models;

public class MoneySummary
{
    public decimal Subtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal Tax { get; set; }

    public decimal Total { get; set; }

    public string DiscountLabel { get; set; } = "No discount";

    public string DiscountCode { get; set; } = string.Empty;
}