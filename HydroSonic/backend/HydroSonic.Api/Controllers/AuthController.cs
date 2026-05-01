using Microsoft.AspNetCore.Mvc;
using HydroSonic.Api.Services;

namespace HydroSonic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        string? token = _authService.Login(request.Username, request.Password);

        if (token == null)
        {
            return Unauthorized(new
            {
                success = false,
                data = (object)null,
                message = "用户名或密码错误"
            });
        }

        return Ok(new
        {
            success = true,
            data = new
            {
                token = token,
                username = request.Username,
                role = GetRoleFromToken(token)
            },
            message = "登录成功"
        });
    }

    private string GetRoleFromToken(string token)
    {
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role);
        return roleClaim?.Value ?? "User";
    }
}

public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}