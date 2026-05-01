# HydroSonic 后端歌曲管理模块 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的后端歌曲管理模块开发，具体包括：

1. 创建 SongsController.cs - 提供歌曲的 CRUD 操作和数据导入功能
2. 创建 Data/songs.json - 包含10首虚造中文歌曲数据
3. 生成操作日志

## 执行步骤

### 步骤 1：创建 Data 目录和 songs.json

* 在项目根目录创建 `Data/` 目录

* 创建 `songs.json` 文件，包含10首虚造中文歌曲数据

### 步骤 2：创建 SongsController.cs

* 在 `Controllers/` 目录下创建 `SongsController.cs`

* 依赖注入 `IDbConnection`

* 实现以下端点：

  * GET `/api/songs` - 分页查询歌曲

  * GET `/api/songs/{id}` - 查询单首歌曲

  * POST `/api/songs` - 新增歌曲（Admin权限）

  * PUT `/api/songs/{id}` - 修改歌曲（Admin权限）

  * DELETE `/api/songs/{id}` - 删除歌曲（Admin权限）

  * GET `/api/songs/import` - 批量导入歌曲（Admin权限）

### 步骤 3：创建日志文件

* 在 `logs/` 目录创建 `04-songs-api.md`

## 文件清单

| 文件路径                                                    | 类型  | 说明         |
| ------------------------------------------------------- | --- | ---------- |
| `HydroSonic/Data/songs.json`                            | 数据  | 示例歌曲数据     |
| `backend/HydroSonic.Api/Controllers/SongsController.cs` | 控制器 | 歌曲管理API控制器 |
| `logs/04-songs-api.md`                                  | 文档  | 操作日志       |

## 注意事项

* 禁止修改 Program.cs、appsettings.json、csproj、init.sql 或 Models 文件

* 禁止修改 AuthController.cs 或 AuthService.cs

* 禁止创建 SongsController 以外的任何其他 Controller

* 禁止修改前端任何文件

* 所有数据库查询使用 Dapper，参数化查询

* 需要 Admin 权限的端点使用 `[Authorize(Roles = "Admin")]`

## API 端点清单

| 方法     | 路径                  | 权限    | 说明     |
| ------ | ------------------- | ----- | ------ |
| GET    | `/api/songs`        | 公开    | 分页查询歌曲 |
| GET    | `/api/songs/{id}`   | 公开    | 查询单首歌曲 |
| POST   | `/api/songs`        | Admin | 新增歌曲   |
| PUT    | `/api/songs/{id}`   | Admin | 修改歌曲   |
| DELETE | `/api/songs/{id}`   | Admin | 删除歌曲   |
| GET    | `/api/songs/import` | Admin | 批量导入歌曲 |

