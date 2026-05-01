using System.Data;
using System.Security.Claims;
using Dapper;
using HydroSonic.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HydroSonic.Api.Controllers;

[Route("api/queue")]
[ApiController]
[Authorize]
public class QueueController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public QueueController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpGet("room/{roomId}")]
    public IActionResult GetQueueByRoom(int roomId)
    {
        var query = @"
            SELECT 
                p.Id AS QueueId,
                p.SongId,
                s.Title,
                s.Artist,
                s.Duration,
                p.RequestedByUserId,
                p.Status,
                p.Priority
            FROM PlayQueue p
            JOIN Songs s ON p.SongId = s.Id
            WHERE p.RoomId = @RoomId
            ORDER BY p.Priority DESC, p.RequestedAt ASC";

        var queue = _dbConnection.Query(query, new { RoomId = roomId }).ToList();

        return Ok(new {
            success = true,
            data = queue,
            message = "ok"
        });
    }

    [HttpPost]
    public IActionResult AddToQueue([FromBody] QueueRequest request)
    {
        var roomExists = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT Id FROM Rooms WHERE Id = @Id",
            new { Id = request.RoomId }) > 0;

        if (!roomExists)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "房间不存在"
            });
        }

        var songExists = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT Id FROM Songs WHERE Id = @Id",
            new { Id = request.SongId }) > 0;

        if (!songExists)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "歌曲不存在"
            });
        }

        int userId = GetCurrentUserId();

        var sql = @"
            INSERT INTO PlayQueue (RoomId, SongId, RequestedByUserId, Status, Priority)
            VALUES (@RoomId, @SongId, @RequestedByUserId, 'Pending', 0)
            SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var newId = _dbConnection.QuerySingle<int>(sql, new {
            RoomId = request.RoomId,
            SongId = request.SongId,
            RequestedByUserId = userId
        });

        var newQueueItem = _dbConnection.QuerySingle(
            @"SELECT 
                p.Id AS QueueId,
                p.SongId,
                s.Title,
                s.Artist,
                s.Duration,
                p.RequestedByUserId,
                p.Status,
                p.Priority
            FROM PlayQueue p
            JOIN Songs s ON p.SongId = s.Id
            WHERE p.Id = @Id",
            new { Id = newId });

        return Ok(new {
            success = true,
            data = newQueueItem,
            message = "点歌成功"
        });
    }

    [HttpPut("{id}/priority")]
    [Authorize(Roles = "Admin")]
    public IActionResult SetPriority(int id)
    {
        var queueItem = _dbConnection.QuerySingleOrDefault<PlayQueue>(
            "SELECT * FROM PlayQueue WHERE Id = @Id",
            new { Id = id });

        if (queueItem == null)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "队列项不存在"
            });
        }

        var maxPriority = _dbConnection.QuerySingleOrDefault<int?>(
            "SELECT MAX(Priority) FROM PlayQueue WHERE RoomId = @RoomId",
            new { RoomId = queueItem.RoomId }) ?? 0;

        _dbConnection.Execute(
            "UPDATE PlayQueue SET Priority = @Priority WHERE Id = @Id",
            new { Priority = maxPriority + 1, Id = id });

        return Ok(new {
            success = true,
            data = new { queueId = id, priority = maxPriority + 1 },
            message = "置顶成功"
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult RemoveFromQueue(int id)
    {
        var queueItem = _dbConnection.QuerySingleOrDefault<PlayQueue>(
            "SELECT * FROM PlayQueue WHERE Id = @Id",
            new { Id = id });

        if (queueItem == null)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "队列项不存在"
            });
        }

        _dbConnection.Execute(
            "DELETE FROM PlayQueue WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "删除成功"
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

public class QueueRequest
{
    public int RoomId { get; set; }
    public int SongId { get; set; }
}