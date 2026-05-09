using PayDesk.Models;

namespace PayDesk.Services.Cart;

public interface ICartService
{
    List<CartItem> GetItems();

    void AddItem(Models.Product product);

    void UpdateQuantity(int productId, int quantity);

    void RemoveItem(int productId);

    void Clear();
}