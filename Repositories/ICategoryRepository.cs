using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Api.DTOs;
using MyApp.Api.Entities;

namespace MyApp.Api.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<PagedResult<Category>> GetPagedAsync(int page, int pageSize);
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}