using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MyApp.Api.Data;
using MyApp.Api.DTOs;
using MyApp.Api.Entities;
using MyApp.Api.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    private readonly ICacheService _cache;

    public ProductRepository(AppDbContext context, ICacheService cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize)
    {
        var cacheKey = $"products_page_{page}_size_{pageSize}";
        var cached = await _cache.GetAsync<PagedResult<Product>>(cacheKey);
        if (cached != null)
        {
            return cached;
        }

        var query = _context.Products.Include(p => p.Category).AsQueryable();
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var result = new PagedResult<Product> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5));
        return result;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        // Invalidate cache - simplistic, in real app invalidate specific keys
        await _cache.RemoveAsync("products_page_1_size_10");
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        await _cache.RemoveAsync("products_page_1_size_10");
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            await _cache.RemoveAsync("products_page_1_size_10");
        }
    }
}