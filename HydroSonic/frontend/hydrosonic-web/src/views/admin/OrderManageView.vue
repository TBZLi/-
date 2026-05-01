<template>
  <div class="orders-page">
    <div class="page-header">
      <h1 class="page-title">订单管理</h1>
    </div>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else-if="error" class="error-state">
      <p>{{ error }}</p>
    </div>

    <div v-else>
      <el-table :data="orders" stripe class="orders-table">
        <el-table-column prop="orderNo" label="订单号" width="200" />
        <el-table-column prop="roomId" label="包厢号" width="120" />
        <el-table-column prop="amount" label="金额" width="150">
          <template #default="{ row }">
            <span class="amount-text">¥{{ row.amount.toFixed(2) }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="150">
          <template #default="{ row }">
            <el-tag :type="getOrderStatusType(row.status)">
              {{ getOrderStatusText(row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" width="180">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template #default="{ row }">
            <el-button size="small" @click="openEditDialog(row)">编辑</el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination-wrapper">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchOrders"
          @current-change="fetchOrders"
        />
      </div>
    </div>

    <el-dialog
      v-model="dialogVisible"
      title="编辑订单状态"
      width="400px"
      :close-on-click-modal="false"
    >
      <el-form label-width="80px">
        <el-form-item label="当前状态">
          <el-select v-model="editingStatus" style="width: 100%;">
            <el-option label="进行中 (InProgress)" value="InProgress" />
            <el-option label="已完成 (Completed)" value="Completed" />
            <el-option label="已取消 (Cancelled)" value="Cancelled" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="submitting">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import {
  getOrdersForAdmin,
  updateOrderStatus,
  type Order,
  type OrderStatus
} from '../../api/admin'

const loading = ref(true)
const error = ref('')
const orders = ref<Order[]>([])
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(10)
const dialogVisible = ref(false)
const editingOrder = ref<Order | null>(null)
const editingStatus = ref<OrderStatus>('InProgress')
const submitting = ref(false)

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  return `${year}-${month}-${day} ${hours}:${minutes}`
}

const getOrderStatusType = (status: OrderStatus) => {
  switch (status) {
    case 'InProgress':
      return 'primary'
    case 'Completed':
      return 'success'
    case 'Cancelled':
      return 'danger'
    default:
      return ''
  }
}

const getOrderStatusText = (status: OrderStatus) => {
  switch (status) {
    case 'InProgress':
      return '进行中'
    case 'Completed':
      return '已完成'
    case 'Cancelled':
      return '已取消'
    default:
      return status
  }
}

const fetchOrders = async () => {
  loading.value = true
  error.value = ''
  try {
    const response = await getOrdersForAdmin({
      page: currentPage.value,
      pageSize: pageSize.value
    })
    if (response.success) {
      orders.value = response.data.list
      total.value = response.data.total
    } else {
      error.value = response.message || '获取数据失败'
    }
  } catch (e) {
    error.value = '网络错误，请稍后重试'
  } finally {
    loading.value = false
  }
}

const openEditDialog = (order: Order) => {
  editingOrder.value = order
  editingStatus.value = order.status
  dialogVisible.value = true
}

const handleSubmit = async () => {
  if (!editingOrder.value) return
  submitting.value = true
  try {
    const response = await updateOrderStatus(editingOrder.value.id, editingStatus.value)
    if (response.success) {
      ElMessage.success('状态更新成功')
      dialogVisible.value = false
      fetchOrders()
    } else {
      ElMessage.error(response.message || '状态更新失败')
    }
  } catch (e) {
    ElMessage.error('网络错误，请稍后重试')
  } finally {
    submitting.value = false
  }
}

onMounted(() => {
  fetchOrders()
})
</script>

<style scoped>
.orders-page {
  padding: 0;
}

.page-header {
  margin-bottom: 24px;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
}

.loading-state,
.error-state {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 300px;
}

.error-state {
  color: #ef4444;
}

.orders-table {
  background-color: #ffffff;
  border-radius: 12px;
  overflow: hidden;
}

.amount-text {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-weight: 600;
  color: #191c1e;
}

.pagination-wrapper {
  display: flex;
  justify-content: flex-end;
  margin-top: 24px;
}
</style>
