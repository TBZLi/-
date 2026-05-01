# HydroSonic 当前房间页面 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第15步：当前房间页面。具体包括：

1. 创建队列 API 封装
2. 重写当前房间页面
3. 同步其他页面的导入
4. 生成日志

## 执行步骤

### 步骤 1：创建队列 API 封装
创建 `src/api/queue.ts`：
- `getQueue(roomId)` - GET `/queue/room/{roomId}`
- `addToQueue(roomId, songId)` - POST `/queue`
- `setPriority(queueId)` - PUT `/queue/{queueId}/priority`
- `removeFromQueue(queueId)` - DELETE `/queue/{queueId}`

### 步骤 2：修改 song.ts
删除 `addToQueue` 函数（队列相关统一挪到 queue.ts）

### 步骤 3：同步其他页面导入
- ExploreView.vue - 从 queue.ts 导入 addToQueue
- ChartsView.vue - 从 queue.ts 导入 addToQueue  
- FavoritesView.vue - 从 queue.ts 导入 addToQueue

### 步骤 4：重写 RoomView.vue
- 房间信息卡片（包厢号、播放状态）
- 当前播放歌曲卡片（封面、歌曲名、进度条、控制按钮）
- 播放列表（序号、封面、歌曲名、歌手、点播者、置顶、删除）
- 每 5 秒轮询刷新队列
- 置顶和删除仅管理员可见

### 步骤 5：生成日志
创建 `logs/15-room-page.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `src/api/queue.ts` | 新建 | 队列 API 封装 |
| `src/api/song.ts` | 修改 | 删除 addToQueue |
| `src/views/ExploreView.vue` | 修改 | 导入来源变更 |
| `src/views/ChartsView.vue` | 修改 | 导入来源变更 |
| `src/views/FavoritesView.vue` | 修改 | 导入来源变更 |
| `src/views/RoomView.vue` | 重写 | 当前房间页面 |
| `logs/15-room-page.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改后端文件
- 禁止修改布局组件
- 队列每 5 秒轮询刷新
- 置顶和删除按钮仅管理员可见