using WebApiSample.DTOs.Customer;

namespace WebApiSample.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerReadDTO> CreateCustomerAsync(CustomerCreateDTO dto);
        Task<CustomerReadDTO> UpdateCustomerAsync(CustomerUpdateDTO dto);
        Task DeleteCustomerAsync(int id);
        Task<List<CustomerReadDTO>> GetAllCustomersAsync();
    }
}

