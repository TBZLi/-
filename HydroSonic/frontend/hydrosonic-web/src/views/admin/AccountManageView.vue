<template>
  <div class="accounts-page">
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">账户管理</h1>
        <p class="page-subtitle">共 {{ total }} 个用户</p>
      </div>
      <el-button type="primary" @click="openCreateDialog">新增用户</el-button>
    </div>

    <div v-if="loading" class="loading-state">
      <p>加载中...</p>
    </div>

    <div v-else-if="error" class="error-state">
      <p>{{ error }}</p>
    </div>

    <div v-else>
      <el-table :data="accounts" stripe class="accounts-table">
        <el-table-column prop="username" label="用户名" width="180">
          <template #default="{ row }">
            <span class="username-text">{{ row.username }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="role" label="角色" width="120">
          <template #default="{ row }">
            <el-tag :type="row.role === 'Admin' ? 'danger' : 'primary'">
              {{ row.role }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="balance" label="余额" width="150">
          <template #default="{ row }">
            <span class="balance-text">¥{{ row.balance.toFixed(2) }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="120">
          <template #default="{ row }">
            <el-switch
              v-model="row.status"
              :active-value="'Active'"
              :inactive-value="'Disabled'"
              @change="handleStatusChange(row)"
            />
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间" width="180">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template #default="{ row }">
            <el-button size="small" @click="openEditDialog(row)">编辑</el-button>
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
          @size-change="fetchAccounts"
          @current-change="fetchAccounts"
        />
      </div>
    </div>

    <el-dialog
      v-model="editDialogVisible"
      title="编辑余额"
      width="400px"
      :close-on-click-modal="false"
    >
      <el-form label-width="80px">
        <el-form-item label="余额">
          <el-input-number
            v-model="editingBalance"
            :min="0"
            :precision="2"
            :step="10"
            style="width: 100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="editDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleUpdateBalance" :loading="updating">确定</el-button>
      </template>
    </el-dialog>

    <el-dialog
      v-model="createDialogVisible"
      title="新增用户"
      width="400px"
      :close-on-click-modal="false"
    >
      <el-form label-width="80px">
        <el-form-item label="用户名">
          <el-input v-model="createForm.username" placeholder="请输入用户名" />
        </el-form-item>
        <el-form-item label="密码">
          <el-input v-model="createForm.password" type="password" placeholder="请输入密码" />
        </el-form-item>
        <el-form-item label="角色">
          <el-select v-model="createForm.role" placeholder="请选择角色" style="width: 100%">
            <el-option label="Admin" value="Admin" />
            <el-option label="User" value="User" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleCreateAccount" :loading="creating">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import {
  getAccounts,
  updateAccountStatus,
  updateAccountBalance,
  createAccount,
  type Account
} from '../../api/admin'

const loading = ref(true)
const error = ref('')
const accounts = ref<Account[]>([])
const total = ref(0)
const currentPage = ref(1)
const pageSize = ref(10)
const search = ref('')
const editDialogVisible = ref(false)
const editingAccount = ref<Account | null>(null)
const editingBalance = ref(0)
const updating = ref(false)
const createDialogVisible = ref(false)
const createForm = reactive({
  username: '',
  password: '',
  role: 'User' as 'Admin' | 'User'
})
const creating = ref(false)

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  return `${year}-${month}-${day} ${hours}:${minutes}`
}

const fetchAccounts = async () => {
  loading.value = true
  error.value = ''
  try {
    const response = await getAccounts({
      search: search.value,
      page: currentPage.value,
      pageSize: pageSize.value
    })
    if (response.success) {
      accounts.value = response.data.list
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

const handleStatusChange = async (account: Account) => {
  try {
    const response = await updateAccountStatus(account.id, account.status)
    if (response.success) {
      ElMessage.success('状态更新成功')
    } else {
      ElMessage.error(response.message || '状态更新失败')
      fetchAccounts()
    }
  } catch (e) {
    ElMessage.error('网络错误，请稍后重试')
    fetchAccounts()
  }
}

const openEditDialog = (account: Account) => {
  editingAccount.value = account
  editingBalance.value = account.balance
  editDialogVisible.value = true
}

const handleUpdateBalance = async () => {
  if (!editingAccount.value) return
  updating.value = true
  try {
    const response = await updateAccountBalance(editingAccount.value.id, editingBalance.value)
    if (response.success) {
      ElMessage.success('余额更新成功')
      editDialogVisible.value = false
      fetchAccounts()
    } else {
      ElMessage.error(response.message || '余额更新失败')
    }
  } catch (e) {
    ElMessage.error('网络错误，请稍后重试')
  } finally {
    updating.value = false
  }
}

const openCreateDialog = () => {
  createForm.username = ''
  createForm.password = ''
  createForm.role = 'User'
  createDialogVisible.value = true
}

const handleCreateAccount = async () => {
  if (!createForm.username || !createForm.password) {
    ElMessage.warning('请填写完整信息')
    return
  }
  creating.value = true
  try {
    const response = await createAccount(createForm)
    if (response.success) {
      ElMessage.success('用户创建成功')
      createDialogVisible.value = false
      fetchAccounts()
    } else {
      ElMessage.error(response.message || '用户创建失败')
    }
  } catch (e: any) {
    if (e.response && e.response.data && e.response.data.message) {
      ElMessage.error(e.response.data.message)
    } else {
      ElMessage.error('网络错误，请稍后重试')
    }
  } finally {
    creating.value = false
  }
}

onMounted(() => {
  fetchAccounts()
})
</script>

<style scoped>
.accounts-page {
  padding: 0;
}

.page-header {
  margin-bottom: 24px;
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
}

.header-left {
  flex: 1;
}

.page-title {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-size: 28px;
  font-weight: 700;
  color: #191c1e;
  margin: 0 0 8px;
}

.page-subtitle {
  font-family: 'Manrope', sans-serif;
  font-size: 14px;
  color: #6f7882;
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

.accounts-table {
  background-color: #ffffff;
  border-radius: 12px;
  overflow: hidden;
}

.username-text {
  font-weight: 600;
  color: #191c1e;
}

.balance-text {
  font-family: 'Plus Jakarta Sans', sans-serif;
  font-weight: 600;
  color: #191c1e;
}

.pagination-wrapper {
  display: flex;
  justify-content: flex-end;
  margin-top: 24px;
}
</style>
