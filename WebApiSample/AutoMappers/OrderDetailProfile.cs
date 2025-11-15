using AutoMapper;
using WebApiSample.DTOs.OrderDetail;
using WebApiSample.Models;

namespace WebApiSample.AutoMappers
{
    public class OrderDetailProfile : Profile
    {
        public OrderDetailProfile()
        {
            CreateMap<OrderDetail, OrderDetailReadDTO>();
        }
    }
}

