using Microsoft.AspNetCore.Mvc;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Cart;
using WebApiSample.Exceptions;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Controllers
{
    [Route("api/carts")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(int customerId)
        {
            try
            {
                var cart = await _cartService.GetCartAsync(customerId);
                var response = BaseResponse<CartReadDTO>.Ok(cart, "Sepet başarıyla getirildi");
                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPost("{customerId}/items")]
        public async Task<IActionResult> AddItemToCart(int customerId, [FromBody] CartItemCreateDTO dto)
        {
            try
            {
                var cart = await _cartService.AddItemToCartAsync(customerId, dto);
                var response = BaseResponse<CartReadDTO>.Ok(cart, "Ürün sepete eklendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPut("{customerId}/items")]
        public async Task<IActionResult> UpdateCartItem(int customerId, [FromBody] CartItemUpdateDTO dto)
        {
            try
            {
                var cart = await _cartService.UpdateCartItemAsync(customerId, dto);
                var response = BaseResponse<CartReadDTO>.Ok(cart, "Sepet öğesi güncellendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpDelete("{customerId}/items/{itemId}")]
        public async Task<IActionResult> RemoveItemFromCart(int customerId, int itemId)
        {
            try
            {
                var cart = await _cartService.RemoveItemFromCartAsync(customerId, itemId);
                var response = BaseResponse<CartReadDTO>.Ok(cart, "Ürün sepetten silindi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpDelete("{customerId}")]
        public async Task<IActionResult> ClearCart(int customerId)
        {
            try
            {
                var cart = await _cartService.ClearCartAsync(customerId);
                var response = BaseResponse<CartReadDTO>.Ok(cart, "Sepet temizlendi");
                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CartReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }
    }
}

