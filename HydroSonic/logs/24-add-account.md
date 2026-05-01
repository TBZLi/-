# 第24步：新增用户功能 修改记录

## 日期
2026-05-01

## 修改文件

### 1. backend/HydroSonic.Api/Controllers/AdminController.cs
- 新增 using System.Security.Cryptography 和 System.Text
- 新增 [HttpPost("accounts")] 端点
  - 检查用户名是否已存在
  - 对密码进行 SHA256 哈希（与 AuthService.cs 相同的逻辑）
  - INSERT INTO Users，默认 Status='Active'，Balance=0
  - 返回新创建的用户
- 新增 ComputeSha256Hash 私有方法

### 2. frontend/hydrosonic-web/src/api/admin.ts
- 新增 CreateAccountData 接口
- 新增 createAccount 函数

### 3. frontend/hydrosonic-web/src/views/admin/AccountManageView.vue
- 页面头部添加“新增用户”按钮
- 新增创建用户对话框，包含用户名、密码、角色选择
- 新增 openCreateDialog、handleCreateAccount 函数
- 更新样式，添加 flex 布局到 header

## 功能说明
- 管理员可以新增用户
- 密码会进行 SHA256 加密存储
- 用户名重复时会返回 400 错误
- 默认状态为 Active，余额为 0
