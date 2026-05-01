<template>
  <div class="side-nav">
    <div class="logo-section">
      <h1 class="brand-name">声域友</h1>
      <p class="brand-subtitle">HydroSonic</p>
    </div>

    <el-menu class="nav-menu" default-active="1" mode="vertical">
      <el-menu-item index="1" @click="router.push('/admin/dashboard')">
        <Grid class="nav-icon" />
        <span>仪表盘</span>
      </el-menu-item>
      <el-menu-item index="2" @click="router.push('/admin/rooms')">
        <OfficeBuilding class="nav-icon" />
        <span>房间管理</span>
      </el-menu-item>
      <el-menu-item index="3" @click="router.push('/admin/songs')">
        <Headset class="nav-icon" />
        <span>歌曲管理</span>
      </el-menu-item>
      <el-menu-item index="4" @click="router.push('/admin/orders')">
        <Document class="nav-icon" />
        <span>订单管理</span>
      </el-menu-item>
      <el-menu-item index="5" @click="router.push('/admin/accounts')">
        <UserFilled class="nav-icon" />
        <span>账户管理</span>
      </el-menu-item>
      <el-menu-item index="6" @click="router.push('/admin/settings')">
        <Setting class="nav-icon" />
        <span>系统设置</span>
      </el-menu-item>
    </el-menu>

    <div class="user-section">
      <div class="user-info">
        <div class="avatar-placeholder">
          <Avatar class="avatar-icon" />
        </div>
        <div class="user-detail">
          <span class="user-name">{{ username }}</span>
          <span class="user-role">{{ role }}</span>
        </div>
      </div>
      <el-button type="text" class="logout-btn" @click="handleLogout">
        <SwitchButton class="logout-icon" />
        <span>退出登录</span>
      </el-button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { 
  Grid, 
  OfficeBuilding, 
  Headset, 
  Document, 
  UserFilled, 
  Setting,
  Avatar,
  SwitchButton
} from '@element-plus/icons-vue'

const router = useRouter()
const username = ref(localStorage.getItem('username') || '用户')
const role = ref(localStorage.getItem('role') || 'User')

const handleLogout = () => {
  localStorage.removeItem('token')
  localStorage.removeItem('username')
  localStorage.removeItem('role')
  window.location.href = '/login'
}
</script>

<style scoped>
.side-nav {
  height: 100%;
  background-color: #1e293b;
  display: flex;
  flex-direction: column;
  padding: 24px 0;
}

.logo-section {
  padding: 0 24px;
  margin-bottom: 32px;
}

.brand-name {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 24px;
  font-weight: 700;
  color: #ffffff;
  margin: 0;
}

.brand-subtitle {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #94a3b8;
  margin: 4px 0 0;
}

.nav-menu {
  flex: 1;
  border-right: none;
  background-color: transparent;
}

.nav-menu :deep(.el-menu-item) {
  color: #cbd5e1;
  height: 48px;
  line-height: 48px;
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
}

.nav-menu :deep(.el-menu-item:hover) {
  background-color: rgba(255, 255, 255, 0.05);
}

.nav-menu :deep(.el-menu-item.is-active) {
  background-color: rgba(0, 99, 153, 0.2);
  color: #95ccff;
}

.nav-icon {
  width: 20px;
  height: 20px;
}

.user-section {
  padding: 20px 24px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
}

.avatar-placeholder {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background-color: rgba(255, 255, 255, 0.1);
  display: flex;
  align-items: center;
  justify-content: center;
}

.avatar-icon {
  width: 20px;
  height: 20px;
  color: #94a3b8;
}

.user-detail {
  display: flex;
  flex-direction: column;
}

.user-name {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  font-weight: 500;
  color: #ffffff;
}

.user-role {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #64748b;
}

.logout-btn {
  width: 100%;
  justify-content: flex-start;
  color: #ef4444;
  font-family: 'Manrope', sans-serif;
  font-size: 13px;
  padding: 0;
}

.logout-btn:hover {
  color: #f87171;
  background-color: rgba(239, 68, 68, 0.1);
}

.logout-icon {
  width: 16px;
  height: 16px;
  margin-right: 8px;
}
</style>