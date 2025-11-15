using WebApiSample.DTOs;
using WebApiSample.DTOs.Category;

namespace WebApiSample.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryReadDTO> CreateCategoryAsync(CategoryCreateDTO dto);
        Task<CategoryReadDTO> UpdateCategoryAsync(CategoryUpdateDTO dto);
        Task DeleteCategoryAsync(int id);
        Task<List<CategoryReadDTO>> GetAllCategoriesAsync();
    }
}
