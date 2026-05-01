using System.Data;
using System.Text.Json;
using Dapper;
using HydroSonic.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HydroSonic.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SongsController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public SongsController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpGet]
    public IActionResult GetSongs([FromQuery] string? search, [FromQuery] string? genre, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? sortBy = null, [FromQuery] string? sortOrder = "desc")
    {
        var offset = (page - 1) * pageSize;
        
        var allowedSortBy = new[] { "PlayCount" };
        var allowedSortOrder = new[] { "asc", "desc" };
        
        var orderByClause = "CreatedAt DESC";
        if (!string.IsNullOrEmpty(sortBy) && allowedSortBy.Contains(sortBy))
        {
            var order = !string.IsNullOrEmpty(sortOrder) && allowedSortOrder.Contains(sortOrder.ToLower()) ? sortOrder.ToUpper() : "DESC";
            orderByClause = $"{sortBy} {order}";
        }
        
        var query = $@"
            SELECT * FROM Songs 
            WHERE (@Search IS NULL OR Title LIKE @Search OR Artist LIKE @Search)
              AND (@Genre IS NULL OR Genre = @Genre)
            ORDER BY {orderByClause}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var countQuery = @"
            SELECT COUNT(*) FROM Songs 
            WHERE (@Search IS NULL OR Title LIKE @Search OR Artist LIKE @Search)
              AND (@Genre IS NULL OR Genre = @Genre)";

        var searchParam = string.IsNullOrEmpty(search) ? null : $"%{search}%";

        var songs = _dbConnection.Query<Song>(query, new {
            Search = searchParam,
            Genre = genre,
            Offset = offset,
            PageSize = pageSize
        }).ToList();

        var total = _dbConnection.QuerySingle<int>(countQuery, new {
            Search = searchParam,
            Genre = genre
        });

        return Ok(new {
            success = true,
            data = new {
                total = total,
                list = songs
            },
            message = "ok"
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetSong(int id)
    {
        var song = _dbConnection.QuerySingleOrDefault<Song>(
            "SELECT * FROM Songs WHERE Id = @Id",
            new { Id = id });

        if (song == null)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "歌曲不存在"
            });
        }

        return Ok(new {
            success = true,
            data = song,
            message = "ok"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult CreateSong([FromBody] SongCreateRequest request)
    {
        var sql = @"
            INSERT INTO Songs (Title, Artist, Genre, Duration, CoverPath, FilePath)
            VALUES (@Title, @Artist, @Genre, @Duration, '', '')
            SELECT CAST(SCOPE_IDENTITY() AS INT)";

        var newId = _dbConnection.QuerySingle<int>(sql, new {
            Title = request.Title,
            Artist = request.Artist,
            Genre = request.Genre,
            Duration = request.Duration
        });

        var newSong = _dbConnection.QuerySingle<Song>(
            "SELECT * FROM Songs WHERE Id = @Id",
            new { Id = newId });

        return Ok(new {
            success = true,
            data = newSong,
            message = "歌曲添加成功"
        });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult UpdateSong(int id, [FromBody] SongCreateRequest request)
    {
        var existing = _dbConnection.QuerySingleOrDefault<Song>(
            "SELECT * FROM Songs WHERE Id = @Id",
            new { Id = id });

        if (existing == null)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "歌曲不存在"
            });
        }

        _dbConnection.Execute(@"
            UPDATE Songs SET 
                Title = @Title, 
                Artist = @Artist, 
                Genre = @Genre, 
                Duration = @Duration
            WHERE Id = @Id", new {
            Id = id,
            Title = request.Title,
            Artist = request.Artist,
            Genre = request.Genre,
            Duration = request.Duration
        });

        var updated = _dbConnection.QuerySingle<Song>(
            "SELECT * FROM Songs WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = updated,
            message = "歌曲更新成功"
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteSong(int id)
    {
        var existing = _dbConnection.QuerySingleOrDefault<Song>(
            "SELECT * FROM Songs WHERE Id = @Id",
            new { Id = id });

        if (existing == null)
        {
            return NotFound(new {
                success = false,
                data = (object)null,
                message = "歌曲不存在"
            });
        }

        _dbConnection.Execute(
            "DELETE FROM Songs WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "歌曲删除成功"
        });
    }

    [HttpGet("import")]
    [Authorize(Roles = "Admin")]
    public IActionResult ImportSongs()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "songs.json");
        
        if (!System.IO.File.Exists(filePath))
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "songs.json 文件不存在"
            });
        }

        var jsonContent = System.IO.File.ReadAllText(filePath);
        var songs = JsonSerializer.Deserialize<List<SongImport>>(jsonContent);

        if (songs == null || songs.Count == 0)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "导入数据为空"
            });
        }

        foreach (var song in songs)
        {
            _dbConnection.Execute(@"
                INSERT INTO Songs (Title, Artist, Genre, Duration, CoverPath, FilePath)
                VALUES (@Title, @Artist, @Genre, @Duration, '', '')", song);
        }

        return Ok(new {
            success = true,
            data = new { count = songs.Count },
            message = $"成功导入 {songs.Count} 首歌曲"
        });
    }
}

public class SongCreateRequest
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }
}

public class SongImport
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }
}