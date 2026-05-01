# 前端登录页开发日志 - 09-frontend-login.md

## 任务描述

完成"声域友"点歌系统的第9步：前端登录页。具体包括：
1. 配置 Vue 项目基础结构
2. 创建登录页面组件
3. 配置路由和 API
4. 验证开发服务器运行

## 执行操作

### 1. 创建目录结构
```
src/views/          # 页面视图
src/router/         # 路由配置
src/api/            # API 接口
src/utils/          # 工具函数
```

### 2. 修改 main.ts
```typescript
import { createApp } from 'vue'
import './style.css'
import App from './App.vue'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import router from './router'

createApp(App).use(ElementPlus).use(router).mount('#app')
```

### 3. 创建 src/api/request.ts
- axios 实例配置，baseURL: 'http://localhost:5000/api'
- 请求拦截器：添加 Authorization header
- 响应拦截器：直接返回 response.data

### 4. 创建 src/api/auth.ts
- 导出 login(username, password) 函数
- 调用 POST /auth/login

### 5. 创建 src/router/index.ts
- history 模式
- 路由配置：/ → redirect /login，/login → LoginView

### 6. 创建 src/views/LoginView.vue
- 居中卡片布局
- 标题：声域友 HydroSonic
- 用户名、密码输入框
- 登录按钮
- 成功后存 localStorage，跳转首页
- 失败显示错误提示

### 7. 修改 App.vue
- 简化为只包含 `<router-view />`

### 8. 修改 index.html
- 添加 Google Fonts：Plus Jakarta Sans + Manrope

### 9. 测试运行
```
cd frontend/hydrosonic-web
npm run dev
```

## 遇到的问题及解决方案

### 问题1：目录创建失败
- **说明**：使用 mkdir -p 在 PowerShell 中不支持多个路径参数
- **解决方案**：逐个创建目录

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/main.ts` | 修改 | 引入 Element Plus 和 Vue Router |
| `src/api/request.ts` | 新建 | axios 封装 |
| `src/api/auth.ts` | 新建 | 认证 API |
| `src/router/index.ts` | 新建 | 路由配置 |
| `src/views/LoginView.vue` | 新建 | 登录页面 |
| `src/App.vue` | 修改 | 简化为 router-view |
| `index.html` | 修改 | 添加 Google Fonts |

## 完成状态

所有任务已完成，前端登录页面已开发完成。

### 访问地址
- 开发服务器：http://localhost:5173
- 登录页面：http://localhost:5173/login

### 默认管理员账号
- 用户名：admin
- 密码：admin123