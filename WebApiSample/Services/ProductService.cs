using AutoMapper;
using WebApiSample.DTOs.Product;
using WebApiSample.Exceptions;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;
using WebApiSample.Services.Interfaces;

namespace WebApiSample.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;
        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ProductReadDTO> CreateProductAsync(ProductCreateDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.Price < 0)
            {
                throw new BadRequestException("Ürün ismi geçerli olmalı ve fiyat negatif olamaz."); 
            }

            var entity = _mapper.Map<Product>(dto);

            await _repository.CreateAsync(entity);
            return _mapper.Map<ProductReadDTO>(entity);
        }

        public async Task DeleteProductAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new NotFoundException("Ürün bulunamadı.");
            }
            await _repository.SoftDeleteAsync(entity);
        }
        public async Task<FilteredDto<ProductReadDTO>> GetFilteredProductsAsync(ProductFilter filter)
        {
            var result = await _repository.GetFilteredProducts(filter.q ?? string.Empty, filter.PageIndex, filter.PageSize);

            var mappedData = _mapper.Map<List<ProductReadDTO>>(result.Data);

            var mappedResult = new FilteredDto<ProductReadDTO>()
            {
                Data = mappedData,
                PageIndex = result.PageIndex,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return mappedResult;
        }


        public async Task<ProductReadDTO> UpdateProductAsync(ProductUpdateDTO dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new NotFoundException("Ürün bulunamadı.");
            }

            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.Price < 0)
            {
                throw new BadRequestException("Ürün ismi geçerli olmalı ve fiyat negatif olamaz.");
            }

            if (!dto.RowVersion.SequenceEqual(entity.RowVersion))
            {
                throw new ConflictException("Ürün başka bir kullanıcı tarafından güncellenmiş. Lütfen tekrar deneyin.");
            }

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
            return _mapper.Map<ProductReadDTO>(entity);
        }

        public async Task<ProductReadDTO> UpdateProductStockAsync(ProductStockUpdateDTO dto)
        {
            var entity = await _repository.GetByIdAsync(dto.ProductId);
            if (entity == null)
            {
                throw new NotFoundException("Ürün bulunamadı.");
            }

            var newStock = entity.Stock + dto.StockChange;
            if (newStock < 0)
            {
                throw new BadRequestException("Stok negatif olamaz.");
            }

            if (!dto.RowVersion.SequenceEqual(entity.RowVersion))
            {
                throw new ConflictException("Ürün başka bir kullanıcı tarafından güncellenmiş. Lütfen tekrar deneyin.");
            }

            entity.Stock = newStock;
            await _repository.UpdateAsync(entity);
            return _mapper.Map<ProductReadDTO>(entity);
        }
    }
}
