# 用户端布局框架开发日志 - 11-user-layout.md

## 任务描述

完成"声域友"点歌系统的第11步：用户端布局框架。具体包括：
1. 创建布局组件（UserLayout、SideNav、TopNav、PlayerBar）
2. 修改路由配置
3. 创建占位页面
4. 生成日志

## 执行操作

### 1. 创建布局组件

#### UserLayout.vue
```
新建文件: src/views/layout/UserLayout.vue
```
- 整体布局：左侧侧边栏 + 右侧内容区
- 使用 Element Plus 的 el-container、el-aside、el-header、el-main、el-footer
- 高度撑满全屏（100vh）
- 背景色使用 var(--surface) = #f7f9fb

#### SideNav.vue
```
新建文件: src/views/layout/SideNav.vue
```
- 深色背景 #1e293b（slate-900）
- 宽度 240px
- 顶部显示品牌名"声域友"和副标题"HydroSonic"
- 菜单项：仪表盘、房间管理、歌曲管理、订单管理、账户管理、系统设置
- 底部用户信息区域 + 退出按钮

#### TopNav.vue
```
新建文件: src/views/layout/TopNav.vue
```
- 高度 64px
- 左侧显示当前页面标题"探索歌曲"
- 右侧通知图标、帮助图标、用户头像
- 背景白色，底部阴影

#### PlayerBar.vue
```
新建文件: src/views/layout/PlayerBar.vue
```
- 高度 80px
- 固定于底部
- 左侧：专辑封面 + 歌曲名 + 歌手名
- 中间：播放控制按钮（上一曲、播放/暂停、下一曲）
- 右侧：音量滑块
- 顶部主色调渐变线

### 2. 修改路由配置
```
修改文件: src/router/index.ts
```
- 添加父路由 `/` → UserLayout
- 子路由重定向：`''` → `/explore`
- 添加子路由：/explore、/charts、/favorites、/room/:id

### 3. 创建占位页面
```
新建文件: src/views/ExploreView.vue
新建文件: src/views/ChartsView.vue
新建文件: src/views/FavoritesView.vue
新建文件: src/views/RoomView.vue
```
每个页面仅显示一行文字说明

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/views/layout/UserLayout.vue` | 新建 | 整体布局容器 |
| `src/views/layout/SideNav.vue` | 新建 | 侧边栏导航 |
| `src/views/layout/TopNav.vue` | 新建 | 顶部导航 |
| `src/views/layout/PlayerBar.vue` | 新建 | 底部播放器 |
| `src/router/index.ts` | 修改 | 路由配置 |
| `src/views/ExploreView.vue` | 新建 | 探索页面占位 |
| `src/views/ChartsView.vue` | 新建 | 榜单页面占位 |
| `src/views/FavoritesView.vue` | 新建 | 收藏页面占位 |
| `src/views/RoomView.vue` | 新建 | 房间页面占位 |

## 布局结构

```
┌─────────────────────────────────────────────────────────────┐
│                    TopNav (64px)                           │
├─────────────┬───────────────────────────────────────────────┤
│             │                                             │
│             │                                             │
│  SideNav    │         el-main (router-view)               │
│   (240px)   │                                             │
│             │                                             │
│             │                                             │
│             ├──────────────────────────────────────────────┤
│             │          PlayerBar (80px)                   │
└─────────────┴──────────────────────────────────────────────┘
```

## 完成状态

所有任务已完成，用户端布局框架已搭建完成。

### 访问地址
- 登录页面：http://localhost:5173/login
- 用户首页：http://localhost:5173/（登录后）

### 路由清单

| 路径 | 组件 | 说明 |
|-----|------|------|
| /login | LoginView | 登录页面 |
| / | UserLayout | 用户布局框架 |
| /explore | ExploreView | 探索歌曲（占位） |
| /charts | ChartsView | 热门榜单（占位） |
| /favorites | FavoritesView | 我的收藏（占位） |
| /room/:id | RoomView | 当前房间（占位） |