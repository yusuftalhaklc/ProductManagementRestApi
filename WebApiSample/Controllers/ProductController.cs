using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Category;
using WebApiSample.DTOs.Product;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Services;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Controllers
{
    [Route("api/[controller]s")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDTO dto)
        {
            try
            {
                var createdProduct = await _productService.CreateProductAsync(dto);
                var response = BaseResponse<ProductReadDTO>.Ok(createdProduct, "Ürün başarıyla oluşturuldu");
                return StatusCode(201, response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductUpdateDTO dto, [FromRoute] int id)
        {
            try
            {
                dto.Id = id;
                var updatedProduct = await _productService.UpdateProductAsync(dto);
                var response = BaseResponse<ProductReadDTO>.Ok(updatedProduct, "Ürün başarıyla güncellendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (ConflictException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return Conflict(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProductStock([FromBody] ProductStockUpdateDTO dto, [FromRoute] int id)
        {
            try
            {
                dto.ProductId = id;
                var updatedProduct = await _productService.UpdateProductStockAsync(dto);
                var response = BaseResponse<ProductReadDTO>.Ok(updatedProduct, "Ürün Stoğu başarıyla güncellendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (ConflictException ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail(ex.Message);
                return Conflict(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<ProductReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                var response = BaseResponse<string>.Ok(null, "Ürün başarıyla silindi");
                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<string>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<string>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductFilter filter)
        {
            try
            {
                var products = await _productService.GetFilteredProductsAsync(filter);
                var response = BaseResponse<FilteredDto<ProductReadDTO>>.Ok(products, "İşlem Başarılı");
                return Ok(response);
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
    }
}
