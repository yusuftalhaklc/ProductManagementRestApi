using Microsoft.AspNetCore.Mvc;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Customer;
using WebApiSample.Exceptions;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            try
            {
                var customers = await _customerService.GetAllCustomersAsync();
                var response = BaseResponse<List<CustomerReadDTO>>.Ok(customers, "Müşteriler başarıyla listelendi");
                return Ok(response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<List<CustomerReadDTO>>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (NotFoundException ex)
            {
                var response = BaseResponse<List<CustomerReadDTO>>.Fail(ex.Message);
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<List<CustomerReadDTO>>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CustomerCreateDTO dto)
        {
            try
            {
                var createdCustomer = await _customerService.CreateCustomerAsync(dto);
                var response = BaseResponse<CustomerReadDTO>.Ok(createdCustomer, "Müşteri başarıyla oluşturuldu");
                return StatusCode(201, response);
            }
            catch (BadRequestException ex)
            {
                var response = BaseResponse<CustomerReadDTO>.Fail(ex.Message);
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                var response = BaseResponse<CustomerReadDTO>.Fail("Sunucu hatası: " + ex.Message);
                return StatusCode(500, response);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer([FromBody] CustomerUpdateDTO dto, [FromRoute] int id)
        {
            try
            {
                dto.Id = id;
                var customer = await _customerService.UpdateCustomerAsync(dto);
                return Ok(BaseResponse<CustomerReadDTO>.Ok(customer, "Müşteri güncellendi."));
            }
            catch (BadRequestException ex)
            {
                return BadRequest(BaseResponse<CustomerReadDTO>.Fail(ex.Message));
            }
            catch (NotFoundException ex)
            {
                return NotFound(BaseResponse<CustomerReadDTO>.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, BaseResponse<CustomerReadDTO>.Fail("Sunucu hatası: " + ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            try
            {
                await _customerService.DeleteCustomerAsync(id);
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

