# HydroSonic 我的收藏页面 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第14步：我的收藏页面。具体包括：

1. 创建收藏 API 封装
2. 重写我的收藏页面
3. 同步 ExploreView 的收藏函数导入
4. 生成日志

## 执行步骤

### 步骤 1：创建收藏 API 封装
创建 `src/api/favorite.ts`：
- `getFavorites()` - GET `/favorites`
- `addFavorite(songId)` - POST `/favorites/{songId}`
- `removeFavorite(songId)` - DELETE `/favorites/{songId}`
- 所有函数用 TypeScript 类型标注

### 步骤 2：重写 FavoritesView.vue
重写 `src/views/FavoritesView.vue`：
- 顶部标题 + 收藏数量
- 歌曲列表（封面、歌名、歌手、流派、时长、点歌按钮、取消收藏按钮）
- 空状态提示 + 跳转按钮

### 步骤 3：同步 ExploreView
- 修改 ExploreView.vue，从 `src/api/favorite.ts` 导入收藏函数
- 删除 `src/api/song.ts` 中的 addFavorite 和 removeFavorite 函数

### 步骤 4：生成日志
创建 `logs/14-favorites-page.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `src/api/favorite.ts` | 新建 | 收藏 API 封装 |
| `src/views/FavoritesView.vue` | 重写 | 我的收藏页面 |
| `src/views/ExploreView.vue` | 修改 | 收藏函数导入来源 |
| `src/api/song.ts` | 修改 | 删除收藏函数 |
| `logs/14-favorites-page.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改后端文件
- 禁止修改布局组件
- 禁止修改 ChartsView.vue 和 LoginView.vue
- 禁止修改 router/index.ts