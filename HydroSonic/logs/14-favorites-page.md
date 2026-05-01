# 我的收藏页面开发日志 - 14-favorites-page.md

## 任务描述

完成"声域友"点歌系统的第14步：我的收藏页面。具体包括：
1. 创建收藏 API 封装
2. 重写我的收藏页面
3. 同步 ExploreView 的收藏函数导入
4. 生成日志

## 执行操作

### 1. 创建收藏 API 封装
```
新建文件: src/api/favorite.ts
```

**API 函数**：
- `getFavorites()` - GET `/favorites`
- `addFavorite(songId)` - POST `/favorites/{songId}`
- `removeFavorite(songId)` - DELETE `/favorites/{songId}`

### 2. 重写 FavoritesView.vue
```
重写文件: src/views/FavoritesView.vue
```

**页面结构**：
- 顶部标题"我的收藏" + 收藏数量
- 歌曲列表（封面、歌名、歌手、流派、时长、点歌按钮、取消收藏按钮）
- 空状态提示 + 跳转按钮到 /explore

**数据逻辑**：
- 页面加载时调用 getFavorites()
- 取消收藏成功后从列表移除并更新计数
- 点歌调用 addToQueue(roomId=1)

### 3. 同步 ExploreView
```
修改文件: src/views/ExploreView.vue
```

**修改导入**：
```typescript
// 修改前
import { getSongs, addToQueue, addFavorite, removeFavorite, type Song } from '../api/song'

// 修改后
import { getSongs, addToQueue, type Song } from '../api/song'
import { addFavorite, removeFavorite } from '../api/favorite'
```

### 4. 修改 song.ts
```
修改文件: src/api/song.ts
```

**删除函数**：
- addFavorite
- removeFavorite

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/favorite.ts` | 新建 | 收藏 API 封装 |
| `src/views/FavoritesView.vue` | 重写 | 我的收藏页面 |
| `src/views/ExploreView.vue` | 修改 | 收藏函数导入来源 |
| `src/api/song.ts` | 修改 | 删除收藏函数 |

## 完成状态

所有任务已完成，我的收藏页面已开发完成。

### 功能清单

| 功能 | 状态 |
|-----|------|
| 收藏列表展示 | ✅ |
| 收藏数量显示 | ✅ |
| 取消收藏 | ✅ |
| 点歌功能 | ✅ |
| 空状态提示 | ✅ |
| 跳转探索页面 | ✅ |