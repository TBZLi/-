# 后端房间管理与播放队列模块开发日志 - 05-room-queue-api.md

## 任务描述

完成"声域友"点歌系统的第5步：后端房间管理与播放队列模块。具体包括：
1. 创建 RoomsController.cs - 房间查询API
2. 创建 QueueController.cs - 播放队列管理API（点歌、置顶、删除）
3. 记录操作日志

## 执行操作

### 1. 创建 RoomsController.cs
```
创建文件: backend/HydroSonic.Api/Controllers/RoomsController.cs
```

**功能实现：**
- GET `/api/rooms` - 查询所有房间，按Id升序排列

### 2. 创建 QueueController.cs
```
创建文件: backend/HydroSonic.Api/Controllers/QueueController.cs
```

**功能实现：**

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/queue/room/{roomId}` | 登录 | 查询房间播放队列 |
| POST | `/api/queue` | 登录 | 点歌 |
| PUT | `/api/queue/{id}/priority` | Admin | 置顶队列项 |
| DELETE | `/api/queue/{id}` | Admin | 删除队列项 |

### 3. 测试编译
```
cd backend/HydroSonic.Api
dotnet build
```

## 遇到的问题及解决方案

### 问题1：获取当前登录用户ID
- **说明**：需要从JWT Token中获取用户ID
- **解决方案**：先尝试从 `ClaimTypes.NameIdentifier` 获取，若不存在则用 `ClaimTypes.Name` 查询Users表

### 问题2：点歌前验证
- **说明**：需要验证房间和歌曲是否存在
- **解决方案**：插入前分别查询Rooms和Songs表验证存在性

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/Controllers/RoomsController.cs` | 新建 | 房间管理API控制器 |
| `backend/HydroSonic.Api/Controllers/QueueController.cs` | 新建 | 播放队列API控制器 |

## 完成状态

所有任务已完成，房间管理与播放队列模块已开发完毕。

### API 端点

**RoomsController**

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/rooms` | 公开 | 查询所有房间 |

**QueueController**

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/queue/room/{roomId}` | 登录 | 查询房间播放队列 |
| POST | `/api/queue` | 登录 | 点歌，请求体：{ roomId, songId } |
| PUT | `/api/queue/{id}/priority` | Admin | 置顶队列项 |
| DELETE | `/api/queue/{id}` | Admin | 删除队列项 |