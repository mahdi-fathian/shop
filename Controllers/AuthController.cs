using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyApp.Api.DTOs;
using MyApp.Api.Repositories;
using MyApp.Api.Services;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly TokenService _token;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserRepository userRepo, TokenService token, ILogger<AuthController> logger)
    {
        _userRepo = userRepo;
        _token = token;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Login attempt for user {username}", request.Username);
        var user = await _userRepo.GetByUsernameAsync(request.Username);
        if (user == null || user.Password != request.Password)
        {
            _logger.LogWarning("Failed login for user {username}", request.Username);
            return Unauthorized();
        }
        _logger.LogInformation("User {username} logged in successfully", request.Username);
        return Ok(new AuthResponse { Token = _token.CreateToken(user) });
    }

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(CreateUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Registering user {username}", request.Username);
        var existing = await _userRepo.GetByUsernameAsync(request.Username);
        if (existing != null)
        {
            _logger.LogWarning("Username {username} already exists", request.Username);
            return BadRequest("Username already exists");
        }

        var user = new MyApp.Api.Entities.User { Username = request.Username, Password = request.Password, Role = request.Role };
        await _userRepo.AddAsync(user);
        _logger.LogInformation("User {username} registered successfully", request.Username);
        return Ok("User registered successfully");
    }
}