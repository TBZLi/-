# 管理后台账户管理页面执行计划

## 一、项目研究结论

1. **项目技术栈**：Vue 3 + TypeScript + Vite + Element Plus + Axios
2. **前端位置**：`HydroSonic/frontend/hydrosonic-web/`
3. **后端位置**：`HydroSonic/backend/HydroSonic.Api/`
4. **日志目录**：`HydroSonic/logs/`
5. **现有代码结构**：
   - `src/api/admin.ts`：已包含仪表盘 API
   - `src/views/admin/AccountManageView.vue`：目前是占位内容
   - `src/views/admin/DashboardView.vue`：已实现完整的仪表盘页面，风格参考价值高

## 二、文件和模块修改

### 1. 扩展管理后台 API（src/api/admin.ts）
- **修改类型**：编辑现有文件
- **新增类型定义**：
  - `Account`：账户信息类型（id, username, role, balance, createdAt）
  - `GetAccountsParams`：查询参数（search, page, pageSize）
  - `GetAccountsResponse`：查询响应（total, list）
- **新增 API 函数**：
  - `getAccounts(params)`：获取账户列表
  - `updateAccountStatus(id, status)`：更新账户状态
  - `updateAccountBalance(id, balance)`：更新账户余额

### 2. 重写账户管理页面（src/views/admin/AccountManageView.vue）
- **修改类型**：完全重写
- **页面功能**：
  - 顶部标题"账户管理" + 用户总数展示
  - el-table 表格展示账户列表
  - 分页组件
  - 编辑余额对话框

## 三、执行步骤

1. **修改 src/api/admin.ts**
   - 添加账户相关的类型定义
   - 实现三个新的 API 函数
   - 保持与现有代码风格一致

2. **重写 src/views/admin/AccountManageView.vue**
   - 实现完整的页面结构
   - 添加数据逻辑（获取、更新状态、更新余额）
   - 应用与 DashboardView 一致的样式
   - 实现表格 hover 效果
   - 实现简洁的编辑对话框

3. **生成日志文件**
   - 创建 HydroSonic/logs/19-admin-accounts.md
   - 记录执行的操作和修改的文件

## 四、依赖和考虑事项

- ✅ Element Plus 已安装（el-table, el-pagination, el-switch, el-tag, el-dialog, el-button, el-input）
- ✅ Axios 已配置
- ✅ request.ts 已包含认证拦截器
- ✅ 禁止修改后端、AdminLayout、router、DashboardView 等文件

## 五、风险处理

- 严格按照用户要求执行，不做额外修改
- 保持代码风格与现有文件一致
- 确保 TypeScript 类型安全
- 实现必要的错误处理
