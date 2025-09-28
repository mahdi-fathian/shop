using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp.Api.DTOs;
using MyApp.Api.Entities;

namespace MyApp.Api.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize);
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task DeleteAsync(int id);
}