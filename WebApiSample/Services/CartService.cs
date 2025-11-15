using AutoMapper;
using WebApiSample.DTOs.Cart;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CartService(
            ICartRepository cartRepository,
            ICustomerRepository customerRepository,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _cartRepository = cartRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<CartReadDTO> GetCartAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var cart = await _cartRepository.GetCartAsync(customerId);
            
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId
                };
                await _cartRepository.AddCartAsync(cart);
            }

            return _mapper.Map<CartReadDTO>(cart);
        }

        public async Task<CartReadDTO> AddItemToCartAsync(int customerId, CartItemCreateDTO dto)
        {
            if (dto == null || dto.ProductId <= 0 || dto.Quantity <= 0)
            {
                throw new BadRequestException("Geçerli bir ürün ID'si ve miktar giriniz.");
            }

            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                throw new NotFoundException("Ürün bulunamadı.");
            }

            if (product.Stock < dto.Quantity)
            {
                throw new BadRequestException($"Yetersiz stok. Mevcut stok: {product.Stock}, İstenen: {dto.Quantity}");
            }

            var cart = await _cartRepository.GetCartAsync(customerId);
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId
                };
                await _cartRepository.AddCartAsync(cart);
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + dto.Quantity;
                if (product.Stock < newQuantity)
                {
                    throw new BadRequestException($"Yetersiz stok. Mevcut stok: {product.Stock}, Toplam istenen: {newQuantity}");
                }
                existingItem.Quantity = newQuantity;
                existingItem.UnitPrice = product.Price;
                await _cartRepository.UpdateItemAsync(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.CustomerId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };
                await _cartRepository.AddItemAsync(cartItem);
            }

            cart = await _cartRepository.GetCartAsync(customerId);
            return _mapper.Map<CartReadDTO>(cart);
        }

        public async Task<CartReadDTO> UpdateCartItemAsync(int customerId, CartItemUpdateDTO dto)
        {
            if (dto == null || dto.Quantity <= 0)
            {
                throw new BadRequestException("Miktar 0'dan büyük olmalıdır.");
            }

            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var cartItem = await _cartRepository.GetCartItemAsync(dto.Id);
            if (cartItem == null)
            {
                throw new NotFoundException("Sepet öğesi bulunamadı.");
            }

            if (cartItem.CartId != customerId)
            {
                throw new BadRequestException("Bu sepet öğesi size ait değil.");
            }

            var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
            if (product == null)
            {
                throw new NotFoundException("Ürün bulunamadı.");
            }

            if (product.Stock < dto.Quantity)
            {
                throw new BadRequestException($"Yetersiz stok. Mevcut stok: {product.Stock}, İstenen: {dto.Quantity}");
            }

            cartItem.Quantity = dto.Quantity;
            await _cartRepository.UpdateItemAsync(cartItem);

            var cart = await _cartRepository.GetCartAsync(customerId);
            return _mapper.Map<CartReadDTO>(cart);
        }

        public async Task<CartReadDTO> RemoveItemFromCartAsync(int customerId, int itemId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            var cartItem = await _cartRepository.GetCartItemAsync(itemId);
            if (cartItem == null)
            {
                throw new NotFoundException("Sepet öğesi bulunamadı.");
            }

            if (cartItem.CartId != customerId)
            {
                throw new BadRequestException("Bu sepet öğesi size ait değil.");
            }

            await _cartRepository.RemoveItemAsync(itemId);

            var cart = await _cartRepository.GetCartAsync(customerId);
            return _mapper.Map<CartReadDTO>(cart);
        }

        public async Task<CartReadDTO> ClearCartAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            await _cartRepository.ClearCartAsync(customerId);

            var cart = await _cartRepository.GetCartAsync(customerId);
            return _mapper.Map<CartReadDTO>(cart);
        }
    }
}

