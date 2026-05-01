# 管理后台歌曲管理页面执行计划

## 一、项目研究结论

1. **项目技术栈**：Vue 3 + TypeScript + Vite + Element Plus + Axios
2. **现有代码**：
   - `src/api/song.ts`：已定义 Song 类型，包含完整字段
   - `src/views/admin/SongManageView.vue`：目前是占位内容
   - `src/views/ExploreView.vue`：可参考流派选项（流行、摇滚、民谣、电子、嘻哈、古典）
   - `src/api/admin.ts`：已有基础 API 结构

## 二、文件和模块修改

### 1. 扩展管理后台 API（src/api/admin.ts）
- **修改类型**：编辑现有文件
- **导入 Song 类型**：从 `../api/song` 导入
- **新增类型定义**：
  - `GetSongsForAdminParams`：查询参数（search, genre, page, pageSize）
  - `GetSongsForAdminResponse`：查询响应（total, list）
- **新增 API 函数**：
  - `getSongsForAdmin(params)` - GET `/admin/songs`
  - `updateSong(id, data)` - PUT `/admin/songs/{id}`
  - `deleteSong(id)` - DELETE `/admin/songs/{id}`
  - `createSong(data)` - POST `/admin/songs`

### 2. 重写歌曲管理页面（src/views/admin/SongManageView.vue）
- **修改类型**：完全重写
- **页面功能**：
  - 顶部标题"歌曲管理" + "新增歌曲"按钮
  - el-table 表格展示歌曲列表
  - 分页组件
  - 新增/编辑对话框

## 三、执行步骤

1. **修改 src/api/admin.ts**
   - 导入 Song 类型
   - 添加查询参数和响应类型
   - 实现四个新的 API 函数

2. **重写 src/views/admin/SongManageView.vue**
   - 实现完整的页面结构
   - 添加数据逻辑（获取、新增、编辑、删除）
   - 应用与其他管理后台页面一致的样式
   - 实现流派选择（与探索页一致）
   - 实现时长格式化
   - 实现删除二次确认

3. **生成日志文件**
   - 创建 HydroSonic/logs/20-admin-songs.md
   - 记录执行的操作和修改的文件

## 四、依赖和考虑事项

- ✅ Element Plus 已安装
- ✅ 从 song.ts 复用 Song 类型
- ✅ 流派选项：流行、摇滚、民谣、电子、嘻哈、古典
- ✅ 禁止修改后端、AdminLayout、router 等文件

## 五、风险处理

- 严格按照用户要求执行，不做额外修改
- 保持代码风格与现有文件一致
- 确保 TypeScript 类型安全
- 实现必要的错误处理
