# 管理后台系统设置页面执行计划

## 一、项目研究结论

1. **项目技术栈**：Vue 3 + TypeScript + Vite + Element Plus + Axios
2. **后端 API**：AdminController.cs 已实现 `GET /admin/settings` 和 `PUT /admin/settings`
3. **现有文件状态**：
   - `src/api/admin.ts`：已有基础 API 结构，需要扩展设置相关 API
   - `src/views/admin/SettingsView.vue`：目前是占位内容
4. **后端已支持的设置接口**：
   - `GetSettings()` 返回 `{ success, data: { key: value }, message }`
   - `UpdateSettings(settings: Dictionary<string, string>)` 返回 `{ success, data, message }`

## 二、文件和模块修改

### 1. 扩展管理后台 API（src/api/admin.ts）
- **修改类型**：编辑现有文件
- **新增类型**：
  - `SystemSettings` 接口：表示系统设置的键值对
  - `GetSettingsResponse` 接口：复用 ApiResponse，返回 `{ [key: string]: string }`
- **新增 API 函数**：
  - `getSettings()` - GET `/admin/settings`
  - `updateSettings(settings: Record<string, string>)` - PUT `/admin/settings`

### 2. 重写系统设置页面（src/views/admin/SettingsView.vue）
- **修改类型**：完全重写
- **页面结构**：
  - 顶部标题"系统设置"
  - 一个大的 el-card 卡片，包含三个设置区域：

    **平台信息区域**（小标题"平台信息"）：
    - 平台名称（el-input）
    - 平台简介（el-input type="textarea"）
    - 客服电话（el-input）
    - 客服邮箱（el-input）

    **点歌设置区域**（小标题"点歌设置"）：
    - 每人最大点歌数（el-input-number，默认 10）
    - 是否允许重复点歌（el-switch）
    - 队列最大长度（el-input-number）
    - 默认房间 ID（el-input-number）

    **安全设置区域**（小标题"安全设置"）：
    - 操作日志保留期限（el-select：30天/90天/180天/永久）
    - 敏感操作二次验证（el-switch）

  - 卡片底部"保存设置"按钮（el-button primary）

- **表单字段与键名映射**：
  ```
  platformName     → "平台名称"
  platformDesc     → "平台简介"
  servicePhone     → "客服电话"
  serviceEmail     → "客服邮箱"
  maxOrderPerUser  → "每人最大点歌数"
  allowRepeatOrder → "是否允许重复点歌"
  maxQueueLength   → "队列最大长度"
  defaultRoomId    → "默认房间ID"
  logRetention     → "操作日志保留期限"
  secondaryAuth    → "敏感操作二次验证"
  ```

- **数据逻辑**：
  - 页面加载时调用 getSettings() 获取所有设置
  - 设置值需要转换为前端表单字段格式
  - 点击"保存设置"时调用 updateSettings()，传入键值对对象
  - 成功/失败用 ElMessage 提示

### 3. 生成日志文件
- 创建 `HydroSonic/logs/22-admin-settings.md`

## 三、执行步骤

1. **修改 src/api/admin.ts**
   - 添加 SystemSettings 类型
   - 添加 GetSettingsResponse 类型
   - 添加 getSettings() 和 updateSettings() 函数

2. **重写 src/views/admin/SettingsView.vue**
   - 实现完整的页面结构
   - 实现三个设置区域的表单
   - 实现加载和保存逻辑
   - 应用与其他管理后台页面一致的样式

3. **生成日志文件**
   - 创建 HydroSonic/logs/22-admin-settings.md

## 四、依赖和考虑事项

- ✅ Element Plus 已安装（el-card, el-input, el-input-number, el-switch, el-select, el-button）
- ✅ 后端 API 已实现
- ✅ 与其他管理后台页面保持风格一致
- ✅ 禁止修改后端、AdminLayout、router 等文件

## 五、风险处理

- 严格按照用户要求执行，不做额外修改
- 保持代码风格与现有文件一致
- 确保 TypeScript 类型安全
- 实现必要的错误处理
