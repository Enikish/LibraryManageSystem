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
    <h2 class="page-title">仪表盘</h2>

    <el-skeleton :loading="loading" animated :count="3" class="skeleton-group">
      <template #template>
        <el-skeleton-item variant="rect" class="skeleton-card" />
      </template>

      <template #default>
        <div class="stat-cards">
          <el-card shadow="hover" class="stat-card card-blue">
            <div class="stat-inner">
              <div class="stat-icon">
                <el-icon :size="32"><Collection /></el-icon>
              </div>
              <div class="stat-body">
                <div class="stat-num">{{ data.borrowingCount }}</div>
                <div class="stat-label">当前借阅</div>
              </div>
            </div>
          </el-card>

          <el-card shadow="hover" class="stat-card card-red">
            <div class="stat-inner">
              <div class="stat-icon">
                <el-icon :size="32"><WarningFilled /></el-icon>
              </div>
              <div class="stat-body">
                <div class="stat-num">{{ data.overdueCount }}</div>
                <div class="stat-label">已逾期</div>
              </div>
            </div>
          </el-card>

          <el-card shadow="hover" class="stat-card card-green">
            <div class="stat-inner">
              <div class="stat-icon">
                <el-icon :size="32"><CircleCheckFilled /></el-icon>
              </div>
              <div class="stat-body">
                <div class="stat-num">{{ data.availableCopyCount }}</div>
                <div class="stat-label">可借副本</div>
              </div>
            </div>
          </el-card>
        </div>
      </template>
    </el-skeleton>
  </div>
</template>

<style scoped>
.page-title {
  font-size: 22px;
  margin-bottom: 24px;
}

.skeleton-group {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
}

.skeleton-card {
  height: 120px;
  border-radius: 8px;
}

.stat-cards {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
}

.stat-card {
  border: none;
}

.stat-card :deep(.el-card__body) {
  padding: 0;
}

.stat-inner {
  display: flex;
  align-items: center;
  padding: 28px 24px;
  color: #fff;
  border-radius: 8px;
}

.card-blue .stat-inner {
  background: linear-gradient(135deg, #667eea, #764ba2);
}

.card-red .stat-inner {
  background: linear-gradient(135deg, #f093fb, #f5576c);
}

.card-green .stat-inner {
  background: linear-gradient(135deg, #4facfe, #00f2fe);
}

.stat-icon {
  margin-right: 20px;
  opacity: 0.9;
}

.stat-body {
  flex: 1;
}

.stat-num {
  font-size: 42px;
  font-weight: 700;
  line-height: 1;
  margin-bottom: 6px;
}

.stat-label {
  font-size: 15px;
  opacity: 0.9;
}
</style>
