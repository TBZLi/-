# HydroSonic 数据库自动初始化 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第7步：数据库自动初始化。具体包括：

1. 修改 Program.cs，添加数据库初始化逻辑
2. 确保 Data/songs.json 存在并包含10首歌曲数据
3. 生成操作日志

## 执行步骤

### 步骤 1：确认 Data/songs.json 存在
- 检查 `HydroSonic/Data/songs.json` 是否存在
- 如果不存在或内容为空，重新生成包含10首虚造歌曲的JSON文件

### 步骤 2：修改 Program.cs
- 在 `app.UseCors("AllowAll");` 之后、`app.UseAuthentication();` 之前插入数据库初始化逻辑
- 创建 scope 获取 IDbConnection
- 读取 init.sql 文件内容
- 按 `GO` 关键字分割 SQL 命令块
- 逐块执行，忽略已存在错误
- 检查 Songs 表数据量，若为空则导入 songs.json

### 步骤 3：创建日志文件
- 在 `logs/` 目录创建 `07-db-auto-init.md`

### 步骤 4：验证编译
- 运行 `dotnet build` 确保编译通过

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Program.cs` | 修改 | 添加数据库初始化逻辑 |
| `HydroSonic/Data/songs.json` | 检查/新建 | 示例歌曲数据 |
| `logs/07-db-auto-init.md` | 新建 | 操作日志 |

## 注意事项

- 禁止删除 Program.cs 中已有的任何代码
- 连接字符串从已注册的 IDbConnection 获取
- 使用 Dapper 的 Execute 方法执行 SQL
- 数据库初始化失败不应阻塞应用启动

## 初始化逻辑说明

1. **创建 scope**：`using var scope = app.Services.CreateScope();`
2. **获取 IDbConnection**：`var dbConnection = scope.ServiceProvider.GetRequiredService<IDbConnection>();`
3. **读取并执行 init.sql**：按 `GO` 分割，逐块执行
4. **检查并导入歌曲数据**：如果 Songs 表为空，导入 songs.json

## 错误处理

- SQL 执行错误（如对象已存在）使用 try-catch 忽略
- songs.json 不存在或解析失败时忽略，不阻塞启动