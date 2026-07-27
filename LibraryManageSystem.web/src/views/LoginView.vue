<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth'

const router = useRouter()
const form = ref({ userName: '', password: '' })
const loading = ref(false)

async function handleLogin() {
  if (!form.value.userName || !form.value.password) {
    ElMessage.warning('请输入用户名和密码')
    return
  }
  loading.value = true
  try {
    const res = await login(form.value)
    localStorage.setItem('token', res.data.token)
    ElMessage.success('登录成功')
    router.push('/dashboard')
  } catch {
    ElMessage.error('用户名或密码错误')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <el-card class="login-card" shadow="always">
      <template #header>
        <div class="login-header">
          <h1>📚 图书借阅系统</h1>
          <p class="subtitle">请登录您的账号</p>
        </div>
      </template>

      <el-form
        :model="form"
        label-position="top"
        @submit.prevent="handleLogin"
        size="large"
      >
        <el-form-item label="用户名">
          <el-input
            v-model="form.userName"
            placeholder="请输入用户名"
            autocomplete="username"
            prefix-icon="User"
          />
        </el-form-item>

        <el-form-item label="密码">
          <el-input
            v-model="form.password"
            type="password"
            placeholder="请输入密码"
            autocomplete="current-password"
            prefix-icon="Lock"
            show-password
          />
        </el-form-item>

        <el-form-item>
          <el-button
            type="primary"
            size="large"
            :loading="loading"
            native-type="submit"
            class="login-btn"
          >
            {{ loading ? '登录中...' : '登 录' }}
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.login-card {
  width: 420px;
}

.login-header {
  text-align: center;
}

.login-header h1 {
  font-size: 24px;
  margin-bottom: 4px;
}

.subtitle {
  color: #999;
  font-size: 14px;
  margin: 0;
}

.login-btn {
  width: 100%;
}
</style>
