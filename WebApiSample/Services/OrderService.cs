using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApiSample.DTOs.Order;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;
        
        public OrderService(
            IOrderRepository repository, 
            ICustomerRepository customerRepository,
            IProductRepository productRepository,
            ICartRepository cartRepository,
            IMapper mapper)
        {
            _repository = repository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _cartRepository = cartRepository;
            _mapper = mapper;
        }

        public async Task<OrderReadDTO> GetOrderByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new NotFoundException("Sipariş bulunamadı.");
            }
            return _mapper.Map<OrderReadDTO>(entity);
        }

        public async Task<OrderReadDTO> PurchaseCartAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var cart = await _cartRepository.GetCartAsync(customerId);
            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                throw new BadRequestException("Sepetiniz boş. Lütfen önce sepete ürün ekleyin.");
            }

            var order = new Order
            {
                CustomerId = customerId,
                OrderDetails = new List<OrderDetail>()
            };

            decimal totalAmount = 0;

            var productsToUpdate = new List<(Product product, int quantity)>();
            
            foreach (var cartItem in cart.CartItems)
            {
                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null)
                {
                    throw new NotFoundException($"Ürün bulunamadı. ProductId: {cartItem.ProductId}");
                }

                if (product.Stock < cartItem.Quantity)
                {
                    throw new BadRequestException($"Yetersiz stok. Ürün: {product.Name}, Mevcut stok: {product.Stock}, İstenen: {cartItem.Quantity}");
                }

                var orderDetail = new OrderDetail
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice
                };

                order.OrderDetails.Add(orderDetail);
                totalAmount += orderDetail.UnitPrice * orderDetail.Quantity;

                productsToUpdate.Add((product, cartItem.Quantity));
            }

            foreach (var (product, quantity) in productsToUpdate)
            {
                try
                {
                    var currentProduct = await _productRepository.GetByIdAsync(product.Id);
                    if (currentProduct == null)
                    {
                        throw new NotFoundException($"Ürün bulunamadı. ProductId: {product.Id}");
                    }

                    if (!product.RowVersion.SequenceEqual(currentProduct.RowVersion))
                    {
                        throw new ConflictException($"Ürün '{currentProduct.Name}' başka bir işlem tarafından güncellenmiş. Lütfen sepeti yenileyip tekrar deneyin.");
                    }

                    if (currentProduct.Stock < quantity)
                    {
                        throw new BadRequestException($"Yetersiz stok. Ürün: {currentProduct.Name}, Mevcut stok: {currentProduct.Stock}, İstenen: {quantity}");
                    }

                    currentProduct.Stock -= quantity;
                    await _productRepository.UpdateAsync(currentProduct);
                }
                catch (Exception Ex)
                {
                    throw new BadRequestException($"Ürün başka bir işlem tarafından güncellenmiş. Lütfen sepeti yenileyip tekrar deneyin.");
                }
            }

            order.TotalAmount = totalAmount;
            await _repository.CreateAsync(order);
            await _cartRepository.ClearCartAsync(customerId);

            return _mapper.Map<OrderReadDTO>(order);
        }

        public async Task<List<OrderReadDTO>> GetCustomerOrdersAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var allOrders = await _repository.GetAllAsync();
            var customerOrders = allOrders.Where(o => o.CustomerId == customerId).ToList();
            
            return _mapper.Map<List<OrderReadDTO>>(customerOrders);
        }
    }
}

