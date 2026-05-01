<template>
  <div class="top-nav">
    <div class="nav-left">
      <h2 class="page-title">{{ pageTitle }}</h2>
    </div>
    <div class="nav-right">
      <el-button type="text" class="nav-btn">
        <BellFilled class="nav-icon" />
      </el-button>
      <el-button type="text" class="nav-btn">
        <QuestionFilled class="nav-icon" />
      </el-button>
      <div class="user-avatar-wrapper">
        <img 
          src="/Default.png" 
          alt="Avatar" 
          class="user-avatar"
        />
      </div>
    </div>
  </div>    
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { BellFilled, QuestionFilled } from '@element-plus/icons-vue'

const route = useRoute()
const pageTitle = computed(() => (route.meta.title as string) || '探索歌曲')
</script>

<style scoped>
.top-nav {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
}

.nav-left {
  display: flex;
  align-items: center;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 18px;
  font-weight: 600;
  color: #191c1e;
  margin: 0;
}

.nav-right {
  display: flex;
  align-items: center;
  gap: 16px;
}

.nav-btn {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 8px;
  color: #6f7882;
}

.nav-btn:hover {
  background-color: rgba(0, 0, 0, 0.04);
  color: #191c1e;
}

.nav-icon {
  width: 20px;
  height: 20px;
}

.user-avatar-wrapper {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  overflow: hidden;
  background-color: #e6e8ea;
}

.user-avatar {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
</style>