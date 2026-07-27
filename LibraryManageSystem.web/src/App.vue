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
  <div class="app-container">
    <!-- 登录页不显示导航栏 -->
    <template v-if="!isLoginPage()">
      <el-header class="app-header">
        <div class="header-left">
          <div class="brand" @click="router.push('/dashboard')">📚 图书借阅系统</div>
        </div>
        <div class="header-center">
          <el-menu
            :default-active="route.path"
            mode="horizontal"
            :ellipsis="false"
            router
            class="nav-menu"
          >
            <el-menu-item index="/dashboard">仪表盘</el-menu-item>
            <el-menu-item index="/books">图书列表</el-menu-item>
            <el-menu-item index="/borrow/my">我的借阅</el-menu-item>
          </el-menu>
        </div>
        <div class="header-right">
          <el-button type="danger" plain size="small" @click="logout">退出登录</el-button>
        </div>
      </el-header>
    </template>

    <el-main class="app-main">
      <router-view />
    </el-main>
  </div>
</template>

<style scoped>
.app-container {
  min-height: 100vh;
  background: #f5f7fa;
}

.app-header {
  display: flex;
  align-items: center;
  padding: 0 24px;
  background: #fff;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.08);
  height: 56px;
}

.header-left {
  flex-shrink: 0;
}

.brand {
  font-size: 18px;
  font-weight: 700;
  color: #409eff;
  cursor: pointer;
  white-space: nowrap;
}

.header-center {
  flex: 1;
  display: flex;
  justify-content: center;
  margin: 0 24px;
}

.nav-menu {
  border-bottom: none !important;
}

.header-right {
  flex-shrink: 0;
}

.app-main {
  max-width: 1200px;
  margin: 0 auto;
  padding: 24px;
  width: 100%;
}
</style>
