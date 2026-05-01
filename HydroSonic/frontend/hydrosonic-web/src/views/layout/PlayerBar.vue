<template>
  <div class="player-bar">
    <div class="player-top-line"></div>
    
    <div class="player-content">
      <div class="player-left">
        <div class="album-cover">
          <img src="/Default.png" alt="Cover" class="cover-image" />
        </div>
        <div class="song-info">
          <span class="song-title">未在播放</span>
          <span class="song-artist">---</span>
        </div>
      </div>

      <div class="player-center">
        <div class="player-controls">
          <el-button type="text" class="control-btn">
            <span class="control-text">&lt;</span>
          </el-button>
          <el-button type="primary" class="play-btn" round>
            <VideoPlay class="play-icon" />
          </el-button>
          <el-button type="text" class="control-btn">
            <span class="control-text">&gt;</span>
          </el-button>
        </div>
      </div>

      <div class="player-right">
        <div class="volume-control">
          <span class="volume-icon">🔊</span>
          <el-slider 
            v-model="volume" 
            class="volume-slider"
            :min="0" 
            :max="100" 
            :show-input="false"
            height="4px"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { VideoPlay } from '@element-plus/icons-vue'

const volume = ref(75)
</script>

<style scoped>
.player-bar {
  position: relative;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.player-top-line {
  height: 4px;
  background: linear-gradient(90deg, #006399 0%, #005db7 100%);
}

.player-content {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
}

.player-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.album-cover {
  width: 56px;
  height: 56px;
  border-radius: 8px;
  overflow: hidden;
  background-color: #e6e8ea;
}

.cover-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.song-info {
  display: flex;
  flex-direction: column;
}

.song-title {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  font-weight: 500;
  color: #191c1e;
}

.song-artist {
  font-family: 'Manrope', sans-serif;
  font-size: 12px;
  color: #6f7882;
}

.player-center {
  flex: 1;
  display: flex;
  justify-content: center;
}

.player-controls {
  display: flex;
  align-items: center;
  gap: 20px;
}

.control-btn {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #6f7882;
}

.control-btn:hover {
  color: #191c1e;
}

.control-text {
  font-size: 24px;
  font-weight: 300;
  color: inherit;
}

.play-btn {
  width: 48px;
  height: 48px;
  background: linear-gradient(135deg, #006399 0%, #005db7 100%);
  border: none;
}

.play-btn:hover {
  opacity: 0.9;
}

.play-icon {
  width: 20px;
  height: 20px;
}

.player-right {
  display: flex;
  align-items: center;
}

.volume-control {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 160px;
}

.volume-icon {
  width: 18px;
  height: 18px;
  color: #6f7882;
}

.volume-slider {
  flex: 1;
}

.volume-slider :deep(.el-slider__bar) {
  background: linear-gradient(90deg, #006399 0%, #005db7 100%);
}

.volume-slider :deep(.el-slider__button) {
  width: 14px;
  height: 14px;
  border: 2px solid #006399;
}
</style>