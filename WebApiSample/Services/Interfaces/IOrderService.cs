using WebApiSample.DTOs.Order;

namespace WebApiSample.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderReadDTO> GetOrderByIdAsync(int id);
        Task<OrderReadDTO> PurchaseCartAsync(int customerId);
        Task<List<OrderReadDTO>> GetCustomerOrdersAsync(int customerId);
    }
}

