using PayDesk.Models;

namespace PayDesk.Services.Products;

public interface IProductCatalog
{
    List<Models.Product> GetProducts();

    Models.Product? GetProductById(int productId);
}