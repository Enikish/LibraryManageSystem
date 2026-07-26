<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth'

const router = useRouter()
const userName = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function handleLogin() {
  if (!userName.value || !password.value) {
    error.value = '请输入用户名和密码'
    return
  }
  loading.value = true
  error.value = ''
  try {
    const res = await login({ userName: userName.value, password: password.value })
    localStorage.setItem('token', res.data.token)
    router.push('/dashboard')
  } catch {
    error.value = '用户名或密码错误'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-card">
      <h1>📚 图书借阅系统</h1>
      <p class="subtitle">请登录您的账号</p>
      <form @submit.prevent="handleLogin">
        <div class="field">
          <label>用户名</label>
          <input v-model="userName" type="text" placeholder="请输入用户名" autocomplete="username" />
        </div>
        <div class="field">
          <label>密码</label>
          <input v-model="password" type="password" placeholder="请输入密码" autocomplete="current-password" />
        </div>
        <p v-if="error" class="error">{{ error }}</p>
        <button type="submit" class="btn-primary" :disabled="loading">
          {{ loading ? '登录中...' : '登 录' }}
        </button>
      </form>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 100vh; display: flex; align-items: center; justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}
.login-card {
  width: 400px; padding: 40px; background: #fff; border-radius: 12px; box-shadow: 0 8px 32px rgba(0,0,0,.15);
}
.login-card h1 { text-align: center; font-size: 24px; margin-bottom: 8px; }
.subtitle { text-align: center; color: #999; font-size: 14px; margin-bottom: 32px; }
.field { margin-bottom: 20px; }
.field label { display: block; margin-bottom: 6px; font-size: 14px; color: #555; }
.field input {
  width: 100%; padding: 10px 14px; border: 1px solid #ddd; border-radius: 8px;
  font-size: 14px; outline: none; transition: .2s;
}
.field input:focus { border-color: #1a73e8; box-shadow: 0 0 0 3px rgba(26,115,232,.12); }
.error { color: #e74c3c; font-size: 13px; margin-bottom: 16px; }
.btn-primary {
  width: 100%; padding: 12px; border: none; border-radius: 8px;
  background: #1a73e8; color: #fff; font-size: 16px; cursor: pointer; transition: .2s;
}
.btn-primary:hover { background: #1557b0; }
.btn-primary:disabled { opacity: .6; cursor: not-allowed; }
</style>
