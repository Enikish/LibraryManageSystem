<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getDashboard, type DashboardDto } from '../api/borrow'

const data = ref<DashboardDto>({ borrowingCount: 0, overdueCount: 0, availableCopyCount: 0 })
const loading = ref(true)

onMounted(async () => {
  try {
    const res = await getDashboard()
    data.value = res.data
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="dashboard">
    <h2>仪表盘</h2>
    <div v-if="loading" class="loading">加载中...</div>
    <div v-else class="cards">
      <div class="card card-blue">
        <div class="card-num">{{ data.borrowingCount }}</div>
        <div class="card-label">当前借阅</div>
      </div>
      <div class="card card-red">
        <div class="card-num">{{ data.overdueCount }}</div>
        <div class="card-label">已逾期</div>
      </div>
      <div class="card card-green">
        <div class="card-num">{{ data.availableCopyCount }}</div>
        <div class="card-label">可借副本</div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.dashboard { padding-top: 8px; }
.dashboard h2 { font-size: 22px; margin-bottom: 24px; }
.loading { text-align: center; color: #999; padding: 60px 0; }
.cards { display: grid; grid-template-columns: repeat(3, 1fr); gap: 20px; }
.card {
  padding: 32px 24px; border-radius: 12px; color: #fff; text-align: center;
}
.card-blue { background: linear-gradient(135deg, #667eea, #764ba2); }
.card-red  { background: linear-gradient(135deg, #f093fb, #f5576c); }
.card-green { background: linear-gradient(135deg, #4facfe, #00f2fe); }
.card-num { font-size: 48px; font-weight: 700; margin-bottom: 8px; }
.card-label { font-size: 16px; opacity: .9; }
</style>
