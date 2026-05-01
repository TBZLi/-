<template>
  <div class="favorites-page">
    <div class="favorites-header">
      <h1 class="favorites-title">我的收藏</h1>
      <span class="favorites-count">共 {{ favorites.length }} 首</span>
    </div>

    <div v-if="favorites.length > 0" class="favorites-list">
      <div
        v-for="song in favorites"
        :key="song.id"
        class="song-item"
      >
        <div class="album-cover">
          <img src="/Default.png" alt="Cover" />
        </div>
        <div class="song-info">
          <span class="song-title">{{ song.title }}</span>
          <span class="song-artist">{{ song.artist || '未知歌手' }}</span>
        </div>
        <div class="song-genre">
          <el-tag v-if="song.genre" size="small">{{ song.genre }}</el-tag>
        </div>
        <div class="song-duration">{{ formatDuration(song.duration) }}</div>
        <div class="song-actions">
          <el-button
            type="primary"
            size="small"
            class="action-btn order-btn"
            @click="handleOrder(song.id)"
          >
            点歌
          </el-button>
          <el-button
            type="danger"
            size="small"
            class="action-btn remove-btn"
            @click="handleRemove(song.id)"
          >
            取消收藏
          </el-button>
        </div>
      </div>
    </div>

    <div v-else class="empty-state">
      <div class="empty-content">
        <p class="empty-text">还没有收藏歌曲，去探索歌曲发现好音乐吧！</p>
        <el-button type="primary" class="go-explore-btn" @click="goToExplore">
          探索歌曲
        </el-button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getFavorites, removeFavorite, type Song } from '../api/favorite'
import { addToQueue } from '../api/queue'

const router = useRouter()
const favorites = ref<Song[]>([])
const loading = ref(false)

const fetchFavorites = async () => {
  loading.value = true
  try {
    const response = await getFavorites()
    if (response.success) {
      favorites.value = response.data
    }
  } catch {
    ElMessage.error('获取收藏列表失败')
  } finally {
    loading.value = false
  }
}

const handleOrder = async (songId: number) => {
  try {
    const response = await addToQueue(1, songId)
    if (response.success) {
      ElMessage.success('点歌成功')
    } else {
      ElMessage.error(response.message || '点歌失败')
    }
  } catch {
    ElMessage.error('点歌失败')
  }
}

const handleRemove = async (songId: number) => {
  try {
    const response = await removeFavorite(songId)
    if (response.success) {
      favorites.value = favorites.value.filter(s => s.id !== songId)
      ElMessage.success('已取消收藏')
    } else {
      ElMessage.error(response.message || '取消收藏失败')
    }
  } catch {
    ElMessage.error('取消收藏失败')
  }
}

const goToExplore = () => {
  router.push('/explore')
}

const formatDuration = (seconds: number) => {
  const mins = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${mins}:${secs.toString().padStart(2, '0')}`
}

onMounted(() => {
  fetchFavorites()
})
</script>

<style scoped>
.favorites-page {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.favorites-header {
  display: flex;
  align-items: center;
  gap: 16px;
  background-color: #ffffff;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.favorites-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 24px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
}

.favorites-count {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: #6f7882;
  background-color: #f7f9fb;
  padding: 4px 12px;
  border-radius: 20px;
}

.favorites-list {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 16px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.song-item {
  display: flex;
  align-items: center;
  padding: 16px;
  border-radius: 12px;
  transition: background-color 0.2s ease;
  gap: 16px;
}

.song-item:hover {
  background-color: #f7f9fb;
}

.album-cover {
  width: 56px;
  height: 56px;
  border-radius: 8px;
  overflow: hidden;
  flex-shrink: 0;
  background-color: #e6e8ea;
}

.album-cover img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.song-info {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.song-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 15px;
  font-weight: 600;
  color: #191c1e;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.song-artist {
  font-family: 'Manrope', sans-serif;
  font-size: 13px;
  color: #6f7882;
}

.song-genre {
  width: 80px;
  flex-shrink: 0;
}

.song-duration {
  width: 60px;
  flex-shrink: 0;
  font-family: 'Manrope', sans-serif;
  font-size: 13px;
  color: #6f7882;
  text-align: center;
}

.song-actions {
  display: flex;
  gap: 8px;
  opacity: 0.6;
  transition: opacity 0.2s ease;
}

.song-item:hover .song-actions {
  opacity: 1;
}

.action-btn {
  border-radius: 8px;
}

.order-btn {
  background: linear-gradient(135deg, #006399 0%, #005db7 100%);
  border: none;
}

.remove-btn {
  background-color: transparent;
  border: 1px solid #ef4444;
  color: #ef4444;
}

.remove-btn:hover {
  background-color: #fef2f2;
}

.empty-state {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #ffffff;
  border-radius: 16px;
  padding: 60px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.empty-content {
  text-align: center;
}

.empty-text {
  font-family: 'Manrope', sans-serif;
  font-size: 16px;
  color: #6f7882;
  margin: 0 0 24px;
}

.go-explore-btn {
  background: linear-gradient(135deg, #006399 0%, #005db7 100%);
  border: none;
  border-radius: 9999px;
  padding: 12px 32px;
}
</style>