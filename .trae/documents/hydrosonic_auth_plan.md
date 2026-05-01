# HydroSonic 后端认证模块 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的后端认证模块开发，具体包括：

1. 创建 AuthService.cs - 包含登录验证和JWT Token生成逻辑
2. 创建 AuthController.cs - 提供登录API端点
3. 生成操作日志

## 执行步骤

### 步骤 1：创建 AuthService.cs
- 在 `Services/` 目录下创建 `AuthService.cs`
- 依赖注入 `IDbConnection`
- 实现 `Login(string username, string password)` 方法
- 使用 Dapper 查询用户
- SHA256 密码验证
- JWT Token 生成

### 步骤 2：创建 AuthController.cs
- 在 `Controllers/` 目录下创建 `AuthController.cs`
- 配置路由 `[Route("api/[controller]")]`
- 创建 POST `/api/auth/login` 端点
- 调用 AuthService.Login()
- 返回统一格式响应

### 步骤 3：创建日志文件
- 在 `logs/` 目录创建 `03-auth-api.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Services/AuthService.cs` | 服务 | 认证服务类 |
| `backend/HydroSonic.Api/Controllers/AuthController.cs` | 控制器 | 认证API控制器 |
| `logs/03-auth-api.md` | 文档 | 操作日志 |

## 注意事项

- 禁止修改 Program.cs、appsettings.json、csproj、init.sql 或 Models 文件
- 禁止创建 AuthController 以外的任何其他 Controller
- 禁止修改前端任何文件