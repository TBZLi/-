# HydroSonic 用户收藏与管理后台 API - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第6步：用户收藏与管理后台API开发，具体包括：

1. 创建 FavoritesController.cs - 用户收藏功能（查询、添加、取消收藏）
2. 创建 AdminController.cs - 管理后台API（仪表盘、系统设置）
3. 生成操作日志

## 执行步骤

### 步骤 1：创建 FavoritesController.cs
- 在 `Controllers/` 目录下创建 `FavoritesController.cs`
- 类级 `[Authorize]` 特性
- 依赖注入 `IDbConnection`
- 实现以下端点：
  - GET `/api/favorites` - 查询当前用户收藏
  - POST `/api/favorites/{songId}` - 添加收藏
  - DELETE `/api/favorites/{songId}` - 取消收藏

### 步骤 2：创建 AdminController.cs
- 在 `Controllers/` 目录下创建 `AdminController.cs`
- 类级 `[Authorize(Roles = "Admin")]` 特性
- 依赖注入 `IDbConnection`
- 实现以下端点：
  - GET `/api/admin/dashboard` - 仪表盘统计
  - GET `/api/admin/settings` - 查询系统设置
  - PUT `/api/admin/settings` - 更新系统设置（动态创建 SystemSettings 表）

### 步骤 3：创建日志文件
- 在 `logs/` 目录创建 `06-favorites-admin-api.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Controllers/FavoritesController.cs` | 控制器 | 用户收藏API控制器 |
| `backend/HydroSonic.Api/Controllers/AdminController.cs` | 控制器 | 管理后台API控制器 |
| `logs/06-favorites-admin-api.md` | 文档 | 操作日志 |

## 注意事项

- 禁止修改任何已有文件
- 获取当前用户ID参考 QueueController 的 GetCurrentUserId 方法
- SystemSettings 表在 Controller 中动态创建，不修改 init.sql
- 所有查询使用 Dapper 参数化查询

## API 端点清单

### FavoritesController

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/favorites` | 登录 | 查询当前用户收藏 |
| POST | `/api/favorites/{songId}` | 登录 | 添加收藏 |
| DELETE | `/api/favorites/{songId}` | 登录 | 取消收藏 |

### AdminController

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/admin/dashboard` | Admin | 仪表盘统计 |
| GET | `/api/admin/settings` | Admin | 查询系统设置 |
| PUT | `/api/admin/settings` | Admin | 更新系统设置 |