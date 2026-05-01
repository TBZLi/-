# HydroSonic 管理后台仪表盘 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第18步：管理后台仪表盘页面。具体包括：

1. 创建管理后台 API 封装
2. 重写仪表盘页面
3. 生成日志

## 执行步骤

### 步骤 1：创建管理后台 API 封装
创建 `src/api/admin.ts`：
- `getDashboard()` - GET `/admin/dashboard`
- DashboardData 类型：roomCount、todayOrderCount、todayRevenue、userCount
- ApiResponse 类型

### 步骤 2：重写仪表盘页面
重写 `src/views/admin/DashboardView.vue`：
- 顶部标题"仪表盘"
- 四个统计卡片（el-row + el-col）：
  - 总包厢数（OfficeBuilding 图标）
  - 今日订单数（Document 图标）
  - 今日收入（Money 图标，¥xx.00 格式）
  - 活跃用户数（UserFilled 图标）
- 页面加载时调用 getDashboard()
- loading 时显示"加载中..."
- 请求失败显示错误提示

### 步骤 3：生成日志
创建 `logs/18-admin-dashboard.md`

## 文件清单

| 文件路径 | 类型 |
|---------|------|
| `src/api/admin.ts` | 新建 |
| `src/views/admin/DashboardView.vue` | 重写 |
| `logs/18-admin-dashboard.md` | 新建 |

## 注意事项

- 禁止修改后端文件
- 禁止修改 AdminLayout.vue 和 router/index.ts
- 禁止修改用户端页面
- 禁止添加新的依赖