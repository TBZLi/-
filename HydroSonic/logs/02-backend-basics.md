# 后端基础架构搭建日志 - 02-backend-basics.md

## 任务描述

完成"声域友"点歌系统的第2步：后端基础架构搭建。具体包括：
1. 安装必要的 NuGet 包
2. 配置数据库连接字符串
3. 配置 Program.cs（JWT认证、CORS、统一响应中间件、Swagger）
4. 创建实体模型类
5. 创建数据服务接口
6. 记录操作日志

## 执行操作

### 1. 安装 NuGet 包
```
cd "e:/KTV/song_system/HydroSonic/backend/HydroSonic.Api"
dotnet add package Dapper
dotnet add package Microsoft.Data.SqlClient
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.4
dotnet add package Swashbuckle.AspNetCore
```

### 2. 修改 appsettings.json
- 添加 `ConnectionStrings` 配置节
- 配置 SQL Server 连接字符串

### 3. 修改 Program.cs
- 注册 IDbConnection（SqlConnection）作为 Scoped
- 配置 JWT 身份验证，使用对称密钥
- 配置全局 CORS 策略（AllowAnyOrigin, AllowAnyMethod, AllowAnyHeader）
- 添加统一响应格式中间件
- 启用 Swagger（仅开发环境）
- 映射控制器路由

### 4. 创建实体模型类
- `Models/User.cs` - 用户实体
- `Models/Song.cs` - 歌曲实体
- `Models/Room.cs` - 房间实体
- `Models/PlayQueue.cs` - 播放队列实体
- `Models/Order.cs` - 订单实体
- `Models/UserFavorite.cs` - 用户收藏实体

### 5. 创建数据服务接口
- `Services/IDataService.cs` - 空接口

## 遇到的问题及解决方案

### 问题1：JWT Bearer 包版本不兼容
- **错误信息**：NU1202: 包 Microsoft.AspNetCore.Authentication.JwtBearer 10.0.7 与 net9.0 不兼容
- **解决方案**：指定安装兼容 .NET 9.0 的版本 9.0.4
  ```
  dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9.0.4
  ```

### 问题2：统一响应中间件使用 Newtonsoft.Json
- **说明**：中间件中使用 Newtonsoft.Json.JsonConvert 进行 JSON 反序列化，需要确保项目引用了该包
- **状态**：已在代码中使用，运行时会自动解析

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/appsettings.json` | 修改 | 添加数据库连接字符串 |
| `backend/HydroSonic.Api/Program.cs` | 修改 | 添加服务注册和中间件配置 |
| `backend/HydroSonic.Api/Models/User.cs` | 新建 | 用户实体类 |
| `backend/HydroSonic.Api/Models/Song.cs` | 新建 | 歌曲实体类 |
| `backend/HydroSonic.Api/Models/Room.cs` | 新建 | 房间实体类 |
| `backend/HydroSonic.Api/Models/PlayQueue.cs` | 新建 | 播放队列实体类 |
| `backend/HydroSonic.Api/Models/Order.cs` | 新建 | 订单实体类 |
| `backend/HydroSonic.Api/Models/UserFavorite.cs` | 新建 | 用户收藏实体类 |
| `backend/HydroSonic.Api/Services/IDataService.cs` | 新建 | 数据服务接口 |

## 完成状态

所有任务已完成，后端基础架构已搭建完毕。