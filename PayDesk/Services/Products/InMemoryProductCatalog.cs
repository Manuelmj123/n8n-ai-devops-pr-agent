using PayDesk.Models;

namespace PayDesk.Services.Products;

public class InMemoryProductCatalog : IProductCatalog
{
    private readonly List<Models.Product> _products =
    [
        new Models.Product { ProductId = 1, Name = "Premium Hoodie", Category = "Apparel", Price = 64.99m, Stock = 14, Accent = "Slate" },
        new Models.Product { ProductId = 2, Name = "Studio T-Shirt", Category = "Apparel", Price = 28.00m, Stock = 22, Accent = "Blue" },
        new Models.Product { ProductId = 3, Name = "Desk Lamp", Category = "Home", Price = 44.50m, Stock = 9, Accent = "Amber" },
        new Models.Product { ProductId = 4, Name = "Wireless Mouse", Category = "Tech", Price = 39.99m, Stock = 18, Accent = "Indigo" },
        new Models.Product { ProductId = 5, Name = "Mechanical Keyboard", Category = "Tech", Price = 119.00m, Stock = 7, Accent = "Emerald" },
        new Models.Product { ProductId = 6, Name = "Travel Mug", Category = "Accessories", Price = 18.75m, Stock = 35, Accent = "Rose" },
        new Models.Product { ProductId = 7, Name = "Notebook Set", Category = "Office", Price = 16.25m, Stock = 28, Accent = "Violet" },
        new Models.Product { ProductId = 8, Name = "Canvas Tote", Category = "Accessories", Price = 22.00m, Stock = 11, Accent = "Cyan" }
    ];

    public List<Models.Product> GetProducts()
    {
        return _products
            .OrderBy(product => product.Category)
            .ThenBy(product => product.Name)
            .ToList();
    }

    public Models.Product? GetProductById(int productId)
    {
        return _products.FirstOrDefault(product => product.ProductId == productId);
    }
}