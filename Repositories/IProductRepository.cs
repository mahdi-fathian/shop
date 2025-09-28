using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Api.DTOs;
using MyApp.Api.Entities;

namespace MyApp.Api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<PagedResult<Product>> GetPagedAsync(int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}