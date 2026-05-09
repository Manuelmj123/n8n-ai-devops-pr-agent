using PayDesk.Extensions;
using PayDesk.Models;

namespace PayDesk.Services.Cart;

public class SessionCartService : ICartService
{
    private const string CartSessionKey = "PayDesk.Cart";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionCartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public List<CartItem> GetItems()
    {
        return Session.GetObject<List<CartItem>>(CartSessionKey) ?? [];
    }

    public void AddItem(Models.Product product)
    {
        var items = GetItems();
        var existingItem = items.FirstOrDefault(item => item.ProductId == product.ProductId);

        if (existingItem is not null)
        {
            existingItem.Quantity++;
        }
        else
        {
            items.Add(new CartItem
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Category = product.Category,
                UnitPrice = product.Price,
                Quantity = 1
            });
        }

        Save(items);
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var items = GetItems();
        var item = items.FirstOrDefault(cartItem => cartItem.ProductId == productId);

        if (item is null)
        {
            return;
        }

        if (quantity <= 0)
        {
            items.Remove(item);
        }
        else
        {
            item.Quantity = quantity;
        }

        Save(items);
    }

    public void RemoveItem(int productId)
    {
        var items = GetItems();

        items.RemoveAll(item => item.ProductId == productId);

        Save(items);
    }

    public void Clear()
    {
        Session.Remove(CartSessionKey);
    }

    private ISession Session
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HTTP context is not available.");

            return httpContext.Session;
        }
    }

    private void Save(List<CartItem> items)
    {
        Session.SetObject(CartSessionKey, items);
    }
}