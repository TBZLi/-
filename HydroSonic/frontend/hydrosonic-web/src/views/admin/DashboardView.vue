<template>
  <div class="dashboard-page">
    <h1 class="page-title">仪表盘</h1>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else-if="error" class="error-state">
      <p>{{ error }}</p>
    </div>

    <el-row :gutter="20" v-else>
      <el-col :span="6">
        <div class="stat-card">
          <div class="stat-icon-wrapper room-icon">
            <OfficeBuilding class="stat-icon" />
          </div>
          <div class="stat-content">
            <p class="stat-value">{{ stats.roomCount }}</p>
            <p class="stat-label">总包厢数</p>
          </div>
        </div>
      </el-col>

      <el-col :span="6">
        <div class="stat-card">
          <div class="stat-icon-wrapper order-icon">
            <Document class="stat-icon" />
          </div>
          <div class="stat-content">
            <p class="stat-value">{{ stats.todayOrderCount }}</p>
            <p class="stat-label">今日订单</p>
          </div>
        </div>
      </el-col>

      <el-col :span="6">
        <div class="stat-card">
          <div class="stat-icon-wrapper revenue-icon">
            <Money class="stat-icon" />
          </div>
          <div class="stat-content">
            <p class="stat-value">¥{{ formatRevenue(stats.todayRevenue) }}</p>
            <p class="stat-label">今日收入</p>
          </div>
        </div>
      </el-col>

      <el-col :span="6">
        <div class="stat-card">
          <div class="stat-icon-wrapper user-icon">
            <UserFilled class="stat-icon" />
          </div>
          <div class="stat-content">
            <p class="stat-value">{{ stats.userCount }}</p>
            <p class="stat-label">活跃用户</p>
          </div>
        </div>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { OfficeBuilding, Document, Money, UserFilled } from '@element-plus/icons-vue'
import { getDashboard, type DashboardData } from '../../api/admin'

const loading = ref(true)
const error = ref('')
const stats = ref<DashboardData>({
  roomCount: 0,
  todayOrderCount: 0,
  todayRevenue: 0,
  userCount: 0
})

const formatRevenue = (value: number) => {
  return value.toFixed(2)
}

const fetchDashboard = async () => {
  loading.value = true
  error.value = ''
  try {
    const response = await getDashboard()
    if (response.success) {
      stats.value = response.data
    } else {
      error.value = response.message || '获取数据失败'
    }
  } catch (e) {
    error.value = '网络错误，请稍后重试'
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchDashboard()
})
</script>

<style scoped>
.dashboard-page {
  padding: 0;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #191c1e;
  margin: 0 0 32px;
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

.stat-card {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
  display: flex;
  align-items: center;
  gap: 20px;
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.stat-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
}

.stat-icon-wrapper {
  width: 64px;
  height: 64px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.room-icon {
  background-color: rgba(0, 99, 153, 0.1);
}

.order-icon {
  background-color: rgba(34, 197, 94, 0.1);
}

.revenue-icon {
  background-color: rgba(251, 191, 36, 0.1);
}

.user-icon {
  background-color: rgba(139, 92, 246, 0.1);
}

.stat-icon {
  width: 28px;
  height: 28px;
  color: #006399;
}

.order-icon .stat-icon {
  color: #22c55e;
}

.revenue-icon .stat-icon {
  color: #fbbf24;
}

.user-icon .stat-icon {
  color: #8b5cf6;
}

.stat-content {
  flex: 1;
}

.stat-value {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 32px;
  font-weight: 700;
  color: #191c1e;
  margin: 0 0 4px;
}

.stat-label {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: #6f7882;
  margin: 0;
}
</style>