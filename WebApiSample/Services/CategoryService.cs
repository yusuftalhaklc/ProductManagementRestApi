using AutoMapper;
using WebApiSample.DTOs;
using WebApiSample.DTOs.Category;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<CategoryReadDTO> CreateCategoryAsync(CategoryCreateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length <= 2)
            {
                throw new BadRequestException("Kategori ismi minimum 2 ve geçerli bir isme sahip olmalıdır.");
            }

            var entity = _mapper.Map<Category>(dto);
            await _repository.CreateAsync(entity);

            return _mapper.Map<CategoryReadDTO>(entity);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new NotFoundException("Kategori bulunamadı.");
            }
            await _repository.SoftDeleteAsync(entity);
        }

        public async Task<List<CategoryReadDTO>> GetAllCategoriesAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<List<CategoryReadDTO>>(entities);
        }

        public async Task<CategoryReadDTO> UpdateCategoryAsync(CategoryUpdateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length < 2)
            {
                throw new BadRequestException("Kategori ismi minimum 2 karakter ve geçerli bir isme sahip olmalıdır.");
            }

            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new NotFoundException("Kategori bulunamadı.");
            }

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
            return _mapper.Map<CategoryReadDTO>(entity);
        }
    }
}
