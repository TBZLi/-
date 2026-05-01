# 管理后台系统设置页面开发日志 - 22-admin-settings.md

## 任务描述

完成"声域友"点歌系统的第 22 步：管理后台系统设置页面。

## 执行操作

### 1. 扩展管理后台 API（src/api/admin.ts）
- 新增类型定义：
  - `SystemSettings` 接口：键值对对象 `{ [key: string]: string }`
  - `GetSettingsResponse` 接口：复用 ApiResponse，返回 SystemSettings
- 新增 API 函数：
  - `getSettings()` - GET `/admin/settings`
  - `updateSettings(settings)` - PUT `/admin/settings`

### 2. 重写系统设置页面（src/views/admin/SettingsView.vue）

**页面结构**：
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

**表单字段与键名映射**：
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

**数据逻辑**：
- 页面加载时调用 getSettings() 获取所有设置
- 设置值需要转换为前端表单字段格式（字符串到布尔/数字）
- 点击"保存设置"时调用 updateSettings()，传入键值对对象
- 成功/失败用 ElMessage 提示

**样式要求**：
- 与其他管理后台页面风格一致
- 卡片白色背景
- 表单项标签宽度 120px

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/admin.ts` | 编辑 | 扩展设置相关 API |
| `src/views/admin/SettingsView.vue` | 重写 | 系统设置页面 |

## 完成状态

✅ 管理后台系统设置页面已开发完成

### 功能清单

| 功能 | 状态 |
|-----|------|
| 平台信息表单（4个字段） | ✅ |
| 点歌设置表单（4个字段） | ✅ |
| 安全设置表单（2个字段） | ✅ |
| 设置加载逻辑 | ✅ |
| 设置保存逻辑 | ✅ |
| 键名映射转换 | ✅ |
| 类型转换（字符串→布尔/数字） | ✅ |
| 加载状态 | ✅ |
| 保存状态 | ✅ |
| 成功/失败提示 | ✅ |
