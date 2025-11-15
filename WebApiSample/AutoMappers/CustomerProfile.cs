using AutoMapper;
using WebApiSample.DTOs.Customer;
using WebApiSample.Models;

namespace WebApiSample.AutoMappers
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerReadDTO>()
                .ForMember(dest => dest.Fullname, opt => opt.MapFrom(src => src.Fullname));
            CreateMap<CustomerCreateDTO, Customer>();
            CreateMap<CustomerUpdateDTO, Customer>();
        }
    }
}

