using System.Data;
using System.Security.Claims;
using Dapper;
using HydroSonic.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HydroSonic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public FavoritesController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpGet]
    public IActionResult GetFavorites()
    {
        int userId = GetCurrentUserId();

        var query = @"
            SELECT s.* FROM UserFavorites uf
            JOIN Songs s ON uf.SongId = s.Id
            WHERE uf.UserId = @UserId";

        var favorites = _dbConnection.Query<Song>(query, new { UserId = userId }).ToList();

        return Ok(new {
            success = true,
            data = favorites,
            message = "ok"
        });
    }

    [HttpPost("{songId}")]
    public IActionResult AddFavorite(int songId)
    {
        var songExists = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT Id FROM Songs WHERE Id = @Id",
            new { Id = songId }) > 0;

        if (!songExists)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "歌曲不存在"
            });
        }

        int userId = GetCurrentUserId();

        var exists = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT COUNT(*) FROM UserFavorites WHERE UserId = @UserId AND SongId = @SongId",
            new { UserId = userId, SongId = songId }) > 0;

        if (exists)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "已收藏该歌曲"
            });
        }

        _dbConnection.Execute(
            "INSERT INTO UserFavorites (UserId, SongId) VALUES (@UserId, @SongId)",
            new { UserId = userId, SongId = songId });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "收藏成功"
        });
    }

    [HttpDelete("{songId}")]
    public IActionResult RemoveFavorite(int songId)
    {
        int userId = GetCurrentUserId();

        var exists = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT COUNT(*) FROM UserFavorites WHERE UserId = @UserId AND SongId = @SongId",
            new { UserId = userId, SongId = songId }) > 0;

        if (!exists)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "未收藏该歌曲"
            });
        }

        _dbConnection.Execute(
            "DELETE FROM UserFavorites WHERE UserId = @UserId AND SongId = @SongId",
            new { UserId = userId, SongId = songId });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "取消收藏成功"
        });
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        {
            return userId;
        }

        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        if (!string.IsNullOrEmpty(username))
        {
            var user = _dbConnection.QuerySingleOrDefault<User>(
                "SELECT Id FROM Users WHERE Username = @Username",
                new { Username = username });
            if (user != null)
            {
                return user.Id;
            }
        }

        throw new InvalidOperationException("无法获取当前用户ID");
    }
}