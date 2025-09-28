using System.Threading.Tasks;
using MyApp.Api.Entities;

namespace MyApp.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task AddAsync(User user);
}