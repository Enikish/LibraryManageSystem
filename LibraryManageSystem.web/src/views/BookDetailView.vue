<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ArrowLeft } from '@element-plus/icons-vue'
import { getBookDetail, type BookDetailDto } from '../api/books'
import { borrowBook } from '../api/borrow'

const route = useRoute()
const router = useRouter()
const book = ref<BookDetailDto | null>(null)
const loading = ref(true)
const dialogVisible = ref(false)
const selectedCopyId = ref<number | null>(null)
const borrowing = ref(false)

const statusLabels: Record<number, string> = {
  1: '可借', 2: '已借出', 3: '损坏', 4: '丢失', 5: '维修中', 6: '已售'
}

const statusTypes: Record<number, 'success' | 'warning' | 'danger' | 'info'> = {
  1: 'success', 2: 'warning', 3: 'danger', 4: 'info', 5: 'info', 6: 'info'
}

onMounted(async () => {
  try {
    const res = await getBookDetail(Number(route.params.id))
    book.value = res.data
  } finally {
    loading.value = false
  }
})

function openBorrowDialog(copyId: number) {
  selectedCopyId.value = copyId
  dialogVisible.value = true
}

async function confirmBorrow() {
  if (selectedCopyId.value === null) return
  borrowing.value = true
  try {
    await borrowBook(selectedCopyId.value)
    dialogVisible.value = false
    ElMessage.success('借阅成功！请在 14 天内归还')
    // refresh
    const res = await getBookDetail(Number(route.params.id))
    book.value = res.data
  } catch (e: any) {
    ElMessage.error(e.response?.data ?? '借阅失败')
  } finally {
    borrowing.value = false
  }
}

function dueDate() {
  const d = new Date()
  d.setDate(d.getDate() + 14)
  return d.toLocaleDateString('zh-CN')
}
</script>

<template>
  <div v-if="loading" class="loading-container">
    <el-skeleton :rows="5" animated />
  </div>

  <div v-else-if="!book" class="loading-container">
    <el-empty description="未找到图书信息" />
    <el-button @click="router.push('/books')" type="primary">返回列表</el-button>
  </div>

  <div v-else class="book-detail">
    <el-button text @click="router.push('/books')" :icon="ArrowLeft" style="margin-bottom: 16px;">
      返回列表
    </el-button>

    <el-card shadow="never" class="info-card">
      <h2 class="book-title">{{ book.title }}</h2>
      <el-descriptions :column="2" border size="small">
        <el-descriptions-item label="ISBN">{{ book.isbn }}</el-descriptions-item>
        <el-descriptions-item label="分类">
          {{ book.categoryName || '未分类' }}
        </el-descriptions-item>
      </el-descriptions>
    </el-card>

    <el-card shadow="never" class="copies-card">
      <template #header>
        <span style="font-weight: 600;">副本信息</span>
      </template>

      <el-table :data="book.copies" stripe style="width: 100%">
        <el-table-column prop="barcode" label="条码" width="160" />
        <el-table-column prop="serialNumber" label="序列号" min-width="200">
          <template #default="{ row }">
            <code class="sn">{{ row.serialNumber }}</code>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="120">
          <template #default="{ row }">
            <el-tag :type="statusTypes[row.status] ?? 'info'" size="small" effect="dark">
              {{ statusLabels[row.status] ?? row.status }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="120">
          <template #default="{ row }">
            <el-button
              v-if="row.status === 1"
              type="primary"
              size="small"
              @click="openBorrowDialog(row.id)"
            >
              借阅
            </el-button>
            <span v-else style="color: #c0c4cc; font-size: 13px;">--</span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 借阅确认对话框 -->
    <el-dialog
      v-model="dialogVisible"
      title="确认借阅"
      width="420px"
      :close-on-click-modal="false"
    >
      <p>您即将借阅 <strong>{{ book?.title }}</strong></p>
      <el-descriptions :column="1" border size="small" class="dialog-info">
        <el-descriptions-item label="借出时间">{{ new Date().toLocaleDateString('zh-CN') }}</el-descriptions-item>
        <el-descriptions-item label="应还时间">{{ dueDate() }}</el-descriptions-item>
        <el-descriptions-item label="借阅期限">14 天</el-descriptions-item>
      </el-descriptions>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="borrowing" @click="confirmBorrow">
          {{ borrowing ? '借阅中...' : '确认借阅' }}
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.loading-container {
  text-align: center;
  padding: 80px 0;
}

.info-card {
  margin-bottom: 20px;
}

.book-title {
  font-size: 22px;
  margin-bottom: 16px;
  color: #303133;
}

.copies-card :deep(.el-card__body) {
  padding: 0;
}

.sn {
  font-family: 'Courier New', Courier, monospace;
  font-size: 13px;
  background: #f5f7fa;
  padding: 2px 6px;
  border-radius: 4px;
}

.dialog-info {
  margin-top: 12px;
}
</style>
