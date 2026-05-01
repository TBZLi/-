<template>
  <div class="room-page">
    <div class="room-info-card">
      <div class="room-header">
        <span class="room-label">包厢号</span>
        <span class="room-id">{{ roomId }}</span>
      </div>
      <div class="room-status">
        <span :class="['status-badge', currentPlaying ? 'playing' : 'idle']">
          {{ currentPlaying ? '播放中' : '空闲' }}
        </span>
      </div>
    </div>

    <div class="current-playing-card" v-if="currentPlaying">
      <div class="playing-cover">
        <img src="/Default.png" alt="Cover" />
      </div>
      <div class="playing-info">
        <h2 class="playing-title">{{ currentPlaying.Title }}</h2>
        <p class="playing-artist">{{ currentPlaying.Artist || '未知歌手' }}</p>
        <div class="progress-bar">
          <div class="progress-fill" style="width: 45%"></div>
        </div>
        <div class="playing-controls">
          <el-button type="text" class="control-btn">
            <span>&lt;</span>
          </el-button>
          <el-button type="primary" class="play-btn" round>
            <span>⏸</span>
          </el-button>
          <el-button type="text" class="control-btn">
            <span>&gt;</span>
          </el-button>
        </div>
      </div>
    </div>

    <div class="current-playing-card empty" v-else>
      <div class="empty-playing">
        <span class="empty-icon">🎵</span>
        <p class="empty-text">未在播放</p>
      </div>
    </div>

    <div class="playlist-section">
      <div class="playlist-header">
        <h3 class="playlist-title">播放列表</h3>
        <span class="playlist-count">{{ playQueue.length }} 首</span>
      </div>

      <div v-if="playQueue.length > 0" class="playlist-list">
        <div
          v-for="(item, index) in playQueue"
          :key="item.QueueId"
          class="playlist-item"
        >
          <span class="item-index">{{ index + 1 }}</span>
          <div class="item-cover">
            <img src="/Default.png" alt="Cover" />
          </div>
          <div class="item-info">
            <span class="item-title">{{ item.Title }}</span>
            <span class="item-artist">{{ item.Artist || '未知' }}</span>
          </div>
          <span class="item-requester">用户{{ item.RequestedByUserId }}</span>
          <div class="item-actions">
            <el-button
              v-if="isAdmin"
              type="text"
              class="action-btn priority-btn"
              @click="handlePriority(item.QueueId)"
            >
              ↑
            </el-button>
            <el-button
              v-if="isAdmin"
              type="text"
              class="action-btn remove-btn"
              @click="handleRemove(item.QueueId)"
            >
              ×
            </el-button>
          </div>
        </div>
      </div>

      <div v-else class="empty-playlist">
        <p class="empty-text">播放列表为空，快去点歌吧！</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getQueue, setPriority, removeFromQueue, type QueueItem } from '../api/queue'

const route = useRoute()
const roomId = computed(() => parseInt(route.params.id as string) || 1)
const queue = ref<QueueItem[]>([])
const isAdmin = computed(() => localStorage.getItem('role') === 'Admin')

let refreshInterval: ReturnType<typeof setInterval> | null = null

const currentPlaying = computed(() => {
  return queue.value.find(item => item.Status === 'Playing')
})

const playQueue = computed(() => {
  return queue.value.filter(item => item.Status !== 'Playing')
})

const fetchQueue = async () => {
  try {
    const response = await getQueue(roomId.value)
    if (response.success) {
      queue.value = response.data
    }
  } catch {
    console.error('获取队列失败')
  }
}

const handlePriority = async (queueId: number) => {
  try {
    const response = await setPriority(queueId)
    if (response.success) {
      ElMessage.success('置顶成功')
      await fetchQueue()
    } else {
      ElMessage.error(response.message || '置顶失败')
    }
  } catch {
    ElMessage.error('置顶失败')
  }
}

const handleRemove = async (queueId: number) => {
  try {
    const response = await removeFromQueue(queueId)
    if (response.success) {
      ElMessage.success('删除成功')
      await fetchQueue()
    } else {
      ElMessage.error(response.message || '删除失败')
    }
  } catch {
    ElMessage.error('删除失败')
  }
}

onMounted(() => {
  fetchQueue()
  refreshInterval = setInterval(fetchQueue, 5000)
})

onUnmounted(() => {
  if (refreshInterval) {
    clearInterval(refreshInterval)
  }
})
</script>

<style scoped>
.room-page {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.room-info-card {
  background: linear-gradient(135deg, #006399 0%, #005db7 100%);
  border-radius: 16px;
  padding: 24px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.room-header {
  display: flex;
  align-items: center;
  gap: 12px;
}

.room-label {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: rgba(255, 255, 255, 0.8);
}

.room-id {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #ffffff;
}

.status-badge {
  font-family: 'Manrope', sans-serif;
  font-size: 13px;
  padding: 8px 16px;
  border-radius: 20px;
  font-weight: 500;
}

.status-badge.idle {
  background-color: rgba(255, 255, 255, 0.2);
  color: #ffffff;
}

.status-badge.playing {
  background-color: #22c55e;
  color: #ffffff;
}

.current-playing-card {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.08);
  display: flex;
  gap: 24px;
}

.current-playing-card.empty {
  justify-content: center;
  align-items: center;
  min-height: 200px;
}

.playing-cover {
  width: 160px;
  height: 160px;
  border-radius: 12px;
  overflow: hidden;
  flex-shrink: 0;
}

.playing-cover img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.playing-info {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 12px;
}

.playing-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 24px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
}

.playing-artist {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: #6f7882;
  margin: 0;
}

.progress-bar {
  height: 6px;
  background-color: #e6e8ea;
  border-radius: 3px;
  overflow: hidden;
}

.progress-fill {
  height: 100%;
  background: linear-gradient(90deg, #006399 0%, #005db7 100%);
  border-radius: 3px;
}

.playing-controls {
  display: flex;
  align-items: center;
  gap: 20px;
}

.control-btn {
  width: 44px;
  height: 44px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
  color: #6f7882;
}

.play-btn {
  width: 56px;
  height: 56px;
  font-size: 18px;
}

.empty-playing {
  text-align: center;
}

.empty-icon {
  font-size: 48px;
  display: block;
  margin-bottom: 16px;
}

.empty-text {
  font-family: 'Manrope', sans-serif;
  font-size: 16px;
  color: #6f7882;
  margin: 0;
}

.playlist-section {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.playlist-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.playlist-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 18px;
  font-weight: 600;
  color: #191c1e;
  margin: 0;
}

.playlist-count {
  font-family: 'Manrope', sans-serif;
  font-size: 13px;
  color: #6f7882;
  background-color: #f7f9fb;
  padding: 4px 12px;
  border-radius: 12px;
}

.playlist-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.playlist-item {
  display: flex;
  align-items: center;
  padding: 12px 16px;
  border-radius: 12px;
  transition: background-color 0.2s ease;
  gap: 12px;
}

.playlist-item:hover {
  background-color: #f7f9fb;
}

.item-index {
  width: 28px;
  height: 28px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 14px;
  font-weight: 600;
  color: #6f7882;
}

.item-cover {
  width: 44px;
  height: 44px;
  border-radius: 8px;
  overflow: hidden;
  flex-shrink: 0;
}

.item-cover img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.item-info {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.item-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 14px;
  font-weight: 500;
  color: #191c1e;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.item-artist {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #6f7882;
}

.item-requester {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #006399;
  width: 80px;
  flex-shrink: 0;
}

.item-actions {
  display: flex;
  gap: 8px;
  opacity: 0;
  transition: opacity 0.2s ease;
}

.playlist-item:hover .item-actions {
  opacity: 1;
}

.action-btn {
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  border-radius: 8px;
}

.priority-btn {
  color: #006399;
}

.priority-btn:hover {
  background-color: rgba(0, 99, 153, 0.1);
}

.remove-btn {
  color: #ef4444;
}

.remove-btn:hover {
  background-color: rgba(239, 68, 68, 0.1);
}

.empty-playlist {
  text-align: center;
  padding: 40px;
}
</style>