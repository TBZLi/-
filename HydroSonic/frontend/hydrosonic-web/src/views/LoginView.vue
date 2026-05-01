<template>
  <div class="login-container">
    <div class="login-card">
      <div class="logo-section">
        <h1 class="title">声域友</h1>
        <p class="subtitle">HydroSonic</p>
      </div>
      
      <el-form ref="loginForm" :model="form" class="login-form" @submit.prevent="handleLogin">
        <el-form-item prop="username" label="用户名">
          <el-input 
            v-model="form.username" 
            placeholder="请输入用户名"
            prefix-icon="User"
            size="large"
          />
        </el-form-item>
        
        <el-form-item prop="password" label="密码">
          <el-input 
            v-model="form.password" 
            type="password" 
            placeholder="请输入密码"
            prefix-icon="Lock"
            size="large"
          />
        </el-form-item>
        
        <el-form-item>
          <el-button 
            type="primary" 
            size="large" 
            class="login-btn"
            @click="handleLogin"
            :loading="loading"
          >
            登录
          </el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import { login } from '../api/auth'

const router = useRouter()
const loading = ref(false)

const form = reactive({
  username: '',
  password: ''
})

const handleLogin = async () => {
  if (!form.username || !form.password) {
    ElMessage.warning('请输入用户名和密码')
    return
  }
  
  loading.value = true
  
  try {
    const response = await login(form.username, form.password)
    
    if (response.success) {
      localStorage.setItem('token', response.data.token)
      localStorage.setItem('username', response.data.username)
      localStorage.setItem('role', response.data.role)
    }
    
    ElMessage.success('登录成功')
    if (response.data.role === 'Admin') {
      router.push('/admin/dashboard')
    } else {
      router.push('/explore')
    }
  } catch (error) {
    ElMessage.error('用户名或密码错误')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #f7f9fb;
  position: relative;
  overflow: hidden;
}

.login-container::before,
.login-container::after {
  content: '';
  position: absolute;
  border-radius: 50%;
  pointer-events: none;
}

.login-container::before {
  top: -10%;
  left: -5%;
  width: 800px;
  height: 800px;
  background-color: rgba(205, 229, 255, 0.4);
  filter: blur(120px);
}

.login-container::after {
  bottom: -10%;
  right: -5%;
  width: 600px;
  height: 600px;
  background-color: rgba(214, 227, 255, 0.5);
  filter: blur(150px);
}

.login-card {
  width: 100%;
  max-width: 480px;
  padding: 40px;
  margin: 0 24px;
  background-color: #ffffff;
  border-radius: 2rem;
  box-shadow: 0 32px 64px rgba(25, 28, 30, 0.06);
  position: relative;
  z-index: 10;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.logo-section {
  text-align: center;
  margin-bottom: 40px;
  width: 100%;
}

.title {
  font-size: 36px;
  font-weight: 700;
  color: #006399;
  margin: 0;
  font-family: 'Plus Jakarta Sans', sans-serif;
}

.subtitle {
  font-size: 14px;
  color: #6f7882;
  margin-top: 8px;
  font-family: 'Manrope', sans-serif;
  font-weight: 600;
  letter-spacing: 0.15em;
  text-transform: uppercase;
}

.login-form {
  width: 100%;
}

.login-btn {
  width: 100%;
  margin-top: 16px;
}

:deep(.el-form-item) {
  margin-bottom: 24px;
}

:deep(.el-form-item__label) {
  display: none;
}

:deep(.el-input__wrapper) {
  padding-left: 48px;
}

:deep(.el-input__inner) {
  padding: 0;
}
</style>