<template>
  <div class="songs-page">
    <div class="page-header">
      <h1 class="page-title">歌曲管理</h1>
      <el-button type="primary" @click="openCreateDialog">新增歌曲</el-button>
    </div>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else-if="error" class="error-state">
      <p>{{ error }}</p>
    </div>

    <div v-else>
      <el-table :data="songs" stripe class="songs-table">
        <el-table-column label="封面" width="80">
          <template #default>
            <img src="/Default.png" class="cover-img" alt="Cover" />
          </template>
        </el-table-column>
        <el-table-column prop="title" label="歌曲名" width="180">
          <template #default="{ row }">
            <span class="title-text">{{ row.title }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="artist" label="歌手" width="150">
          <template #default="{ row }">
            {{ row.artist || '未知歌手' }}
          </template>
        </el-table-column>
        <el-table-column prop="genre" label="流派" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.genre">{{ row.genre }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="duration" label="时长" width="100">
          <template #default="{ row }">
            {{ formatDuration(row.duration) }}
          </template>
        </el-table-column>
        <el-table-column prop="playCount" label="播放次数" width="100">
          <template #default="{ row }">
            {{ row.playCount }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160">
          <template #default="{ row }">
            <el-button size="small" @click="openEditDialog(row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination-wrapper">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchSongs"
          @current-change="fetchSongs"
        />
      </div>
    </div>

    <el-dialog
      v-model="dialogVisible"
      :title="isEdit ? '编辑歌曲' : '新增歌曲'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form label-width="80px">
        <el-form-item label="歌曲名">
          <el-input v-model="formData.title" placeholder="请输入歌曲名" />
        </el-form-item>
        <el-form-item label="歌手">
          <el-input v-model="formData.artist" placeholder="请输入歌手" />
        </el-form-item>
        <el-form-item label="流派">
          <el-select v-model="formData.genre" placeholder="请选择流派" style="width: 100%;">
            <el-option label="流行" value="流行" />
            <el-option label="摇滚" value="摇滚" />
            <el-option label="民谣" value="民谣" />
            <el-option label="电子" value="电子" />
            <el-option label="嘻哈" value="嘻哈" />
            <el-option label="古典" value="古典" />
          </el-select>
        </el-form-item>
        <el-form-item label="时长">
          <el-input-number v-model="formData.duration" :min="1" style="width: 100%;" />
          <span style="margin-left: 8px;">秒</span>
        </el-form-item>
        <el-form-item label="封面">
          <el-upload class="upload-demo" action="#" :auto-upload="false">
            <el-button type="primary">选择文件</el-button>
            <template #tip>
              <div class="el-upload__tip">
                暂不支持上传，仅占位
              </div>
            </template>
          </el-upload>
        </el-form-item>
        <el-form-item label="音频">
          <el-upload class="upload-demo" action="#" :auto-upload="false">
            <el-button type="primary">选择文件</el-button>
            <template #tip>
              <div class="el-upload__tip">
                暂不支持上传，仅占位
              </div>
            </template>
          </el-upload>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="submitting">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  getSongsForAdmin,
  updateSong,
  deleteSong,
  createSong,
  type UpdateSongData
} from '../../api/admin'
import type { Song } from '../../api/song'

const loading = ref(true)
const error = ref('')
const songs = ref<Song[]>([])
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(10)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editingSong = ref<Song | null>(null)
const submitting = ref(false)

const formData = reactive<UpdateSongData>({
  title: '',
  artist: '',
  genre: '',
  duration: 0
})

const formatDuration = (seconds: number) => {
  const mins = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${mins}:${secs.toString().padStart(2, '0')}`
}

const fetchSongs = async () => {
  loading.value = true
  error.value = ''
  try {
    const response = await getSongsForAdmin({
      page: currentPage.value,
      pageSize: pageSize.value
    })
    if (response.success) {
      songs.value = response.data.list
      total.value = response.data.total
    } else {
      error.value = response.message || '获取数据失败'
    }
  } catch (e) {
    error.value = '网络错误，请稍后重试'
  } finally {
    loading.value = false
  }
}

const openCreateDialog = () => {
  isEdit.value = false
  editingSong.value = null
  formData.title = ''
  formData.artist = ''
  formData.genre = ''
  formData.duration = 0
  dialogVisible.value = true
}

const openEditDialog = (song: Song) => {
  isEdit.value = true
  editingSong.value = song
  formData.title = song.title
  formData.artist = song.artist || ''
  formData.genre = song.genre || ''
  formData.duration = song.duration
  dialogVisible.value = true
}

const handleSubmit = async () => {
  if (!formData.title || !formData.artist || !formData.genre || formData.duration <= 0) {
    ElMessage.warning('请填写完整信息')
    return
  }

  submitting.value = true
  try {
    let response
    if (isEdit.value && editingSong.value) {
      response = await updateSong(editingSong.value.id, formData)
    } else {
      response = await createSong(formData)
    }

    if (response.success) {
      ElMessage.success(isEdit.value ? '编辑成功' : '新增成功')
      dialogVisible.value = false
      fetchSongs()
    } else {
      ElMessage.error(response.message || '操作失败')
    }
  } catch (e) {
    ElMessage.error('网络错误，请稍后重试')
  } finally {
    submitting.value = false
  }
}

const handleDelete = async (song: Song) => {
  try {
    await ElMessageBox.confirm(
      `确定要删除歌曲《${song.title}》吗？`,
      '提示',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )

    const response = await deleteSong(song.id)
    if (response.success) {
      ElMessage.success('删除成功')
      fetchSongs()
    } else {
      ElMessage.error(response.message || '删除失败')
    }
  } catch (e) {
    if (e !== 'cancel') {
      ElMessage.error('网络错误，请稍后重试')
    }
  }
}

onMounted(() => {
  fetchSongs()
})
</script>

<style scoped>
.songs-page {
  padding: 0;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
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

.songs-table {
  background-color: #ffffff;
  border-radius: 12px;
  overflow: hidden;
}

.cover-img {
  width: 48px;
  height: 48px;
  border-radius: 8px;
  object-fit: cover;
}

.title-text {
  font-weight: 600;
  color: #191c1e;
}

.pagination-wrapper {
  display: flex;
  justify-content: flex-end;
  margin-top: 24px;
}
</style>
