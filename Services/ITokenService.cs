using MyApp.Api.Entities;

namespace MyApp.Api.Services;

public interface ITokenService
{
    string CreateToken(User user);
}