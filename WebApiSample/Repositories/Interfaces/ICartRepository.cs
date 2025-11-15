using WebApiSample.Models;

namespace WebApiSample.Repositories.Interfaces
{
    public interface ICartRepository 
    {
        Task<Cart> GetCartAsync(int customerId);
        Task AddCartAsync(Cart cart);
        Task AddItemAsync(CartItem item);
        Task UpdateItemAsync(CartItem item);
        Task RemoveItemAsync(int itemId);
        Task<CartItem> GetCartItemAsync(int itemId);
        Task ClearCartAsync(int customerId);
    }
}
