using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApiSample.Context;
using WebApiSample.DTOs.Product;
using WebApiSample.Models;
using WebApiSample.Repositories.Interfaces;

namespace WebApiSample.Repositories
{
    public class EFProductRepository : Repository<Product>, IProductRepository
    {
        public EFProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<FilteredDto<Product>> GetFilteredProducts(string q, int pageIndex, int pageSize)
        {
            var query = _context.Set<Product>().AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(p => p.Name.Contains(q) || p.Description.Contains(q));
            }

            var totalItems = await query.CountAsync();

            var data = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            data ??= new List<Product>();

            var result = new FilteredDto<Product>()
            {
                Data = data,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalCount = totalItems
            };

            return result;
        }

    }
}
