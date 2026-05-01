# HydroSonic 管理后台布局框架 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第17步：管理后台布局框架。具体包括：

1. 创建管理后台布局组件 AdminLayout.vue
2. 创建 6 个管理后台占位页面
3. 修改路由配置，添加管理员路由和权限守卫
4. 生成日志

## 执行步骤

### 步骤 1：创建管理后台布局组件
创建 `src/views/admin/AdminLayout.vue`：
- 左侧深色侧边栏（220px，背景 #1e293b）
- 侧边栏顶部"声域友 管理后台"
- 6 个菜单项（el-menu）
- 底部管理员用户名和退出按钮
- 右侧内容区 el-main + router-view
- 全屏 100vh，背景色 #f7f9fb

### 步骤 2：创建管理后台占位页面
在 `src/views/admin/` 下创建：
- DashboardView.vue - "仪表盘"
- RoomManageView.vue - "房间管理"
- SongManageView.vue - "歌曲管理"
- OrderManageView.vue - "订单管理"
- AccountManageView.vue - "账户管理"
- SettingsView.vue - "系统设置"

### 步骤 3：修改路由配置
修改 `src/router/index.ts`：
- 添加 `/admin` 父路由，component: AdminLayout
- meta: { requiresAdmin: true }
- 6 个子路由
- 默认重定向到 dashboard
- 修改 beforeEach 守卫增加管理员权限判断

### 步骤 4：生成日志
创建 `logs/17-admin-layout.md`

## 文件清单

| 文件路径 | 类型 |
|---------|------|
| `src/views/admin/AdminLayout.vue` | 新建 |
| `src/views/admin/DashboardView.vue` | 新建 |
| `src/views/admin/RoomManageView.vue` | 新建 |
| `src/views/admin/SongManageView.vue` | 新建 |
| `src/views/admin/OrderManageView.vue` | 新建 |
| `src/views/admin/AccountManageView.vue` | 新建 |
| `src/views/admin/SettingsView.vue` | 新建 |
| `src/router/index.ts` | 修改 |
| `logs/17-admin-layout.md` | 新建 |

## 注意事项

- 禁止修改后端文件
- 禁止修改用户端页面和布局
- 禁止修改 theme.css
- 禁止修改 SideNav、TopNav、PlayerBar、UserLayout