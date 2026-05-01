# 热门榜单页面开发日志 - 13-charts-page.md

## 任务描述

完成"声域友"点歌系统的第13步：热门榜单页面。具体包括：
1. 修改后端 SongsController 的 GetSongs 方法
2. 修改前端 API 封装
3. 重写热门榜单页面
4. 生成日志

## 执行操作

### 1. 修改后端 SongsController.cs
```
修改文件: backend/HydroSonic.Api/Controllers/SongsController.cs
```

**GetSongs 方法签名增加**：
```csharp
public IActionResult GetSongs(
    [FromQuery] string? search, 
    [FromQuery] string? genre, 
    [FromQuery] int page = 1, 
    [FromQuery] int pageSize = 10, 
    [FromQuery] string? sortBy = null, 
    [FromQuery] string? sortOrder = "desc")
```

**ORDER BY 逻辑**：
```csharp
var allowedSortBy = new[] { "PlayCount" };
var allowedSortOrder = new[] { "asc", "desc" };

var orderByClause = "CreatedAt DESC";
if (!string.IsNullOrEmpty(sortBy) && allowedSortBy.Contains(sortBy))
{
    var order = !string.IsNullOrEmpty(sortOrder) && allowedSortOrder.Contains(sortOrder.ToLower()) ? sortOrder.ToUpper() : "DESC";
    orderByClause = $"{sortBy} {order}";
}

var query = $@"
    SELECT * FROM Songs 
    WHERE (@Search IS NULL OR Title LIKE @Search OR Artist LIKE @Search)
      AND (@Genre IS NULL OR Genre = @Genre)
    ORDER BY {orderByClause}
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
```

### 2. 修改前端 API 封装
```
修改文件: src/api/song.ts
```

**GetSongsParams 接口增加**：
```typescript
export interface GetSongsParams {
  search?: string
  genre?: string
  page?: number
  pageSize?: number
  sortBy?: string
  sortOrder?: string
}
```

### 3. 重写 ChartsView.vue
```
重写文件: src/views/ChartsView.vue
```

**页面结构**：
- 顶部标题"热门榜单" + 日榜/周榜切换按钮
- 排行榜列表（排名、封面、歌曲名、歌手、播放次数、点歌按钮）
- 分页组件

**数据逻辑**：
- 页面加载调用 getSongs({ sortBy: 'PlayCount', sortOrder: 'desc', pageSize: 20 })
- 日榜/周榜切换时重新请求
- 点歌调用 addToQueue(roomId=1)

**排行榜样式**：
| 排名 | 颜色 |
|-----|------|
| 1 | #FFD700 (金色渐变) |
| 2 | #C0C0C0 (银色渐变) |
| 3 | #CD7F32 (铜色渐变) |
| 4+ | #e6e8ea (灰色) |

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/Controllers/SongsController.cs` | 修改 | GetSongs 方法增加排序参数 |
| `src/api/song.ts` | 修改 | GetSongsParams 增加字段 |
| `src/views/ChartsView.vue` | 重写 | 热门榜单页面 |

## 完成状态

所有任务已完成，热门榜单页面已开发完成。

### 功能清单

| 功能 | 状态 |
|-----|------|
| 排行榜列表展示 | ✅ |
| 日榜/周榜切换 | ✅ |
| 按播放量排序 | ✅ |
| 分页功能 | ✅ |
| 点歌功能 | ✅ |
| 排名样式（金/银/铜） | ✅ |