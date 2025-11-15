using AutoMapper;
using WebApiSample.DTOs.Customer;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;
        public CustomerService(ICustomerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<CustomerReadDTO> CreateCustomerAsync(CustomerCreateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Surname))
            {
                throw new BadRequestException("Müşteri adı ve soyadı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains("@"))
            {
                throw new BadRequestException("Geçerli bir e-posta adresi giriniz.");
            }

            var entity = _mapper.Map<Customer>(dto);
            await _repository.CreateAsync(entity);

            return _mapper.Map<CustomerReadDTO>(entity);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }
            await _repository.SoftDeleteAsync(entity);
        }

        public async Task<List<CustomerReadDTO>> GetAllCustomersAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<CustomerReadDTO>>(entities);
        }

        public async Task<CustomerReadDTO> UpdateCustomerAsync(CustomerUpdateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Surname))
            {
                throw new BadRequestException("Müşteri adı ve soyadı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains("@"))
            {
                throw new BadRequestException("Geçerli bir e-posta adresi giriniz.");
            }

            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new NotFoundException("Müşteri bulunamadı.");
            }

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
            return _mapper.Map<CustomerReadDTO>(entity);
        }
    }
}

