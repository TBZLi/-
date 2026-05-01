# 管理后台布局框架开发日志 - 17-admin-layout.md

## 任务描述

完成"声域友"点歌系统的第17步：管理后台布局框架。

## 执行操作

### 1. 创建管理后台布局组件
```
新建文件: src/views/admin/AdminLayout.vue
```

- 左侧深色侧边栏（220px，背景 #1e293b）
- 顶部显示"声域友 管理后台"
- 6 个菜单项（el-menu）
- 底部管理员用户名和退出按钮
- 右侧内容区 el-main + router-view
- 全屏 100vh，背景色 #f7f9fb

### 2. 创建管理后台占位页面
```
新建文件:
- src/views/admin/DashboardView.vue
- src/views/admin/RoomManageView.vue
- src/views/admin/SongManageView.vue
- src/views/admin/OrderManageView.vue
- src/views/admin/AccountManageView.vue
- src/views/admin/SettingsView.vue
```

### 3. 修改路由配置
```
修改文件: src/router/index.ts
```

- 添加 `/admin` 父路由，component: AdminLayout
- meta: { requiresAdmin: true }
- 6 个子路由
- 默认重定向到 dashboard
- 修改 beforeEach 守卫增加管理员权限判断

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/views/admin/AdminLayout.vue` | 新建 | 管理后台布局组件 |
| `src/views/admin/DashboardView.vue` | 新建 | 仪表盘占位页面 |
| `src/views/admin/RoomManageView.vue` | 新建 | 房间管理占位页面 |
| `src/views/admin/SongManageView.vue` | 新建 | 歌曲管理占位页面 |
| `src/views/admin/OrderManageView.vue` | 新建 | 订单管理占位页面 |
| `src/views/admin/AccountManageView.vue` | 新建 | 账户管理占位页面 |
| `src/views/admin/SettingsView.vue` | 新建 | 系统设置占位页面 |
| `src/router/index.ts` | 修改 | 添加管理后台路由和权限守卫 |

## 管理后台路由

| 路径 | 页面 | 说明 |
|-----|------|------|
| /admin/dashboard | DashboardView | 仪表盘 |
| /admin/rooms | RoomManageView | 房间管理 |
| /admin/songs | SongManageView | 歌曲管理 |
| /admin/orders | OrderManageView | 订单管理 |
| /admin/accounts | AccountManageView | 账户管理 |
| /admin/settings | SettingsView | 系统设置 |

## 权限守卫

| 场景 | 行为 |
|-----|------|
| 无 token，访问非登录页 | 重定向到 /login |
| 有 token，访问登录页 | 重定向到 /explore |
| 非 Admin 用户访问 /admin 路径 | 重定向到 /explore |

## 完成状态

✅ 管理后台布局框架已开发完成