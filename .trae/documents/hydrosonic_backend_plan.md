# HydroSonic 后端基础架构搭建 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的后端基础架构搭建，具体包括：

1. 安装必要的 NuGet 包
2. 配置数据库连接字符串
3. 配置 Program.cs（JWT认证、CORS、统一响应中间件、Swagger）
4. 创建实体模型类
5. 创建数据服务接口
6. 记录操作日志

## 执行步骤

### 步骤 1：安装 NuGet 包
- 在 `backend/HydroSonic.Api/` 目录下安装：
  - Dapper
  - Microsoft.Data.SqlClient
  - Microsoft.AspNetCore.Authentication.JwtBearer
  - Swashbuckle.AspNetCore

### 步骤 2：修改 appsettings.json
- 添加 `ConnectionStrings` 配置节
- 配置 SQL Server 连接字符串

### 步骤 3：修改 Program.cs
- 注册 IDbConnection（SqlConnection）
- 配置 JWT 身份验证
- 配置全局 CORS 策略
- 添加统一响应格式中间件
- 启用 Swagger（仅开发环境）
- 映射控制器路由

### 步骤 4：创建实体模型类
- 在 `Models/` 目录下创建：
  - User.cs
  - Song.cs
  - Room.cs
  - PlayQueue.cs
  - Order.cs
  - UserFavorite.cs

### 步骤 5：创建数据服务接口
- 在 `Services/` 目录下创建 `IDataService.cs`

### 步骤 6：创建日志文件
- 在 `logs/` 目录创建 `02-backend-basics.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/appsettings.json` | 配置 | 添加数据库连接字符串 |
| `backend/HydroSonic.Api/Program.cs` | 代码 | 添加服务注册和中间件配置 |
| `backend/HydroSonic.Api/Models/User.cs` | 模型 | 用户实体 |
| `backend/HydroSonic.Api/Models/Song.cs` | 模型 | 歌曲实体 |
| `backend/HydroSonic.Api/Models/Room.cs` | 模型 | 房间实体 |
| `backend/HydroSonic.Api/Models/PlayQueue.cs` | 模型 | 播放队列实体 |
| `backend/HydroSonic.Api/Models/Order.cs` | 模型 | 订单实体 |
| `backend/HydroSonic.Api/Models/UserFavorite.cs` | 模型 | 用户收藏实体 |
| `backend/HydroSonic.Api/Services/IDataService.cs` | 接口 | 数据服务接口 |
| `logs/02-backend-basics.md` | 文档 | 操作日志 |

## 注意事项

- 禁止创建任何 Controller 文件或 API 端点
- 禁止添加任何业务逻辑代码
- 禁止修改 init.sql 或前端任何文件
- 禁止安装任何未列出的依赖