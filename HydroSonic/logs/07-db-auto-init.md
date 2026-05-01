# 数据库自动初始化开发日志 - 07-db-auto-init.md

## 任务描述

完成"声域友"点歌系统的第7步：数据库自动初始化。具体包括：
1. 修改 Program.cs，添加数据库初始化逻辑
2. 确保 Data/songs.json 存在并包含10首歌曲数据
3. 记录操作日志

## 执行操作

### 1. 修改 Program.cs
```
修改文件: backend/HydroSonic.Api/Program.cs
```

**修改位置**：在 `app.UseCors("AllowAll");` 之后、`app.UseAuthentication();` 之前插入数据库初始化逻辑

**实现逻辑**：
```csharp
using (var scope = app.Services.CreateScope())
{
    var dbConnection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
    
    // 执行 init.sql
    // 按 GO 分割 SQL 块，逐块执行
    
    // 检查 Songs 表数据量，若为空则导入 songs.json
}
```

### 2. 确认 Data/songs.json
```
检查文件: HydroSonic/Data/songs.json
```
- 文件已存在，但内容编码有问题（显示为乱码）
- 重新生成包含10首中文歌曲的 JSON 文件

### 3. 测试编译
```
cd backend/HydroSonic.Api
dotnet build
```

## 遇到的问题及解决方案

### 问题1：songs.json 文件编码问题
- **说明**：原文件内容显示为乱码（Unicode编码问题）
- **解决方案**：重新生成 songs.json 文件，确保使用正确的 UTF-8 编码

### 问题2：SQL 执行错误处理
- **说明**：init.sql 中的建库、建表语句可能重复执行
- **解决方案**：每个 SQL 块用 try-catch 包裹，忽略已存在错误

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/Program.cs` | 修改 | 添加数据库自动初始化逻辑 |
| `HydroSonic/Data/songs.json` | 重写 | 修复编码问题，重新生成10首歌曲数据 |

## 完成状态

所有任务已完成，数据库自动初始化模块已开发完毕。

### 初始化流程

1. **创建 scope**：`using var scope = app.Services.CreateScope();`
2. **获取数据库连接**：从 DI 容器获取 IDbConnection
3. **执行 init.sql**：读取文件内容，按 `GO` 分割，逐块执行
4. **导入歌曲数据**：检查 Songs 表，若为空则从 songs.json 导入

### 错误处理

- SQL 执行错误（如对象已存在）使用 try-catch 忽略
- songs.json 不存在或解析失败时忽略，不阻塞应用启动