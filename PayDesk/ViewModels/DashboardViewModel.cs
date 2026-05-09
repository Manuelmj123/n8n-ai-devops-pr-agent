namespace PayDesk.ViewModels;

public class DashboardViewModel
{
    public int TodayOrders { get; set; }

    public decimal TodayRevenue { get; set; }

    public decimal AverageTicket { get; set; }

    public int TotalProducts { get; set; }

    public int ActiveCategories { get; set; }

    public int LowStockCount { get; set; }

    public List<string> RecentOrders { get; set; } = [];
}