using Microsoft.AspNetCore.Mvc;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Order;
using WebApiSample.Exceptions;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                var response = BaseResponse<OrderReadDTO>.Ok(order, "Sipariş başarıyla getirildi");
                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<OrderReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<OrderReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPost("purchase/{customerId}")]
        public async Task<IActionResult> PurchaseCart(int customerId)
        {
            try
            {
                var order = await _orderService.PurchaseCartAsync(customerId);
                var response = BaseResponse<OrderReadDTO>.Ok(order, "Sepet başarıyla satın alındı");
                return StatusCode(201, response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<OrderReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<OrderReadDTO>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<OrderReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            try
            {
                var orders = await _orderService.GetCustomerOrdersAsync(customerId);
                var response = BaseResponse<List<OrderReadDTO>>.Ok(orders, "Siparişleriniz başarıyla listelendi");
                return Ok(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<List<OrderReadDTO>>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<List<OrderReadDTO>>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }
    }
}

