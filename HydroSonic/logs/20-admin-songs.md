# 管理后台歌曲管理页面开发日志 - 20-admin-songs.md

## 任务描述

完成"声域友"点歌系统的第20步：管理后台歌曲管理页面。

## 执行操作

### 1. 扩展管理后台 API（src/api/admin.ts）
- 导入 Song 类型（从 './song'）
- 新增类型定义：
  - `GetSongsForAdminParams`：查询参数（search, genre, page, pageSize）
  - `GetSongsForAdminResponse`：查询响应（total, list）
  - `UpdateSongData`：更新/新增歌曲数据（title, artist, genre, duration）
- 新增 API 函数：
  - `getSongsForAdmin(params)` - GET `/admin/songs`
  - `updateSong(id, data)` - PUT `/admin/songs/{id}`
  - `deleteSong(id)` - DELETE `/admin/songs/{id}`
  - `createSong(data)` - POST `/admin/songs`

### 2. 重写歌曲管理页面（src/views/admin/SongManageView.vue）

**页面结构**：
- 顶部标题"歌曲管理" + "新增歌曲"按钮
- el-table 表格：
  - 封面（Default.png 小图）
  - 歌曲名（加粗）
  - 歌手
  - 流派（el-tag）
  - 时长（mm:ss 格式）
  - 播放次数
  - 操作列：编辑按钮、删除按钮（红色）
- 分页组件
- 新增/编辑对话框（同一个 el-dialog）：
  - 歌曲名（el-input）
  - 歌手（el-input）
  - 流派（el-select，选项：流行、摇滚、民谣、电子、嘻哈、古典）
  - 时长（el-input-number，单位秒）
  - 封面文件选择（el-upload，占位，不上传）
  - 音频文件选择（el-upload，占位，不上传）

**数据逻辑**：
- 页面加载调用 getSongsForAdmin() 获取第 1 页
- 新增：调用 createSong()，成功后刷新
- 编辑：调用 updateSong()，成功后刷新并关闭对话框
- 删除：调用 deleteSong()，带 ElMessageBox.confirm 二次确认
- 所有操作成功/失败都用 ElMessage 提示

**样式要求**：
- 与其他管理后台页面风格一致
- 表格白色背景，圆角 12px
- 使用 stripe 属性实现 hover 效果

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/admin.ts` | 编辑 | 扩展歌曲管理 API |
| `src/views/admin/SongManageView.vue` | 重写 | 歌曲管理页面 |

## 完成状态

✅ 管理后台歌曲管理页面已开发完成

### 功能清单

| 功能 | 状态 |
|-----|------|
| 歌曲列表展示 | ✅ |
| 封面显示 | ✅ |
| 歌曲名显示（加粗） | ✅ |
| 歌手显示 | ✅ |
| 流派标签显示 | ✅ |
| 时长格式化（mm:ss） | ✅ |
| 播放次数显示 | ✅ |
| 新增歌曲对话框 | ✅ |
| 编辑歌曲对话框 | ✅ |
| 流派选择（6个选项） | ✅ |
| 删除二次确认 | ✅ |
| 分页功能 | ✅ |
| 加载状态 | ✅ |
| 错误处理 | ✅ |
| 操作成功/失败提示 | ✅ |
