using AutoMapper;
using WebApiSample.DTOs.Order;
using WebApiSample.DTOs.OrderDetail;
using WebApiSample.Models;

namespace WebApiSample.AutoMappers
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order, OrderReadDTO>();
            CreateMap<OrderCreateDTO, Order>()
                .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore());
            CreateMap<OrderUpdateDTO, Order>()
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.OrderDetails, opt => opt.Ignore());
        }
    }
}

