# 声域友点歌系统 - 第24步：新增用户功能 执行计划

## 一、项目研究结论

1. **AdminController.cs 已经追加了账户管理端点，但缺少 POST /admin/accounts 端点
2. **AuthService.cs 中的 ComputeSha256Hash 方法已经可用，逻辑是：SHA256哈希 + UTF-8编码 + x2格式（小写十六进制）
3. **前端 src/api/admin.ts 缺少 createAccount 函数和相关类型
4. **AccountManageView.vue 已经有基本的用户列表展示，但缺少新增用户按钮和对话框

## 二、需要修改的文件

| 文件路径 | 修改内容 |
|---------|---------|
| backend/HydroSonic.Api/Controllers/AdminController.cs | 新增 POST /admin/accounts 端点 |
| frontend/hydrosonic-web/src/api/admin.ts | 新增 createAccount 函数和类型 |
| frontend/hydrosonic-web/src/views/admin/AccountManageView.vue | 添加新增用户按钮和对话框 |
| HydroSonic/logs/24-add-account.md | 生成日志 |

## 三、详细修改步骤

### 1. 后端：AdminController.cs
- 在 Account 管理区域新增 POST /admin/accounts 端点

### 2. 前端：admin.ts
- 新增 CreateAccountData 接口
- 新增 createAccount 函数

### 3. 前端：AccountManageView.vue
- 页面头部添加“新增用户”按钮
- 添加新增用户对话框
- 实现新增用户逻辑

### 4. 日志：24-add-account.md
- 生成修改记录

## 四、潜在问题
- 直接在 AdminController 中实现 SHA256 哈希（不能修改 AuthService.cs）
- 使用与 AuthService.cs 完全相同的逻辑

## 五、风险处理
- 严格禁止修改未要求的文件
