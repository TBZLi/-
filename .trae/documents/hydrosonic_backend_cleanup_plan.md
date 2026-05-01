# HydroSonic 后端收尾微调 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第8步：后端收尾微调。具体包括：

1. 修改 AuthService.cs - 在 JWT Token 中添加 NameIdentifier Claim
2. 修改 Program.cs - 修复双重 JSON 包装问题
3. 验证编译并生成日志

## 执行步骤

### 步骤 1：修改 AuthService.cs
- 在 GenerateJwtToken 方法中增加 NameIdentifier Claim
- 需要先通过 username 查询 Users 表获取 userId
- 在 claims 数组中添加：`new Claim(ClaimTypes.NameIdentifier, userId.ToString())`

### 步骤 2：修改 Program.cs 中间件
- 读取 responseBodyContent 后解析为 JObject
- 检查是否包含 "success" 字段
- 如果包含，直接透传原始响应
- 如果不包含，包装为 { success: true, data: xxx, message: "ok" }
- 异常处理保持不变

### 步骤 3：验证编译
- 运行 `dotnet build` 确保 0 错误

### 步骤 4：生成日志文件
- 在 `logs/` 目录创建 `08-backend-cleanup.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Services/AuthService.cs` | 修改 | 添加 NameIdentifier Claim |
| `backend/HydroSonic.Api/Program.cs` | 修改 | 修复双重 JSON 包装 |
| `logs/08-backend-cleanup.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改除 AuthService.cs 和 Program.cs 以外的任何文件
- 禁止删除 Program.cs 中的数据库初始化逻辑
- AuthService 需要查询数据库获取用户 ID

## 实现细节

### AuthService 修改
```csharp
// 在 GenerateJwtToken 方法中，先查询用户 ID
var user = _dbConnection.QuerySingle<User>("SELECT Id FROM Users WHERE Username = @Username", new { Username = username });
int userId = user.Id;

// 在 claims 数组中添加
new Claim(ClaimTypes.NameIdentifier, userId.ToString())
```

### Program.cs 中间件修改
```csharp
// 读取响应后
responseBody.Seek(0, SeekOrigin.Begin);
var responseBodyContent = await new StreamReader(responseBody).ReadToEndAsync();

// 尝试解析为 JObject
JObject jsonObj;
try {
    jsonObj = JObject.Parse(responseBodyContent);
} catch {
    jsonObj = null;
}

// 检查是否包含 success 字段
if (jsonObj != null && jsonObj.ContainsKey("success")) {
    // 直接透传
    context.Response.Body = originalBodyStream;
    await context.Response.WriteAsync(responseBodyContent);
    return;
}

// 否则进行包装
var result = new {
    success = true,
    data = !string.IsNullOrEmpty(responseBodyContent) ? JsonConvert.DeserializeObject(responseBodyContent) : null,
    message = "ok"
};
```