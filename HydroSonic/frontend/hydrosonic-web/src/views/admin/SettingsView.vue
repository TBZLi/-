<template>
  <div class="settings-page">
    <div class="page-header">
      <h1 class="page-title">系统设置</h1>
    </div>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else class="settings-card">
      <el-card shadow="never">
        <div class="settings-section">
          <h3 class="section-title">平台信息</h3>
          <el-form label-width="120px">
            <el-form-item label="平台名称">
              <el-input v-model="formData.platformName" placeholder="请输入平台名称" />
            </el-form-item>
            <el-form-item label="平台简介">
              <el-input
                v-model="formData.platformDesc"
                type="textarea"
                :rows="3"
                placeholder="请输入平台简介"
              />
            </el-form-item>
            <el-form-item label="客服电话">
              <el-input v-model="formData.servicePhone" placeholder="请输入客服电话" />
            </el-form-item>
            <el-form-item label="客服邮箱">
              <el-input v-model="formData.serviceEmail" placeholder="请输入客服邮箱" />
            </el-form-item>
          </el-form>
        </div>

        <el-divider />

        <div class="settings-section">
          <h3 class="section-title">点歌设置</h3>
          <el-form label-width="120px">
            <el-form-item label="每人最大点歌数">
              <el-input-number
                v-model="formData.maxOrderPerUser"
                :min="1"
                :max="100"
              />
            </el-form-item>
            <el-form-item label="允许重复点歌">
              <el-switch v-model="formData.allowRepeatOrder" />
            </el-form-item>
            <el-form-item label="队列最大长度">
              <el-input-number
                v-model="formData.maxQueueLength"
                :min="1"
                :max="500"
              />
            </el-form-item>
            <el-form-item label="默认房间ID">
              <el-input-number
                v-model="formData.defaultRoomId"
                :min="1"
              />
            </el-form-item>
          </el-form>
        </div>

        <el-divider />

        <div class="settings-section">
          <h3 class="section-title">安全设置</h3>
          <el-form label-width="120px">
            <el-form-item label="日志保留期限">
              <el-select v-model="formData.logRetention" style="width: 100%;">
                <el-option label="30天" value="30" />
                <el-option label="90天" value="90" />
                <el-option label="180天" value="180" />
                <el-option label="永久" value="永久" />
              </el-select>
            </el-form-item>
            <el-form-item label="二次验证">
              <el-switch v-model="formData.secondaryAuth" />
            </el-form-item>
          </el-form>
        </div>

        <div class="form-footer">
          <el-button type="primary" @click="handleSave" :loading="saving">保存设置</el-button>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getSettings, updateSettings, type SystemSettings } from '../../api/admin'

const loading = ref(true)
const saving = ref(false)

interface FormData {
  platformName: string
  platformDesc: string
  servicePhone: string
  serviceEmail: string
  maxOrderPerUser: number
  allowRepeatOrder: boolean
  maxQueueLength: number
  defaultRoomId: number
  logRetention: string
  secondaryAuth: boolean
}

const formData = reactive<FormData>({
  platformName: '',
  platformDesc: '',
  servicePhone: '',
  serviceEmail: '',
  maxOrderPerUser: 10,
  allowRepeatOrder: false,
  maxQueueLength: 100,
  defaultRoomId: 1,
  logRetention: '90',
  secondaryAuth: false
})

const settingsKeyMap: Record<string, keyof FormData> = {
  '平台名称': 'platformName',
  '平台简介': 'platformDesc',
  '客服电话': 'servicePhone',
  '客服邮箱': 'serviceEmail',
  '每人最大点歌数': 'maxOrderPerUser',
  '是否允许重复点歌': 'allowRepeatOrder',
  '队列最大长度': 'maxQueueLength',
  '默认房间ID': 'defaultRoomId',
  '操作日志保留期限': 'logRetention',
  '敏感操作二次验证': 'secondaryAuth'
}

const reverseKeyMap: Record<keyof FormData, string> = {
  platformName: '平台名称',
  platformDesc: '平台简介',
  servicePhone: '客服电话',
  serviceEmail: '客服邮箱',
  maxOrderPerUser: '每人最大点歌数',
  allowRepeatOrder: '是否允许重复点歌',
  maxQueueLength: '队列最大长度',
  defaultRoomId: '默认房间ID',
  logRetention: '操作日志保留期限',
  secondaryAuth: '敏感操作二次验证'
}

const parseValue = (key: string, value: string): string | number | boolean => {
  if (key === '是否允许重复点歌' || key === '敏感操作二次验证') {
    return value === 'true'
  }
  if (key === '每人最大点歌数' || key === '队列最大长度' || key === '默认房间ID') {
    return parseInt(value, 10) || 0
  }
  return value
}

const fetchSettings = async () => {
  loading.value = true
  try {
    const response = await getSettings()
    if (response.success) {
      const settings = response.data
      for (const [backendKey, value] of Object.entries(settings)) {
        const formKey = settingsKeyMap[backendKey]
        if (formKey) {
          const parsedValue = parseValue(backendKey, value)
          ;(formData as any)[formKey] = parsedValue
        }
      }
    }
  } catch (e) {
    ElMessage.error('获取设置失败')
  } finally {
    loading.value = false
  }
}

const handleSave = async () => {
  saving.value = true
  try {
    const settings: SystemSettings = {}
    for (const [formKey, backendKey] of Object.entries(reverseKeyMap)) {
      let value = (formData as any)[formKey]
      if (formKey === 'allowRepeatOrder' || formKey === 'secondaryAuth') {
        value = value ? 'true' : 'false'
      }
      settings[backendKey] = String(value)
    }

    const response = await updateSettings(settings)
    if (response.success) {
      ElMessage.success('设置保存成功')
    } else {
      ElMessage.error(response.message || '保存失败')
    }
  } catch (e) {
    ElMessage.error('网络错误，请稍后重试')
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  fetchSettings()
})
</script>

<style scoped>
.settings-page {
  padding: 0;
}

.page-header {
  margin-bottom: 24px;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #191c1e;
  margin: 0;
}

.loading-state {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 300px;
}

.settings-card {
  max-width: 800px;
}

.settings-section {
  padding: 0 16px;
}

.section-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 16px;
  font-weight: 600;
  color: #191c1e;
  margin: 0 0 20px;
}

.form-footer {
  margin-top: 32px;
  padding-top: 24px;
  border-top: 1px solid #f0f0f0;
  display: flex;
  justify-content: flex-end;
}
</style>