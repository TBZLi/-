using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using HydroSonic.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace HydroSonic.Api.Services;

public class AuthService
{
    private readonly IDbConnection _dbConnection;

    public AuthService(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public string? Login(string username, string password)
    {
        var user = _dbConnection.QuerySingleOrDefault<User>(
            "SELECT * FROM Users WHERE Username = @Username",
            new { Username = username });

        if (user == null)
        {
            return null;
        }

        string hashedPassword = ComputeSha256Hash(password);
        
        if (hashedPassword != user.PasswordHash)
        {
            return null;
        }

        return GenerateJwtToken(user.Username, user.Role);
    }

    private string ComputeSha256Hash(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }

    private string GenerateJwtToken(string username, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("HydroSonic_Super_Secret_Key_2025_!@#$%"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var user = _dbConnection.QuerySingle<User>("SELECT Id FROM Users WHERE Username = @Username", new { Username = username });

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: "HydroSonic",
            audience: "HydroSonic",
            claims: claims,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}