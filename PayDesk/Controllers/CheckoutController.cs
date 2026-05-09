using Microsoft.AspNetCore.Mvc;
using PayDesk.Services.Cart;
using PayDesk.Services.Pricing;
using PayDesk.Services.Products;
using PayDesk.Services.Receipts;
using PayDesk.ViewModels;

namespace PayDesk.Controllers;

public class CheckoutController : Controller
{
    private readonly IProductCatalog _productCatalog;
    private readonly ICartService _cartService;
    private readonly IPricingService _pricingService;
    private readonly IReceiptFactory _receiptFactory;

    public CheckoutController(
        IProductCatalog productCatalog,
        ICartService cartService,
        IPricingService pricingService,
        IReceiptFactory receiptFactory)
    {
        _productCatalog = productCatalog;
        _cartService = cartService;
        _pricingService = pricingService;
        _receiptFactory = receiptFactory;
    }

    public IActionResult Index(string discountCode = "")
    {
        var cartItems = _cartService.GetItems();
        var summary = _pricingService.Calculate(cartItems, discountCode);

        var viewModel = new CheckoutViewModel
        {
            Products = _productCatalog.GetProducts(),
            CartItems = cartItems,
            Summary = summary,
            DiscountCode = discountCode
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(int productId, string discountCode = "")
    {
        var product = _productCatalog.GetProductById(productId);

        if (product is null)
        {
            TempData["CheckoutError"] = "Product could not be found.";
            return RedirectToAction(nameof(Index), new { discountCode });
        }

        _cartService.AddItem(product);

        return RedirectToAction(nameof(Index), new { discountCode });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId, int quantity, string discountCode = "")
    {
        _cartService.UpdateQuantity(productId, quantity);

        return RedirectToAction(nameof(Index), new { discountCode });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveItem(int productId, string discountCode = "")
    {
        _cartService.RemoveItem(productId);

        return RedirectToAction(nameof(Index), new { discountCode });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearCart()
    {
        _cartService.Clear();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Receipt(string discountCode = "")
    {
        var cartItems = _cartService.GetItems();

        if (cartItems.Count == 0)
        {
            TempData["CheckoutError"] = "Add at least one item before creating a receipt.";
            return RedirectToAction(nameof(Index), new { discountCode });
        }

        var summary = _pricingService.Calculate(cartItems, discountCode);
        var receipt = _receiptFactory.Create(cartItems, summary);

        var viewModel = new ReceiptViewModel
        {
            Receipt = receipt
        };

        _cartService.Clear();

        return View(viewModel);
    }
}