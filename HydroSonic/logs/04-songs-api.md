# 后端歌曲管理模块开发日志 - 04-songs-api.md

## 任务描述

完成"声域友"点歌系统的第4步：后端歌曲管理模块。具体包括：
1. 创建 Data/songs.json - 10首虚造中文歌曲数据
2. 创建 SongsController.cs - 歌曲CRUD API
3. 记录操作日志

## 执行操作

### 1. 创建 Data 目录和 songs.json
```
创建目录: HydroSonic/Data/
创建文件: HydroSonic/Data/songs.json
```

**数据内容：** 包含10首中文歌曲，每首包含 Title、Artist、Genre、Duration 字段

### 2. 创建 SongsController.cs
```
创建文件: backend/HydroSonic.Api/Controllers/SongsController.cs
```

**功能实现：**

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | `/api/songs` | 公开 | 分页查询歌曲 |
| GET | `/api/songs/{id}` | 公开 | 查询单首歌曲 |
| POST | `/api/songs` | Admin | 新增歌曲 |
| PUT | `/api/songs/{id}` | Admin | 修改歌曲 |
| DELETE | `/api/songs/{id}` | Admin | 删除歌曲 |
| GET | `/api/songs/import` | Admin | 批量导入歌曲 |

### 3. 测试编译
```
cd backend/HydroSonic.Api
dotnet build
```

## 遇到的问题及解决方案

### 问题1：songs.json 文件路径
- **说明**：ImportSongs 方法需要读取项目根目录的 Data/songs.json
- **解决方案**：使用相对路径 `Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "songs.json")` 定位文件

### 问题2：分页查询实现
- **说明**：需要同时返回总数和分页数据
- **解决方案**：执行两次查询，一次查询总数，一次查询分页数据

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `HydroSonic/Data/songs.json` | 新建 | 示例歌曲数据 |
| `backend/HydroSonic.Api/Controllers/SongsController.cs` | 新建 | 歌曲管理API控制器 |

## 完成状态

所有任务已完成，歌曲管理模块已开发完毕。

### API 端点

**GET /api/songs**
- 参数：search（模糊匹配）、genre（精确匹配）、page（默认1）、pageSize（默认10）
- 返回：{ total, list }

**GET /api/songs/{id}**
- 返回单首歌曲，不存在返回404

**POST /api/songs**
- 需要 Admin 权限
- 请求体：{ Title, Artist, Genre, Duration }

**PUT /api/songs/{id}**
- 需要 Admin 权限
- 请求体：{ Title, Artist, Genre, Duration }

**DELETE /api/songs/{id}**
- 需要 Admin 权限

**GET /api/songs/import**
- 需要 Admin 权限
- 从 Data/songs.json 批量导入歌曲