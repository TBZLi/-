# HydroSonic 前端登录页 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第9步：前端登录页。具体包括：

1. 配置 Vue 项目基础结构
2. 创建登录页面组件
3. 配置路由和 API
4. 验证开发服务器运行

## 执行步骤

### 步骤 1：创建目录结构
- `src/views/`
- `src/router/`
- `src/api/`
- `src/utils/`

### 步骤 2：修改 main.ts
- 引入 Element Plus 及样式
- 引入 Vue Router
- 注册插件

### 步骤 3：创建 src/api/request.ts
- axios 实例配置
- 请求拦截器（添加 token）
- 响应拦截器（返回 data）

### 步骤 4：创建 src/api/auth.ts
- 导出 login 函数

### 步骤 5：创建 src/router/index.ts
- history 模式
- 路由配置：/login → LoginView
- 默认重定向到 /login

### 步骤 6：创建 src/views/LoginView.vue
- el-form 登录表单
- 用户名、密码字段
- 调用 login API
- 成功/失败处理

### 步骤 7：修改 App.vue
- 只保留 `<router-view />`

### 步骤 8：修改 index.html
- 添加 Google Fonts（Plus Jakarta Sans + Manrope）

### 步骤 9：验证运行
- npm run dev
- 确认 http://localhost:5173 可访问

### 步骤 10：生成日志
- logs/09-frontend-login.md

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `frontend/hydrosonic-web/src/main.ts` | 修改 | 引入 Element Plus 和 Router |
| `frontend/hydrosonic-web/src/api/request.ts` | 新建 | axios 封装 |
| `frontend/hydrosonic-web/src/api/auth.ts` | 新建 | 认证 API |
| `frontend/hydrosonic-web/src/router/index.ts` | 新建 | 路由配置 |
| `frontend/hydrosonic-web/src/views/LoginView.vue` | 新建 | 登录页面 |
| `frontend/hydrosonic-web/src/App.vue` | 修改 | 简化为 router-view |
| `frontend/hydrosonic-web/index.html` | 修改 | 添加 Google Fonts |
| `logs/09-frontend-login.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改后端任何文件
- 禁止创建除 LoginView 以外的页面
- 禁止添加路由守卫、Pinia、多余路由

## 技术要点

### axios 配置
```typescript
const instance = axios.create({ baseURL: 'http://localhost:5000/api' })

// 请求拦截器：添加 Authorization header
instance.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// 响应拦截器：直接返回 data
instance.interceptors.response.use(response => response.data)
```

### 路由配置
```typescript
const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/login' },
    { path: '/login', name: 'login', component: LoginView }
  ]
})
```

### 登录页面设计
- 页面居中卡片布局
- 标题：声域友 HydroSonic
- 用户名、密码输入框
- 登录按钮
- 成功后存 localStorage，跳转到首页
- 失败显示错误提示