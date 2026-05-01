# 管理后台房间管理 + 订单管理页面执行计划

## 一、项目研究结论

1. **项目技术栈**：Vue 3 + TypeScript + Vite + Element Plus + Axios
2. **现有文件状态**：
   - `src/api/admin.ts`：已有管理后台基础 API，需要扩展
   - `src/views/admin/RoomManageView.vue`：目前是占位内容
   - `src/views/admin/OrderManageView.vue`：目前是占位内容
   - 其他管理后台页面已有实现，风格可参考

## 二、文件和模块修改

### 1. 扩展管理后台 API（src/api/admin.ts）
- **修改类型**：编辑现有文件
- **新增房间管理类型和函数**：
  - `Room`：id、name、status、currentOrderId、createdAt
  - `RoomStatus`：'Idle' | 'Busy' | 'Cleaning'
  - `getRoomsForAdmin()` - GET `/admin/rooms`
  - `getRoomById(id)` - GET `/admin/rooms/{id}`
  - `updateRoomStatus(id, status)` - PUT `/admin/rooms/{id}/status`
- **新增订单管理类型和函数**：
  - `Order`：id、orderNo、roomId、amount、status、createdAt
  - `OrderStatus`：'InProgress' | 'Completed' | 'Cancelled'
  - `GetOrdersForAdminParams`：page、pageSize
  - `GetOrdersForAdminResponse`：{ total, list }
  - `getOrdersForAdmin(params)` - GET `/admin/orders`
  - `updateOrderStatus(id, status)` - PUT `/admin/orders/{id}/status`

### 2. 重写房间管理页面（src/views/admin/RoomManageView.vue）
- **修改类型**：完全重写
- **页面结构**：
  - 顶部标题"房间管理"
  - el-table 表格：
    - 包厢号
    - 当前订单号
    - 状态（el-tag：Idle绿色/Busy蓝色/Cleaning橙色）
    - 创建时间
    - 操作列：编辑按钮
  - 编辑状态对话框（el-select 切换 Idle/Busy/Cleaning）

### 3. 重写订单管理页面（src/views/admin/OrderManageView.vue）
- **修改类型**：完全重写
- **页面结构**：
  - 顶部标题"订单管理"
  - el-table 表格：
    - 订单号
    - 包厢号
    - 金额（¥xx.00）
    - 状态（el-tag：InProgress蓝色/Completed绿色/Cancelled红色）
    - 创建时间
    - 操作列：编辑按钮
  - 分页组件
  - 编辑状态对话框

### 4. 生成日志文件
- 创建 HydroSonic/logs/21-admin-rooms-orders.md

## 三、执行步骤

1. **修改 src/api/admin.ts**
   - 新增房间管理相关类型
   - 新增房间管理 API 函数
   - 新增订单管理相关类型
   - 新增订单管理 API 函数

2. **重写 src/views/admin/RoomManageView.vue**
   - 实现完整的房间管理页面
   - 表格展示房间列表
   - 状态标签颜色区分
   - 编辑状态对话框

3. **重写 src/views/admin/OrderManageView.vue**
   - 实现完整的订单管理页面
   - 表格展示订单列表
   - 金额格式化
   - 状态标签颜色区分
   - 分页组件
   - 编辑状态对话框

4. **生成日志文件**
   - 创建 HydroSonic/logs/21-admin-rooms-orders.md

## 四、依赖和考虑事项

- ✅ Element Plus 已安装
- ✅ 与其他管理后台页面保持风格一致
- ✅ 禁止修改后端、AdminLayout、router 等文件

## 五、风险处理

- 严格按照用户要求执行，不做额外修改
- 保持代码风格与现有文件一致
- 确保 TypeScript 类型安全
- 实现必要的错误处理
