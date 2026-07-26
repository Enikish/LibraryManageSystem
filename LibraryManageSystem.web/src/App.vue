<script setup lang="ts">
import { useRouter, useRoute } from 'vue-router'

const router = useRouter()
const route = useRoute()

const isLoginPage = () => route.name === 'Login'

function logout() {
  localStorage.removeItem('token')
  router.push('/login')
}
</script>

<template>
  <div class="app">
    <nav v-if="!isLoginPage()" class="navbar">
      <div class="nav-brand" @click="router.push('/dashboard')">📚 图书借阅系统</div>
      <div class="nav-links">
        <router-link to="/dashboard">仪表盘</router-link>
        <router-link to="/books">图书列表</router-link>
        <router-link to="/borrow/my">我的借阅</router-link>
        <button class="btn-logout" @click="logout">退出登录</button>
      </div>
    </nav>
    <main class="main-content">
      <router-view />
    </main>
  </div>
</template>

<style scoped>
.app { min-height: 100vh; background: #f0f2f5; }

.navbar {
  display: flex; align-items: center; justify-content: space-between;
  padding: 0 24px; height: 56px; background: #fff;
  box-shadow: 0 1px 4px rgba(0,0,0,.08);
}
.nav-brand { font-size: 18px; font-weight: 700; color: #1a73e8; cursor: pointer; }
.nav-links { display: flex; align-items: center; gap: 16px; }
.nav-links a {
  text-decoration: none; color: #555; font-size: 14px;
  padding: 6px 12px; border-radius: 6px; transition: .2s;
}
.nav-links a:hover, .nav-links a.router-link-active { background: #e8f0fe; color: #1a73e8; }
.btn-logout {
  padding: 6px 16px; border: 1px solid #ddd; border-radius: 6px;
  background: #fff; color: #666; cursor: pointer; font-size: 13px;
}
.btn-logout:hover { border-color: #e74c3c; color: #e74c3c; }

.main-content { max-width: 1200px; margin: 0 auto; padding: 24px; }
</style>
