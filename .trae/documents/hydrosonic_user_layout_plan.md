# HydroSonic 用户端布局框架 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第11步：用户端布局框架。具体包括：

1. 创建布局组件（UserLayout、SideNav、TopNav、PlayerBar）
2. 修改路由配置
3. 创建占位页面
4. 生成日志

## 执行步骤

### 步骤 1：创建布局组件
- `src/views/layout/UserLayout.vue` - 整体布局框架
- `src/views/layout/SideNav.vue` - 侧边栏导航
- `src/views/layout/TopNav.vue` - 顶部导航栏
- `src/views/layout/PlayerBar.vue` - 底部播放器

### 步骤 2：修改路由配置
- 修改 `src/router/index.ts`
- 添加父路由 `/` → UserLayout
- 添加子路由重定向和占位页面路由

### 步骤 3：创建占位页面
- `src/views/ExploreView.vue` - 探索歌曲
- `src/views/ChartsView.vue` - 热门榜单
- `src/views/FavoritesView.vue` - 我的收藏
- `src/views/RoomView.vue` - 当前房间

### 步骤 4：生成日志
- `logs/11-user-layout.md`

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `src/views/layout/UserLayout.vue` | 新建 | 整体布局容器 |
| `src/views/layout/SideNav.vue` | 新建 | 侧边栏导航 |
| `src/views/layout/TopNav.vue` | 新建 | 顶部导航 |
| `src/views/layout/PlayerBar.vue` | 新建 | 底部播放器 |
| `src/router/index.ts` | 修改 | 路由配置 |
| `src/views/ExploreView.vue` | 新建 | 探索页面占位 |
| `src/views/ChartsView.vue` | 新建 | 榜单页面占位 |
| `src/views/FavoritesView.vue` | 新建 | 收藏页面占位 |
| `src/views/RoomView.vue` | 新建 | 房间页面占位 |
| `logs/11-user-layout.md` | 新建 | 操作日志 |

## 设计规范

### 布局结构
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

### 颜色规范
- 侧边栏背景：#1e293b (slate-900)
- 页面背景：#f7f9fb (surface)
- 顶部/底部背景：#ffffff

### 图标清单
| 菜单 | 图标名 |
|-----|-------|
| 仪表盘 | LayoutDashboard |
| 房间管理 | MeetingRoom |
| 歌曲管理 | LibraryMusic |
| 订单管理 | ReceiptLong |
| 账户管理 | ManageAccounts |
| 系统设置 | Settings |

## 注意事项

- 禁止修改后端文件
- 禁止修改 LoginView.vue 或 theme.css
- 占位页面仅显示一行文字
- 不添加路由守卫