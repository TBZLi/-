<template>
  <el-container class="user-layout">
    <el-aside width="240px" class="side-nav-wrapper">
      <SideNav />
    </el-aside>
    <el-container class="main-container">
      <el-header class="top-nav">
        <TopNav />
      </el-header>
      <el-main class="content-area">
        <router-view />
      </el-main>
      <el-footer class="player-bar">
        <PlayerBar />
      </el-footer>
    </el-container>
  </el-container>
</template>

<script setup lang="ts">
import SideNav from './SideNav.vue'
import TopNav from './TopNav.vue'
import PlayerBar from './PlayerBar.vue'
</script>

<style scoped>
.user-layout {
  height: 100vh;
  background-color: var(--surface);
}

.side-nav-wrapper {
  padding: 0;
  border: none;
}

.main-container {
  flex-direction: column;
  height: 100%;
}

.top-nav {
  height: 64px;
  padding: 0;
  background-color: #ffffff;
  border: none;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
}

.content-area {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
}

.player-bar {
  height: 80px;
  padding: 0;
  background-color: #ffffff;
  border: none;
  box-shadow: 0 -2px 8px rgba(0, 0, 0, 0.04);
}
</style>