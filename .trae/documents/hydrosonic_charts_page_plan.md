# HydroSonic 热门榜单页面 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第13步：热门榜单页面。具体包括：

1. 修改后端 SongsController 的 GetSongs 方法
2. 修改前端 API 封装
3. 重写热门榜单页面
4. 生成日志

## 执行步骤

### 步骤 1：修改后端 SongsController.cs
修改 `backend/HydroSonic.Api/Controllers/SongsController.cs`：
- GetSongs 方法增加 sortBy 和 sortOrder 参数
- SQL 查询增加 ORDER BY 逻辑
- 使用白名单校验

### 步骤 2：修改前端 API 封装
修改 `src/api/song.ts`：
- GetSongsParams 接口增加 sortBy 和 sortOrder 字段

### 步骤 3：重写 ChartsView.vue
重写 `src/views/ChartsView.vue`：
- 顶部标题 + 日榜/周榜切换按钮
- 排行榜列表（排名、封面、歌曲名、歌手、播放次数、点歌按钮）
- 分页组件
- 调用 getSongs 时传入排序参数

### 步骤 4：生成日志
创建 `logs/13-charts-page.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `backend/HydroSonic.Api/Controllers/SongsController.cs` | 修改 | GetSongs 方法增加排序参数 |
| `src/api/song.ts` | 修改 | GetSongsParams 增加字段 |
| `src/views/ChartsView.vue` | 重写 | 热门榜单页面 |
| `logs/13-charts-page.md` | 新建 | 操作日志 |

## 后端修改详情

```csharp
// GetSongs 方法签名增加：
public IActionResult GetSongs(..., string? sortBy = null, string? sortOrder = "desc")

// SQL ORDER BY 逻辑：
// 白名单校验：sortBy 只允许 "PlayCount" 或空值
// 白名单校验：sortOrder 只允许 "asc" 或 "desc"
// 默认按 CreatedAt DESC
```

## 前端修改详情

```typescript
interface GetSongsParams {
  // ... 现有字段
  sortBy?: string
  sortOrder?: string
}
```

## 排行榜样式

| 排名 | 颜色 |
|-----|------|
| 1 | #FFD700 (金色) |
| 2 | #C0C0C0 (银色) |
| 3 | #CD7F32 (铜色) |
| 4+ | #6f7882 (灰色) |

## 注意事项

- 禁止修改 SongsController 其他方法
- 禁止修改 Song.cs Model
- 禁止修改 ExploreView.vue 等其他页面
- 禁止创建新的 API 文件