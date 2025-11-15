using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Category;
using WebApiSample.Exceptions;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                var response = BaseResponse<List<CategoryReadDTO>>.Ok(categories, "Kategoriler başarıyla listelendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<List<CategoryReadDTO>>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<List<CategoryReadDTO>>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<List<CategoryReadDTO>>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }

        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDTO dto)
        {
            try
            {
                var createdCategory = await _categoryService.CreateCategoryAsync(dto);
                var response = BaseResponse<CategoryReadDTO>.Ok(createdCategory, "Kategori başarıyla oluşturuldu");
                return StatusCode(201, response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<CategoryReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CategoryReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryUpdateDTO dto, [FromRoute] int id)
        {
            try
            {
                dto.Id = id;
                var category = await _categoryService.UpdateCategoryAsync(dto);
                return Ok(BaseResponse<CategoryReadDTO>.Ok(category, "Kategori güncellendi."));
            }
            catch (BadRequestException ex)
            {
                return BadRequest(BaseResponse<CategoryReadDTO>.Fail(ex.Message));
            }
            catch (NotFoundException ex)
            {
                return NotFound(BaseResponse<CategoryReadDTO>.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, BaseResponse<CategoryReadDTO>.Fail("Sunucu hatası: " + ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                return NoContent();
            }
            catch (NotFoundException ex)
            {
                return NotFound(BaseResponse<string>.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, BaseResponse<string>.Fail("Sunucu hatası: " + ex.Message));
            }
        }

    }
}
