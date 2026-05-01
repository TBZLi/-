<template>
  <div class="rooms-page">
    <div class="page-header">
      <h1 class="page-title">房间管理</h1>
    </div>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else-if="error" class="error-state">
      <p>{{ error }}</p>
    </div>

    <div v-else>
      <el-table :data="rooms" stripe class="rooms-table">
        <el-table-column prop="name" label="包厢号" width="180" />
        <el-table-column prop="currentOrderId" label="当前订单号" width="180">
          <template #default="{ row }">
            {{ row.currentOrderId || '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="150">
          <template #default="{ row }">
            <el-tag :type="getRoomStatusType(row.status)">
              {{ getRoomStatusText(row.status) }}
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
    </div>

    <el-dialog
      v-model="dialogVisible"
      title="编辑房间状态"
      width="400px"
      :close-on-click-modal="false"
    >
      <el-form label-width="80px">
        <el-form-item label="当前状态">
          <el-select v-model="editingStatus" style="width: 100%;">
            <el-option label="空闲 (Idle)" value="Idle" />
            <el-option label="使用中 (Busy)" value="Busy" />
            <el-option label="清洁中 (Cleaning)" value="Cleaning" />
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
  getRoomsForAdmin,
  updateRoomStatus,
  type Room,
  type RoomStatus
} from '../../api/admin'

const loading = ref(true)
const error = ref('')
const rooms = ref<Room[]>([])
const dialogVisible = ref(false)
const editingRoom = ref<Room | null>(null)
const editingStatus = ref<RoomStatus>('Idle')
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

const getRoomStatusType = (status: RoomStatus) => {
  switch (status) {
    case 'Idle':
      return 'success'
    case 'Busy':
      return 'primary'
    case 'Cleaning':
      return 'warning'
    default:
      return ''
  }
}

const getRoomStatusText = (status: RoomStatus) => {
  switch (status) {
    case 'Idle':
      return '空闲'
    case 'Busy':
      return '使用中'
    case 'Cleaning':
      return '清洁中'
    default:
      return status
  }
}

const fetchRooms = async () => {
  loading.value = true
  error.value = ''
  try {
    const response = await getRoomsForAdmin()
    if (response.success) {
      rooms.value = response.data
    } else {
      error.value = response.message || '获取数据失败'
    }
  } catch (e) {
    error.value = '网络错误，请稍后重试'
  } finally {
    loading.value = false
  }
}

const openEditDialog = (room: Room) => {
  editingRoom.value = room
  editingStatus.value = room.status
  dialogVisible.value = true
}

const handleSubmit = async () => {
  if (!editingRoom.value) return
  submitting.value = true
  try {
    const response = await updateRoomStatus(editingRoom.value.id, editingStatus.value)
    if (response.success) {
      ElMessage.success('状态更新成功')
      dialogVisible.value = false
      fetchRooms()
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
  fetchRooms()
})
</script>

<style scoped>
.rooms-page {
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

.rooms-table {
  background-color: #ffffff;
  border-radius: 12px;
  overflow: hidden;
}
</style>
