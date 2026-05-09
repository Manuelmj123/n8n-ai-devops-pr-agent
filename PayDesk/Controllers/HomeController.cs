using Microsoft.AspNetCore.Mvc;
using PayDesk.Models;
using PayDesk.Services.Products;
using PayDesk.ViewModels;

namespace PayDesk.Controllers;

public class HomeController : Controller
{
    private readonly IProductCatalog _productCatalog;

    public HomeController(IProductCatalog productCatalog)
    {
        _productCatalog = productCatalog;
    }

    public IActionResult Index()
    {
        var products = _productCatalog.GetProducts();

        var viewModel = new DashboardViewModel
        {
            TotalProducts = products.Count,
            ActiveCategories = products.Select(product => product.Category).Distinct().Count(),
            TodayRevenue = 2847.65m,
            TodayOrders = 38,
            AverageTicket = 74.94m,
            LowStockCount = products.Count(product => product.Stock <= 8),
            RecentOrders =
            [
                "Receipt #PD-1042 completed for $84.72",
                "Receipt #PD-1041 completed for $41.18",
                "Receipt #PD-1040 completed for $129.48",
                "Receipt #PD-1039 completed for $22.96"
            ]
        };

        return View(viewModel);
    }
}