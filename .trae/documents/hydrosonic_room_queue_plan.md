# HydroSonic 后端房间管理与播放队列模块 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第5步：后端房间管理与播放队列模块开发，具体包括：

1. 创建 RoomsController.cs - 房间查询API
2. 创建 QueueController.cs - 播放队列管理API（点歌、置顶、删除）
3. 生成操作日志

## 执行步骤

### 步骤 1：创建 RoomsController.cs
- 在 `Controllers/` 目录下创建 `RoomsController.cs`
- 依赖注入 `IDbConnection`
- 实现 GET `/api/rooms` - 查询所有房间

### 步骤 2：创建 QueueController.cs
- 在 `Controllers/` 目录下创建 `QueueController.cs`
- 依赖注入 `IDbConnection`
- 实现以下端点：
  - GET `/api/queue/room/{roomId}` - 查询房间播放队列
  - POST `/api/queue` - 点歌（需要登录）
  - PUT `/api/queue/{id}/priority` - 置顶（需要Admin权限）
  - DELETE `/api/queue/{id}` - 删除队列项（需要Admin权限）

### 步骤 3：创建日志文件
- 在 `logs/` 目录创建 `05-room-queue-api.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Controllers/RoomsController.cs` | 控制器 | 房间管理API控制器 |
| `backend/HydroSonic.Api/Controllers/QueueController.cs` | 控制器 | 播放队列API控制器 |
| `logs/05-room-queue-api.md` | 文档 | 操作日志 |

## 注意事项

- 禁止修改已有文件
- 所有查询使用 Dapper 参数化查询
- 不创建额外的 Service 类，逻辑直接写在 Controller 中
- 获取当前登录用户ID：`User.FindFirst(ClaimTypes.NameIdentifier)?.Value`，若不存在则用 Name 查询 Users 表

## API 端点清单

### RoomsController

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/rooms` | 公开 | 查询所有房间 |

### QueueController

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/queue/room/{roomId}` | 登录 | 查询房间播放队列 |
| POST | `/api/queue` | 登录 | 点歌 |
| PUT | `/api/queue/{id}/priority` | Admin | 置顶队列项 |
| DELETE | `/api/queue/{id}` | Admin | 删除队列项 |