# 探索歌曲页面开发日志 - 12-explore-page.md

## 任务描述

完成"声域友"点歌系统的第12步：探索歌曲页面。具体包括：
1. 创建歌曲 API 封装
2. 重写探索歌曲页面
3. 修改 TopNav 动态标题
4. 修改路由添加 meta 信息
5. 生成日志

## 执行操作

### 1. 创建歌曲 API 封装
```
新建文件: src/api/song.ts
```

**API 函数**：
- `getSongs(params)` - GET `/songs`，分页查询歌曲
- `getSong(id)` - GET `/songs/{id}`
- `addToQueue(roomId, songId)` - POST `/queue`
- `addFavorite(songId)` - POST `/favorites/{songId}`
- `removeFavorite(songId)` - DELETE `/favorites/{songId}`

### 2. 重写 ExploreView.vue
```
重写文件: src/views/ExploreView.vue
```

**页面结构**：
- 搜索框 + 流派下拉筛选
- 歌曲列表（封面、歌名、歌手、流派、时长、播放次数、操作按钮）
- 分页组件

**数据逻辑**：
- 页面加载时调用 getSongs()
- 搜索框 500ms 防抖
- 流派切换、翻页时重新查询
- 点歌按钮调用 addToQueue(roomId=1)
- 收藏状态用 Set<number> 管理

### 3. 修改 TopNav.vue
```
修改文件: src/views/layout/TopNav.vue
```

**修改内容**：
- 添加 useRoute() 获取当前路由
- 使用 computed 属性动态显示 route.meta.title

### 4. 修改 router/index.ts
```
修改文件: src/router/index.ts
```

**添加 meta 信息**：
- /explore → meta: { title: '探索歌曲' }
- /charts → meta: { title: '热门榜单' }
- /favorites → meta: { title: '我的收藏' }
- /room/:id → meta: { title: '当前房间' }

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/song.ts` | 新建 | 歌曲 API 封装 |
| `src/views/ExploreView.vue` | 重写 | 探索歌曲页面 |
| `src/views/layout/TopNav.vue` | 修改 | 动态标题 |
| `src/router/index.ts` | 修改 | 添加 meta |

## 完成状态

所有任务已完成，探索歌曲页面已开发完成。

### 功能清单

| 功能 | 状态 |
|-----|------|
| 歌曲搜索（防抖 500ms） | ✅ |
| 流派筛选 | ✅ |
| 歌曲列表展示 | ✅ |
| 点歌功能 | ✅ |
| 收藏/取消收藏 | ✅ |
| 分页功能 | ✅ |
| 动态页面标题 | ✅ |