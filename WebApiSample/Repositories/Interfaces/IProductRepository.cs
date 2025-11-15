using WebApiSample.DTOs.Product;
using WebApiSample.Models;

namespace WebApiSample.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<FilteredDto<Product>> GetFilteredProducts(string q, int pageIndex, int PageSize);
    }
}
