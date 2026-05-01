# 后端收尾微调开发日志 - 08-backend-cleanup.md

## 任务描述

完成"声域友"点歌系统的第8步：后端收尾微调。具体包括：
1. 修改 AuthService.cs - 在 JWT Token 中添加 NameIdentifier Claim
2. 修改 Program.cs - 修复双重 JSON 包装问题
3. 验证编译并记录日志

## 执行操作

### 1. 修改 AuthService.cs
```
修改文件: backend/HydroSonic.Api/Services/AuthService.cs
```

**修改内容**：在 GenerateJwtToken 方法中添加 NameIdentifier Claim

```csharp
// 查询用户 ID
var user = _dbConnection.QuerySingle<User>("SELECT Id FROM Users WHERE Username = @Username", new { Username = username });

// 在 claims 数组中添加
new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
```

### 2. 修改 Program.cs
```
修改文件: backend/HydroSonic.Api/Program.cs
```

**修改内容**：
- 添加 using Newtonsoft.Json.Linq;
- 修改中间件逻辑，检查响应是否已包含 "success" 字段

**实现逻辑**：
```csharp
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

// 否则进行包装
var result = new { success = true, data = ..., message = "ok" };
```

### 3. 测试编译
```
cd backend/HydroSonic.Api
dotnet build
```

## 遇到的问题及解决方案

### 问题1：双重 JSON 包装
- **说明**：Controller 返回的响应已经是 { success, data, message } 格式，中间件又包了一层
- **解决方案**：在中间件中检查响应是否已包含 "success" 字段，已包含则直接透传

### 问题2：NameIdentifier Claim
- **说明**：需要在 JWT Token 中添加用户 ID
- **解决方案**：在 GenerateJwtToken 方法中查询数据库获取用户 ID，添加到 claims 数组

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/Services/AuthService.cs` | 修改 | 添加 NameIdentifier Claim |
| `backend/HydroSonic.Api/Program.cs` | 修改 | 修复双重 JSON 包装问题 |

## 完成状态

所有任务已完成，后端收尾微调已完成。

### 修改要点

**AuthService.cs**
- 在 JWT Token 中添加了 NameIdentifier Claim（用户 ID）
- 登录后可通过 `User.FindFirst(ClaimTypes.NameIdentifier)?.Value` 获取用户 ID

**Program.cs**
- 添加了 Newtonsoft.Json.Linq 引用
- 中间件现在会检查响应是否已包含 "success" 字段
- 如果已包含则直接透传，避免双重包装
- 异常处理保持不变