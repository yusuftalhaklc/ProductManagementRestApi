using WebApiSample.DTOs.Product;

namespace WebApiSample.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductReadDTO> CreateProductAsync(ProductCreateDTO dto);
        Task<ProductReadDTO> UpdateProductAsync(ProductUpdateDTO dto);
        Task<ProductReadDTO> UpdateProductStockAsync(ProductStockUpdateDTO dto);
        Task DeleteProductAsync(int id);
        Task<FilteredDto<ProductReadDTO>> GetFilteredProductsAsync(ProductFilter filter);
    }
}
