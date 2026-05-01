# 管理后台账户管理页面开发日志 - 19-admin-accounts.md

## 任务描述

完成"声域友"点歌系统的第19步：管理后台账户管理页面。

## 执行操作

### 1. 扩展管理后台 API
```
修改文件: src/api/admin.ts
```

**新增类型定义**：
- `Account`：账户信息类型（id, username, role, balance, createdAt）
- `GetAccountsParams`：查询参数（search, page, pageSize）
- `GetAccountsResponse`：查询响应（total, list）

**新增 API 函数**：
- `getAccounts(params)` - GET `/admin/accounts`
- `updateAccountStatus(id, status)` - PUT `/admin/accounts/{id}/status`
- `updateAccountBalance(id, balance)` - PUT `/admin/accounts/{id}/balance`

### 2. 重写账户管理页面
```
重写文件: src/views/admin/AccountManageView.vue
```

**页面结构**：
- 顶部标题"账户管理" + 用户总数
- el-table 表格：
  - 用户名（加粗）
  - 角色（el-tag，Admin 红色、User 蓝色）
  - 余额（¥xx.00 格式）
  - 状态（el-switch，Active 为开、Disabled 为关）
  - 创建时间（yyyy-MM-dd HH:mm 格式）
  - 操作列：编辑按钮
- 分页组件
- 编辑余额对话框

**数据逻辑**：
- 页面加载调用 getAccounts() 获取第 1 页
- 切换状态调用 updateAccountStatus()，成功后刷新
- 编辑余额调用 updateAccountBalance()，成功后刷新并关闭对话框

**样式要求**：
- 与 DashboardView 风格一致
- 表格白色背景，圆角 12px
- 表格 stripe 属性实现 hover 行浅色背景

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/admin.ts` | 编辑 | 扩展账户管理 API |
| `src/views/admin/AccountManageView.vue` | 重写 | 账户管理页面 |

## 完成状态

✅ 管理后台账户管理页面已开发完成

### 功能清单

| 功能 | 状态 |
|-----|------|
| 账户列表展示 | ✅ |
| 用户名显示（加粗） | ✅ |
| 角色标签（Admin/User） | ✅ |
| 余额显示（¥格式） | ✅ |
| 状态开关 | ✅ |
| 创建时间格式化 | ✅ |
| 编辑余额对话框 | ✅ |
| 分页功能 | ✅ |
| 加载状态 | ✅ |
| 错误处理 | ✅ |
