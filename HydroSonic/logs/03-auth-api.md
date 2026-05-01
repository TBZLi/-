# 后端认证模块开发日志 - 03-auth-api.md

## 任务描述

完成"声域友"点歌系统的第3步：后端认证模块。具体包括：
1. 创建 AuthService.cs - 登录验证和JWT Token生成
2. 创建 AuthController.cs - 登录API端点
3. 记录操作日志

## 执行操作

### 1. 创建 AuthService.cs
```
创建文件: backend/HydroSonic.Api/Services/AuthService.cs
```

**功能实现：**
- 依赖注入 `IDbConnection`
- `Login(string username, string password)` 方法
- 使用 Dapper 查询 Users 表
- SHA256 密码哈希验证
- JWT Token 生成（24小时有效期）

### 2. 创建 AuthController.cs
```
创建目录: backend/HydroSonic.Api/Controllers/
创建文件: backend/HydroSonic.Api/Controllers/AuthController.cs
```

**功能实现：**
- 路由配置：`[Route("api/[controller]")]`
- POST `/api/auth/login` 端点
- 接收 JSON 请求体
- 调用 AuthService.Login()
- 返回统一格式响应

### 3. 测试编译
```
cd backend/HydroSonic.Api
dotnet build
```

## 遇到的问题及解决方案

### 问题1：JWT Token 中角色信息获取
- **说明**：AuthService 只返回 token 字符串，但控制器需要返回 role 信息
- **解决方案**：在 AuthController 中添加 `GetRoleFromToken()` 方法，从生成的 token 中解析角色信息

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `backend/HydroSonic.Api/Services/AuthService.cs` | 新建 | 认证服务类 |
| `backend/HydroSonic.Api/Controllers/AuthController.cs` | 新建 | 认证API控制器 |

## 完成状态

所有任务已完成，认证模块已开发完毕。

### API 端点
| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/auth/login` | 用户登录 |

### 请求格式
```json
{
    "username": "string",
    "password": "string"
}
```

### 成功响应 (200)
```json
{
    "success": true,
    "data": {
        "token": "xxx",
        "username": "xxx",
        "role": "xxx"
    },
    "message": "登录成功"
}
```

### 失败响应 (401)
```json
{
    "success": false,
    "data": null,
    "message": "用户名或密码错误"
}
```