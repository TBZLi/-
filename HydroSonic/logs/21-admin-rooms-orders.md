# 管理后台房间管理 + 订单管理页面开发日志 - 21-admin-rooms-orders.md

## 任务描述

完成"声域友"点歌系统的第 21 步：管理后台房间管理 + 订单管理页面。

## 执行操作

### 1. 扩展管理后台 API（src/api/admin.ts）
- **新增房间管理类型和函数**：
  - `RoomStatus` 类型：'Idle' | 'Busy' | 'Cleaning'
  - `Room` 接口：id、name、status、currentOrderId、createdAt
  - `GetRoomsForAdminResponse` 接口
  - `GetRoomByIdResponse` 接口
  - `getRoomsForAdmin()` - GET `/admin/rooms`
  - `getRoomById(id)` - GET `/admin/rooms/{id}`
  - `updateRoomStatus(id, status)` - PUT `/admin/rooms/{id}/status`

- **新增订单管理类型和函数**：
  - `OrderStatus` 类型：'InProgress' | 'Completed' | 'Cancelled'
  - `Order` 接口：id、orderNo、roomId、amount、status、createdAt
  - `GetOrdersForAdminParams` 接口：page、pageSize
  - `GetOrdersForAdminResponse` 接口：{ total, list }
  - `getOrdersForAdmin(params)` - GET `/admin/orders`
  - `updateOrderStatus(id, status)` - PUT `/admin/orders/{id}/status`

### 2. 重写房间管理页面（src/views/admin/RoomManageView.vue）
- **页面结构**：
  - 顶部标题"房间管理"
  - el-table 表格：
    - 包厢号
    - 当前订单号（无订单时显示"-"）
    - 状态（el-tag：Idle绿色/Busy蓝色/Cleaning橙色）
    - 创建时间（yyyy-MM-dd HH:mm 格式）
    - 操作列：编辑按钮
  - 编辑状态对话框（el-select 切换 Idle/Busy/Cleaning）

- **数据逻辑**：
  - 页面加载调用 getRoomsForAdmin() 获取房间列表
  - 编辑状态调用 updateRoomStatus()，成功后刷新
  - 所有操作成功/失败都用 ElMessage 提示

### 3. 重写订单管理页面（src/views/admin/OrderManageView.vue）
- **页面结构**：
  - 顶部标题"订单管理"
  - el-table 表格：
    - 订单号
    - 包厢号
    - 金额（¥xx.00 格式）
    - 状态（el-tag：InProgress蓝色/Completed绿色/Cancelled红色）
    - 创建时间（yyyy-MM-dd HH:mm 格式）
    - 操作列：编辑按钮
  - 分页组件
  - 编辑状态对话框（el-select 切换 InProgress/Completed/Cancelled）

- **数据逻辑**：
  - 页面加载调用 getOrdersForAdmin() 获取订单列表
  - 编辑状态调用 updateOrderStatus()，成功后刷新
  - 分页切换刷新数据
  - 所有操作成功/失败都用 ElMessage 提示

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/api/admin.ts` | 编辑 | 扩展房间和订单管理 API |
| `src/views/admin/RoomManageView.vue` | 重写 | 房间管理页面 |
| `src/views/admin/OrderManageView.vue` | 重写 | 订单管理页面 |

## 完成状态

✅ 管理后台房间管理 + 订单管理页面已开发完成

### 功能清单

| 功能 | 状态 |
|-----|------|
| 房间列表展示 | ✅ |
| 房间状态标签（Idle绿色/Busy蓝色/Cleaning橙色） | ✅ |
| 房间状态编辑对话框 | ✅ |
| 订单列表展示 | ✅ |
| 订单金额格式化（¥xx.00） | ✅ |
| 订单状态标签（InProgress蓝色/Completed绿色/Cancelled红色） | ✅ |
| 订单状态编辑对话框 | ✅ |
| 订单分页功能 | ✅ |
| 加载状态 | ✅ |
| 错误处理 | ✅ |
| 操作成功/失败提示 | ✅ |
