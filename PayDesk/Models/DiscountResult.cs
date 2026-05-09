namespace PayDesk.Models;

public class DiscountResult
{
    public string Code { get; set; } = string.Empty;

    public string Label { get; set; } = "No discount";

    public decimal Amount { get; set; }
}