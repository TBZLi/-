<template>
  <div class="explore-page">
    <div class="filter-card">
      <div class="filter-row">
        <el-input
          v-model="searchText"
          placeholder="搜索歌曲或歌手..."
          class="search-input"
          clearable
          @input="handleSearch"
        >
          <template #prefix>
            <Search class="search-icon" />
          </template>
        </el-input>
        <el-select
          v-model="selectedGenre"
          placeholder="流派"
          class="genre-select"
          @change="handleGenreChange"
        >
          <el-option label="全部" value="" />
          <el-option label="流行" value="流行" />
          <el-option label="摇滚" value="摇滚" />
          <el-option label="民谣" value="民谣" />
          <el-option label="电子" value="电子" />
          <el-option label="嘻哈" value="嘻哈" />
          <el-option label="古典" value="古典" />
        </el-select>
      </div>
    </div>

    <div class="song-list">
      <div
        v-for="song in songs"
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
        <div class="song-playcount">{{ song.playCount }} 次</div>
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
            class="action-btn favorite-btn"
            @click="handleToggleFavorite(song.id)"
          >
            {{ isFavorite(song.id) ? '❤️' : '🤍' }}
          </el-button>
        </div>
      </div>

      <div v-if="songs.length === 0 && !loading" class="empty-state">
        <p>暂无歌曲</p>
      </div>
    </div>

    <div class="pagination-wrapper">
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getSongs, type Song } from '../api/song'
import { addFavorite, removeFavorite } from '../api/favorite'
import { addToQueue } from '../api/queue'

const searchText = ref('')
const selectedGenre = ref('')
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)
const songs = ref<Song[]>([])
const loading = ref(false)
const favoriteIds = reactive(new Set<number>())

let searchTimer: ReturnType<typeof setTimeout> | null = null

const handleSearch = () => {
  if (searchTimer) {
    clearTimeout(searchTimer)
  }
  searchTimer = setTimeout(() => {
    currentPage.value = 1
    fetchSongs()
  }, 500)
}

const handleGenreChange = () => {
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

const fetchSongs = async () => {
  loading.value = true
  try {
    const response = await getSongs({
      search: searchText.value || undefined,
      genre: selectedGenre.value || undefined,
      page: currentPage.value,
      pageSize: pageSize.value
    })
    if (response.success) {
      songs.value = response.data.list
      total.value = response.data.total
    }
  } catch (error) {
    ElMessage.error('获取歌曲列表失败')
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
  } catch (error) {
    ElMessage.error('点歌失败')
  }
}

const isFavorite = (songId: number) => {
  return favoriteIds.has(songId)
}

const handleToggleFavorite = async (songId: number) => {
  try {
    if (isFavorite(songId)) {
      const response = await removeFavorite(songId)
      if (response.success) {
        favoriteIds.delete(songId)
        ElMessage.success('已取消收藏')
      }
    } else {
      const response = await addFavorite(songId)
      if (response.success) {
        favoriteIds.add(songId)
        ElMessage.success('已添加到收藏')
      }
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

const formatDuration = (seconds: number) => {
  const mins = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${mins}:${secs.toString().padStart(2, '0')}`
}

onMounted(() => {
  fetchSongs()
})
</script>

<style scoped>
.explore-page {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.filter-card {
  background-color: #ffffff;
  border-radius: 16px;
  padding: 20px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.filter-row {
  display: flex;
  gap: 16px;
  align-items: center;
}

.search-input {
  flex: 1;
  max-width: 400px;
}

.search-input :deep(.el-input__wrapper) {
  border-radius: 12px;
  background-color: #f7f9fb;
}

.search-icon {
  width: 16px;
  height: 16px;
  color: #6f7882;
}

.genre-select {
  width: 140px;
}

.genre-select :deep(.el-input__wrapper) {
  border-radius: 12px;
  background-color: #f7f9fb;
}

.song-list {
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

.song-playcount {
  width: 80px;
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

.favorite-btn {
  width: 32px;
  height: 32px;
  padding: 0;
  border-radius: 8px;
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