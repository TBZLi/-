# 当前房间页面开发日志 - 15-room-page.md

## 任务描述

完成"声域友"点歌系统的第15步：当前房间页面。具体包括：
1. 创建队列 API 封装
2. 重写当前房间页面
3. 同步其他页面的导入
4. 生成日志

## 执行操作

### 1. 创建队列 API 封装
```
新建文件: src/api/queue.ts
```

**API 函数**：
- `getQueue(roomId)` - GET `/queue/room/{roomId}`
- `addToQueue(roomId, songId)` - POST `/queue`
- `setPriority(queueId)` - PUT `/queue/{queueId}/priority`
- `removeFromQueue(queueId)` - DELETE `/queue/{queueId}`

### 2. 修改 song.ts
```
修改文件: src/api/song.ts
```

删除了 `addToQueue` 函数，队列相关统一挪到 queue.ts

### 3. 同步其他页面导入
```
修改文件: src/views/ExploreView.vue
修改文件: src/views/ChartsView.vue
修改文件: src/views/FavoritesView.vue
```

将 `addToQueue` 的导入从 `../api/song` 改为 `../api/queue`

### 4. 重写 RoomView.vue
```
重写文件: src/views/RoomView.vue
```

**页面结构**：
- 房间信息卡片（包厢号、播放状态）
- 当前播放歌曲卡片（封面、歌曲名、进度条、控制按钮）
- 播放列表（序号、封面、歌曲名、歌手、点播者、置顶、删除）

**数据逻辑**：
- 从路由参数获取 roomId
- 每 5 秒轮询刷新队列
- 当前播放歌曲取 Status === 'Playing' 的数据
- 播放列表显示除 Playing 以外的队列项
- 置顶和删除仅管理员可见

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/queue.ts` | 新建 | 队列 API 封装 |
| `src/api/song.ts` | 修改 | 删除 addToQueue 函数 |
| `src/views/ExploreView.vue` | 修改 | 导入来源变更 |
| `src/views/ChartsView.vue` | 修改 | 导入来源变更 |
| `src/views/FavoritesView.vue` | 修改 | 导入来源变更 |
| `src/views/RoomView.vue` | 重写 | 当前房间页面 |

## 完成状态

所有任务已完成，当前房间页面已开发完成。

### 功能清单

| 功能 | 状态 |
|-----|------|
| 房间信息卡片 | ✅ |
| 当前播放歌曲卡片 | ✅ |
| 播放进度条（装饰） | ✅ |
| 播放控制按钮（装饰） | ✅ |
| 播放列表展示 | ✅ |
| 5秒轮询刷新 | ✅ |
| 置顶功能（仅管理员） | ✅ |
| 删除功能（仅管理员） | ✅ |
| 空状态提示 | ✅ |