<template>
  <div class="charts-page">
    <div class="charts-header">
      <h1 class="charts-title">热门榜单</h1>
      <div class="charts-tabs">
        <el-button
          :type="activeTab === 'day' ? 'primary' : 'default'"
          class="tab-btn"
          @click="handleTabChange('day')"
        >
          日榜
        </el-button>
        <el-button
          :type="activeTab === 'week' ? 'primary' : 'default'"
          class="tab-btn"
          @click="handleTabChange('week')"
        >
          周榜
        </el-button>
      </div>
    </div>

    <div class="charts-list">
      <div
        v-for="(song, index) in songs"
        :key="song.id"
        class="chart-item"
      >
        <div class="rank" :class="getRankClass(index + 1)">
          {{ index + 1 }}
        </div>
        <div class="album-cover">
          <img src="/Default.png" alt="Cover" />
        </div>
        <div class="song-info">
          <span class="song-title">{{ song.title }}</span>
          <span class="song-artist">{{ song.artist || '未知歌手' }}</span>
        </div>
        <div class="play-count">
          <span class="count-value">{{ song.playCount }}</span>
          <span class="count-label">次播放</span>
        </div>
        <div class="song-actions">
          <el-button
            type="primary"
            size="small"
            class="action-btn order-btn"
            @click="handleOrder(song.id)"
          >
            点歌
          </el-button>
        </div>
      </div>

      <div v-if="songs.length === 0 && !loading" class="empty-state">
        <p>暂无数据</p>
      </div>
    </div>

    <div class="pagination-wrapper">
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="total, sizes, prev, pager, next"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getSongs, type Song } from '../api/song'
import { addToQueue } from '../api/queue'

const activeTab = ref<'day' | 'week'>('day')
const currentPage = ref(1)
const pageSize = ref(20)
const total = ref(0)
const songs = ref<Song[]>([])
const loading = ref(false)

const fetchSongs = async () => {
  loading.value = true
  try {
    const response = await getSongs({
      sortBy: 'PlayCount',
      sortOrder: 'desc',
      page: currentPage.value,
      pageSize: pageSize.value
    })
    if (response.success) {
      songs.value = response.data.list
      total.value = response.data.total
    }
  } catch {
    ElMessage.error('获取榜单失败')
  } finally {
    loading.value = false
  }
}

const handleTabChange = (tab: 'day' | 'week') => {
  activeTab.value = tab
  currentPage.value = 1
  fetchSongs()
}

const handlePageChange = () => {
  fetchSongs()
}

const handleSizeChange = () => {
  currentPage.value = 1
  fetchSongs()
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

const getRankClass = (rank: number) => {
  if (rank === 1) return 'rank-gold'
  if (rank === 2) return 'rank-silver'
  if (rank === 3) return 'rank-bronze'
  return 'rank-default'
}

onMounted(() => {
  fetchSongs()
})
</script>

<style scoped>
.charts-page {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.charts-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background-color: #ffffff;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.charts-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 24px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
}

.charts-tabs {
  display: flex;
  gap: 8px;
}

.tab-btn {
  border-radius: 9999px;
  padding: 8px 24px;
  font-family: 'Manrope', sans-serif;
  font-weight: 500;
}

.tab-btn:not(.el-button--primary) {
  background-color: #f7f9fb;
  border-color: #e6e8ea;
  color: #6f7882;
}

.charts-list {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 16px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.chart-item {
  display: flex;
  align-items: center;
  padding: 16px;
  border-radius: 12px;
  transition: background-color 0.2s ease;
  gap: 16px;
}

.chart-item:hover {
  background-color: #f7f9fb;
}

.rank {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 18px;
  font-weight: 700;
  border-radius: 8px;
  flex-shrink: 0;
}

.rank-gold {
  background: linear-gradient(135deg, #FFD700 0%, #FFA500 100%);
  color: #ffffff;
}

.rank-silver {
  background: linear-gradient(135deg, #C0C0C0 0%, #A8A8A8 100%);
  color: #ffffff;
}

.rank-bronze {
  background: linear-gradient(135deg, #CD7F32 0%, #B8860B 100%);
  color: #ffffff;
}

.rank-default {
  background-color: #e6e8ea;
  color: #6f7882;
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

.play-count {
  width: 100px;
  flex-shrink: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.count-value {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 16px;
  font-weight: 700;
  color: #006399;
}

.count-label {
  font-family: 'Manrope', sans-serif;
  font-size: 11px;
  color: #6f7882;
}

.song-actions {
  opacity: 0.6;
  transition: opacity 0.2s ease;
}

.chart-item:hover .song-actions {
  opacity: 1;
}

.action-btn {
  border-radius: 8px;
}

.order-btn {
  background: linear-gradient(135deg, #006399 0%, #005db7 100%);
  border: none;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
  color: #6f7882;
  font-family: 'Manrope', sans-serif;
}

.pagination-wrapper {
  display: flex;
  justify-content: center;
  padding: 20px 0;
}

.pagination-wrapper :deep(.el-pagination) {
  font-family: 'Manrope', sans-serif;
}
</style>