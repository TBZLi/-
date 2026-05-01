<template>
  <div class="admin-layout">
    <aside class="admin-sidebar">
      <div class="sidebar-header">
        <h1 class="sidebar-title">声域友</h1>
        <p class="sidebar-subtitle">管理后台</p>
      </div>

      <div class="sidebar-menu">
        <div
          v-for="item in menuItems"
          :key="item.index"
          :class="['menu-item', { 'is-active': activeMenu === item.index }]"
          @click="router.push(item.index)"
        >
          <component :is="item.icon" class="menu-icon" />
          <span>{{ item.title }}</span>
        </div>
      </div>

      <div class="sidebar-footer">
        <div class="admin-info">
          <span class="admin-name">{{ adminName }}</span>
        </div>
        <el-button type="text" class="logout-btn" @click="handleLogout">
          <SwitchButton class="logout-icon" />
          <span>退出登录</span>
        </el-button>
      </div>
    </aside>

    <main class="admin-main">
      <router-view />
    </main>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import {
  Grid,
  OfficeBuilding,
  Headset,
  Document,
  UserFilled,
  Setting,
  SwitchButton
} from '@element-plus/icons-vue'

const router = useRouter()
const route = useRoute()
const adminName = computed(() => localStorage.getItem('username') || '管理员')
const activeMenu = computed(() => route.path)

const menuItems = [
  { index: '/admin/dashboard', title: '仪表盘', icon: Grid },
  { index: '/admin/rooms', title: '房间管理', icon: OfficeBuilding },
  { index: '/admin/songs', title: '歌曲管理', icon: Headset },
  { index: '/admin/orders', title: '订单管理', icon: Document },
  { index: '/admin/accounts', title: '账户管理', icon: UserFilled },
  { index: '/admin/settings', title: '系统设置', icon: Setting }
]

const handleLogout = () => {
  localStorage.removeItem('token')
  localStorage.removeItem('username')
  localStorage.removeItem('role')
  router.push('/login')
}
</script>

<style scoped>
.admin-layout {
  display: flex;
  height: 100vh;
  background-color: #f7f9fb;
}

.admin-sidebar {
  width: 220px;
  background-color: #1e293b;
  display: flex;
  flex-direction: column;
  padding: 24px 0;
}

.sidebar-header {
  padding: 0 20px;
  margin-bottom: 32px;
}

.sidebar-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 20px;
  font-weight: 700;
  color: #ffffff;
  margin: 0;
}

.sidebar-subtitle {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #94a3b8;
  margin: 4px 0 0;
}

.sidebar-menu {
  flex: 1;
  padding: 0 12px;
}

.menu-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  border-radius: 12px;
  color: #cbd5e1;
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
  margin-bottom: 4px;
}

.menu-item:hover {
  background-color: rgba(255, 255, 255, 0.05);
  color: #ffffff;
}

.menu-item.is-active {
  background-color: rgba(0, 99, 153, 0.2);
  color: #95ccff;
}

.menu-icon {
  width: 18px;
  height: 18px;
  flex-shrink: 0;
}

.sidebar-footer {
  padding: 20px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
}

.admin-info {
  margin-bottom: 16px;
}

.admin-name {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: #ffffff;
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
  margin-right: 8px;
  width: 16px;
  height: 16px;
}

.admin-main {
  flex: 1;
  overflow-y: auto;
  padding: 24px;
}
</style>