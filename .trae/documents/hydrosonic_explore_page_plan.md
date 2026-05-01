# HydroSonic 探索歌曲页面 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第12步：探索歌曲页面。具体包括：

1. 创建歌曲 API 封装
2. 重写探索歌曲页面
3. 修改 TopNav 动态标题
4. 修改路由添加 meta 信息
5. 生成日志

## 执行步骤

### 步骤 1：创建歌曲 API 封装
创建 `src/api/song.ts`：
- `getSongs(params)` - GET `/songs`，分页查询
- `getSong(id)` - GET `/songs/{id}`
- `addToQueue(roomId, songId)` - POST `/queue`
- `addFavorite(songId)` - POST `/favorites/{songId}`
- `removeFavorite(songId)` - DELETE `/favorites/{songId}`
- 所有函数用 TypeScript 类型标注

### 步骤 2：重写 ExploreView.vue
页面结构：
- 搜索框 + 流派下拉筛选
- 歌曲列表（el-table 或自定义卡片）
- 底部分页

数据逻辑：
- 页面加载调用 getSongs()
- 搜索框 500ms 防抖
- 点歌调用 addToQueue(roomId=1)
- 收藏状态用 Set<number> 管理

### 步骤 3：修改 TopNav.vue
- 动态显示 route.meta.title
- 使用 useRoute() 获取当前路由信息

### 步骤 4：修改 router/index.ts
添加 meta 信息：
- /explore → meta: { title: '探索歌曲' }
- /charts → meta: { title: '热门榜单' }
- /favorites → meta: { title: '我的收藏' }
- /room/:id → meta: { title: '当前房间' }

### 步骤 5：生成日志
创建 `logs/12-explore-page.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `src/api/song.ts` | 新建 | 歌曲 API 封装 |
| `src/views/ExploreView.vue` | 重写 | 探索歌曲页面 |
| `src/views/layout/TopNav.vue` | 修改 | 动态标题 |
| `src/router/index.ts` | 修改 | 添加 meta |
| `logs/12-explore-page.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改后端文件
- 禁止修改布局组件
- 禁止创建额外的 API 文件
- 禁止修改 router 配置（除 meta 外）