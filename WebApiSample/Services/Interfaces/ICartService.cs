using WebApiSample.DTOs.Cart;

namespace WebApiSample.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartReadDTO> GetCartAsync(int customerId);
        Task<CartReadDTO> AddItemToCartAsync(int customerId, CartItemCreateDTO dto);
        Task<CartReadDTO> UpdateCartItemAsync(int customerId, CartItemUpdateDTO dto);
        Task<CartReadDTO> RemoveItemFromCartAsync(int customerId, int itemId);
        Task<CartReadDTO> ClearCartAsync(int customerId);
    }
}

