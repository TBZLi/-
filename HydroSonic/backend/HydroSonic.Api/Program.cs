using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<HydroSonic.Api.Services.AuthService>();

builder.Services.AddScoped<IDbConnection>(sp => 
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5),
            ValidIssuer = "HydroSonic",
            ValidAudience = "HydroSonic",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("HydroSonic_Super_Secret_Key_2025_!@#$%"))
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "请输入 JWT Token，格式：Bearer {token}",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

using (var scope = app.Services.CreateScope())
{
    var dbConnection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
    
    try
    {
        var initSqlPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "init.sql");
        if (System.IO.File.Exists(initSqlPath))
        {
            var sqlContent = System.IO.File.ReadAllText(initSqlPath);
            var sqlBlocks = sqlContent.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var block in sqlBlocks)
            {
                var trimmedBlock = block.Trim();
                if (!string.IsNullOrEmpty(trimmedBlock))
                {
                    try
                    {
                        dbConnection.Execute(trimmedBlock);
                    }
                    catch
                    {
                    }
                }
            }
        }
    }
    catch
    {
    }

    try
    {
        var songCount = dbConnection.QuerySingleOrDefault<int>("SELECT COUNT(*) FROM Songs");
        if (songCount == 0)
        {
            var songsJsonPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "songs.json");
            if (System.IO.File.Exists(songsJsonPath))
            {
                var jsonContent = System.IO.File.ReadAllText(songsJsonPath);
                var songs = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(jsonContent);
                
                if (songs != null && songs.Count > 0)
                {
                    foreach (var song in songs)
                    {
                        dbConnection.Execute(@"
                            INSERT INTO Songs (Title, Artist, Genre, Duration, CoverPath, FilePath)
                            VALUES (@Title, @Artist, @Genre, @Duration, '', '')", song);
                    }
                }
            }
        }
    }
    catch
    {
    }
}

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    var originalBodyStream = context.Response.Body;
    using (var responseBody = new MemoryStream())
    {
        context.Response.Body = responseBody;
        try
        {
            await next();
            
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseBodyContent = await new StreamReader(responseBody).ReadToEndAsync();
            
            context.Response.Body = originalBodyStream;
            
            if (!string.IsNullOrEmpty(responseBodyContent))
            {
                try
                {
                    var jsonObj = JObject.Parse(responseBodyContent);
                    if (jsonObj.ContainsKey("success"))
                    {
                        await context.Response.WriteAsync(responseBodyContent);
                        return;
                    }
                }
                catch
                {
                }
            }
            
            var result = new
            {
                success = true,
                data = !string.IsNullOrEmpty(responseBodyContent) ? Newtonsoft.Json.JsonConvert.DeserializeObject(responseBodyContent) : null,
                message = "ok"
            };
            
            await context.Response.WriteAsJsonAsync(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=== 统一响应中间件捕获异常 ===");
            Console.WriteLine($"异常类型: {ex.GetType().FullName}");
            Console.WriteLine($"异常消息: {ex.Message}");
            Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");

            var innerEx = ex.InnerException;
            while (innerEx != null)
            {
                Console.WriteLine($"--- 内部异常 ---");
                Console.WriteLine($"类型: {innerEx.GetType().FullName}");
                Console.WriteLine($"消息: {innerEx.Message}");
                innerEx = innerEx.InnerException;
            }
            Console.WriteLine("================================");

            context.Response.Body = originalBodyStream;
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new
            {
                success = false,
                data = (object)null,
                message = $"服务器内部错误: {ex.Message}"
            });
        }
    }
});

app.MapControllers();

app.Run();