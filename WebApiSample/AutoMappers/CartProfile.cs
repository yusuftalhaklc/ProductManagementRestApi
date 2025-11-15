using AutoMapper;
using WebApiSample.DTOs.Cart;
using WebApiSample.Models;

namespace WebApiSample.AutoMappers
{
    public class CartProfile : Profile
    {
        public CartProfile()
        {
            CreateMap<Cart, CartReadDTO>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.Fullname : ""))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.CartItems != null ? src.CartItems.Sum(i => (i.Product != null ? i.Product.Price : i.UnitPrice) * i.Quantity) : 0))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems != null ? src.CartItems : new List<CartItem>()));
            
            CreateMap<CartItem, CartItemDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : ""))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Product != null ? src.Product.Price : src.UnitPrice));
            
            CreateMap<CartItemCreateDTO, CartItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CartId, opt => opt.Ignore())
                .ForMember(dest => dest.UnitPrice, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore());
        }
    }
}

