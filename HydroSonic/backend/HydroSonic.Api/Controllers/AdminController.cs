using System.Data;
using System.Dynamic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HydroSonic.Api.Controllers;

[Route("api/admin")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IDbConnection _dbConnection;

    public AdminController(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        var today = DateTime.Today;

        var roomCount = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT COUNT(*) FROM Rooms");

        var todayOrderCount = _dbConnection.QuerySingleOrDefault<int>(@"
            SELECT COUNT(*) FROM Orders 
            WHERE CAST(CreatedAt AS DATE) = @Today",
            new { Today = today });

        var todayRevenue = _dbConnection.QuerySingleOrDefault<decimal>(@"
            SELECT COALESCE(SUM(Amount), 0) FROM Orders 
            WHERE CAST(CreatedAt AS DATE) = @Today AND Status = 'Completed'",
            new { Today = today });

        var userCount = _dbConnection.QuerySingleOrDefault<int>(
            "SELECT COUNT(*) FROM Users");

        var dashboard = new {
            roomCount = roomCount,
            todayOrderCount = todayOrderCount,
            todayRevenue = todayRevenue,
            userCount = userCount
        };

        return Ok(new {
            success = true,
            data = dashboard,
            message = "ok"
        });
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        try
        {
            var settings = _dbConnection.Query(@"
                SELECT [Key], [Value] FROM SystemSettings").ToList();

            var result = new ExpandoObject() as IDictionary<string, object>;
            foreach (var setting in settings)
            {
                var key = setting.Key;
                var value = setting.Value;
                result[key] = value;
            }

            return Ok(new {
                success = true,
                data = result,
                message = "ok"
            });
        }
        catch
        {
            return Ok(new {
                success = true,
                data = new { },
                message = "ok"
            });
        }
    }

    [HttpPut("settings")]
    public IActionResult UpdateSettings([FromBody] Dictionary<string, string> settings)
    {
        try
        {
            _dbConnection.Execute(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SystemSettings')
                BEGIN
                    CREATE TABLE SystemSettings (
                        Id INT PRIMARY KEY IDENTITY,
                        [Key] NVARCHAR(100) NOT NULL UNIQUE,
                        [Value] NVARCHAR(MAX) NOT NULL
                    )
                END");
        }
        catch
        {
        }

        foreach (var setting in settings)
        {
            _dbConnection.Execute(@"
                MERGE INTO SystemSettings AS Target
                USING (SELECT @Key AS [Key], @Value AS [Value]) AS Source
                ON Target.[Key] = Source.[Key]
                WHEN MATCHED THEN 
                    UPDATE SET Target.[Value] = Source.[Value]
                WHEN NOT MATCHED THEN
                    INSERT ([Key], [Value]) VALUES (Source.[Key], Source.[Value]);",
                new { Key = setting.Key, Value = setting.Value });
        }

        return Ok(new {
            success = true,
            data = settings,
            message = "设置更新成功"
        });
    }

    #region 房间管理

    [HttpGet("rooms")]
    public IActionResult GetRooms()
    {
        var rooms = _dbConnection.Query(@"
            SELECT * FROM Rooms ORDER BY Id ASC").ToList();

        return Ok(new {
            success = true,
            data = rooms,
            message = "ok"
        });
    }

    [HttpPut("rooms/{id}/status")]
    public IActionResult UpdateRoomStatus(int id, [FromBody] dynamic body)
    {
        string status = body.status;

        _dbConnection.Execute(@"
            UPDATE Rooms SET Status = @Status WHERE Id = @Id",
            new { Id = id, Status = status });

        var room = _dbConnection.QuerySingleOrDefault(@"
            SELECT * FROM Rooms WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = room,
            message = "房间状态更新成功"
        });
    }

    #endregion

    #region 歌曲管理

    [HttpGet("songs")]
    public IActionResult GetSongsForAdmin([FromQuery] string? search, [FromQuery] string? genre, [FromQuery] int? page = 1, [FromQuery] int? pageSize = 10)
    {
        var sqlConditions = new List<string>();
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(search))
        {
            sqlConditions.Add("(Title LIKE @Search OR Artist LIKE @Search)");
            parameters.Add("Search", "%" + search + "%");
        }

        if (!string.IsNullOrEmpty(genre))
        {
            sqlConditions.Add("Genre = @Genre");
            parameters.Add("Genre", genre);
        }

        string whereClause = sqlConditions.Count > 0 ? "WHERE " + string.Join(" AND ", sqlConditions) : "";

        string countSql = "SELECT COUNT(*) FROM Songs " + whereClause;
        int total = _dbConnection.QuerySingleOrDefault<int>(countSql, parameters);

        int offset = (page.Value - 1) * pageSize.Value;
        string dataSql = $@"
            SELECT * FROM Songs {whereClause}
            ORDER BY Id ASC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        parameters.Add("Offset", offset);
        parameters.Add("PageSize", pageSize.Value);

        var list = _dbConnection.Query(dataSql, parameters).ToList();

        return Ok(new {
            success = true,
            data = new { total, list },
            message = "ok"
        });
    }

    [HttpPost("songs")]
    public IActionResult CreateSong([FromBody] dynamic body)
    {
        string title = body.title;
        string artist = body.artist;
        string genre = body.genre;
        int duration = body.duration;

        var newId = _dbConnection.QuerySingleOrDefault<int>(@"
            INSERT INTO Songs (Title, Artist, Genre, Duration, CoverUrl, AudioUrl, PlayCount)
            VALUES (@Title, @Artist, @Genre, @Duration, '', '', 0);
            SELECT SCOPE_IDENTITY();",
            new { Title = title, Artist = artist, Genre = genre, Duration = duration });

        var song = _dbConnection.QuerySingleOrDefault(@"
            SELECT * FROM Songs WHERE Id = @Id",
            new { Id = newId });

        return Ok(new {
            success = true,
            data = song,
            message = "歌曲创建成功"
        });
    }

    [HttpPut("songs/{id}")]
    public IActionResult UpdateSong(int id, [FromBody] dynamic body)
    {
        string title = body.title;
        string artist = body.artist;
        string genre = body.genre;
        int duration = body.duration;

        _dbConnection.Execute(@"
            UPDATE Songs 
            SET Title = @Title, Artist = @Artist, Genre = @Genre, Duration = @Duration
            WHERE Id = @Id",
            new { Id = id, Title = title, Artist = artist, Genre = genre, Duration = duration });

        var song = _dbConnection.QuerySingleOrDefault(@"
            SELECT * FROM Songs WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = song,
            message = "歌曲更新成功"
        });
    }

    [HttpDelete("songs/{id}")]
    public IActionResult DeleteSong(int id)
    {
        _dbConnection.Execute(@"
            DELETE FROM Songs WHERE Id = @Id",
            new { Id = id });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "歌曲删除成功"
        });
    }

    #endregion

    #region 账户管理

    [HttpGet("accounts")]
    public IActionResult GetAccounts([FromQuery] string? search, [FromQuery] int? page = 1, [FromQuery] int? pageSize = 10)
    {
        var sqlConditions = new List<string>();
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(search))
        {
            sqlConditions.Add("Username LIKE @Search");
            parameters.Add("Search", "%" + search + "%");
        }

        string whereClause = sqlConditions.Count > 0 ? "WHERE " + string.Join(" AND ", sqlConditions) : "";

        string countSql = "SELECT COUNT(*) FROM Users " + whereClause;
        int total = _dbConnection.QuerySingleOrDefault<int>(countSql, parameters);

        int offset = (page.Value - 1) * pageSize.Value;
        string dataSql = $@"
            SELECT Id, Username, Role, Balance, Status, CreatedAt FROM Users {whereClause}
            ORDER BY Id ASC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        parameters.Add("Offset", offset);
        parameters.Add("PageSize", pageSize.Value);

        var list = _dbConnection.Query(dataSql, parameters).ToList();

        return Ok(new {
            success = true,
            data = new { total, list },
            message = "ok"
        });
    }

    [HttpPut("accounts/{id}/status")]
    public IActionResult UpdateAccountStatus(int id, [FromBody] dynamic body)
    {
        string status = body.status;

        _dbConnection.Execute(@"
            UPDATE Users SET Status = @Status WHERE Id = @Id",
            new { Id = id, Status = status });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "账户状态更新成功"
        });
    }

    [HttpPut("accounts/{id}/balance")]
    public IActionResult UpdateAccountBalance(int id, [FromBody] dynamic body)
    {
        decimal balance = body.balance;

        _dbConnection.Execute(@"
            UPDATE Users SET Balance = @Balance WHERE Id = @Id",
            new { Id = id, Balance = balance });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "账户余额更新成功"
        });
    }

    [HttpPost("accounts")]
    public IActionResult CreateAccount([FromBody] CreateAccountRequest request)
    {
        string username = request.Username;
        string password = request.Password;
        string role = request.Role;

        // 检查用户名是否已存在
        var existingUser = _dbConnection.QuerySingleOrDefault<dynamic>(
            "SELECT * FROM Users WHERE Username = @Username",
            new { Username = username });

        if (existingUser != null)
        {
            return BadRequest(new {
                success = false,
                data = (object)null,
                message = "用户名已存在"
            });
        }

        // SHA256 哈希密码
        string hashedPassword = ComputeSha256Hash(password);

        // 创建用户
        var newId = _dbConnection.QuerySingleOrDefault<int>(@"
            INSERT INTO Users (Username, PasswordHash, Role, Status, Balance) 
            VALUES (@Username, @Hash, @Role, 'Active', 0);
            SELECT SCOPE_IDENTITY();",
            new { Username = username, Hash = hashedPassword, Role = role });

        // 获取新创建的用户
        var newUser = _dbConnection.QuerySingleOrDefault(@"
            SELECT * FROM Users WHERE Id = @Id",
            new { Id = newId });

        return Ok(new {
            success = true,
            data = newUser,
            message = "用户创建成功"
        });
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

    #endregion

    #region 订单管理

    [HttpGet("orders")]
    public IActionResult GetOrdersForAdmin([FromQuery] int? page = 1, [FromQuery] int? pageSize = 10)
    {
        string countSql = "SELECT COUNT(*) FROM Orders";
        int total = _dbConnection.QuerySingleOrDefault<int>(countSql);

        int offset = (page.Value - 1) * pageSize.Value;
        string dataSql = $@"
            SELECT * FROM Orders
            ORDER BY Id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var parameters = new { Offset = offset, PageSize = pageSize.Value };
        var list = _dbConnection.Query(dataSql, parameters).ToList();

        return Ok(new {
            success = true,
            data = new { total, list },
            message = "ok"
        });
    }

    [HttpPut("orders/{id}/status")]
    public IActionResult UpdateOrderStatus(int id, [FromBody] dynamic body)
    {
        string status = body.status;

        _dbConnection.Execute(@"
            UPDATE Orders SET Status = @Status WHERE Id = @Id",
            new { Id = id, Status = status });

        return Ok(new {
            success = true,
            data = (object)null,
            message = "订单状态更新成功"
        });
    }

    #endregion

    public class CreateAccountRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}