<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { getMyBorrows, returnBook, returnBookById, type BorrowDto } from '../api/borrow'

const records = ref<BorrowDto[]>([])
const loading = ref(true)
const dialogVisible = ref(false)
const returnTitle = ref('')
const returning = ref(false)

const checkedIds = ref<number[]>([])

const hasSelection = computed(() => checkedIds.value.length > 0)

const statusLabels: Record<number, string> = {
  1: '借阅中', 2: '已归还', 3: '已逾期'
}

const statusTypes: Record<number, 'primary' | 'success' | 'danger'> = {
  1: 'primary', 2: 'success', 3: 'danger'
}

async function fetchRecords() {
  loading.value = true
  try {
    const res = await getMyBorrows()
    records.value = res.data
    checkedIds.value = []
  } finally {
    loading.value = false
  }
}

function openReturnDialog() {
  returnTitle.value = ''
  dialogVisible.value = true
}

async function confirmReturnByTitle() {
  if (!returnTitle.value.trim()) {
    ElMessage.warning('请输入书名')
    return
  }
  returning.value = true
  try {
    await returnBook(returnTitle.value.trim())
    dialogVisible.value = false
    ElMessage.success('归还成功！')
    await fetchRecords()
  } catch (e: any) {
    ElMessage.error(e.response?.data ?? '归还失败，请确认书名是否正确')
  } finally {
    returning.value = false
  }
}

async function returnSelected() {
  if (checkedIds.value.length === 0) return
  returning.value = true
  let done = 0
  for (const id of checkedIds.value) {
    try {
      await returnBookById(id)
      done++
    } catch { /* skip failed */ }
  }
  ElMessage.success(`成功归还 ${done} 本`)
  await fetchRecords()
  returning.value = false
}

function formatDate(d: string) {
  return new Date(d).toLocaleDateString('zh-CN')
}

function handleSelectionChange(val: BorrowDto[]) {
  checkedIds.value = val.filter(r => r.status === 1).map(r => r.id)
}

onMounted(fetchRecords)
</script>

<template>
  <div class="my-borrow">
    <div class="page-header">
      <h2 class="page-title">我的借阅记录</h2>
      <div class="header-actions">
        <el-button
          v-if="hasSelection"
          type="warning"
          :loading="returning"
          @click="returnSelected"
        >
          归还所选 ({{ checkedIds.length }})
        </el-button>
        <el-button type="success" @click="openReturnDialog">
          <template #icon><Search /></template>
          按书名归还
        </el-button>
      </div>
    </div>

    <el-skeleton v-if="loading" :loading animated :rows="6" />

    <template v-else>
      <el-table
        v-if="records.length > 0"
        :data="records"
        stripe
        style="width: 100%"
        @selection-change="handleSelectionChange"
        :row-class-name="({ row }) => row.status === 3 ? 'row-overdue' : ''"
      >
        <el-table-column type="selection" width="45" :selectable="(r: BorrowDto) => r.status === 1" />
        <el-table-column prop="bookTitle" label="书名" min-width="160">
          <template #default="{ row }">
            <span class="book-title">{{ row.bookTitle }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="isbn" label="ISBN" width="140" />
        <el-table-column label="借出时间" width="120">
          <template #default="{ row }">{{ formatDate(row.borrowTime) }}</template>
        </el-table-column>
        <el-table-column label="应还时间" width="120">
          <template #default="{ row }">{{ formatDate(row.dueTime) }}</template>
        </el-table-column>
        <el-table-column label="归还时间" width="120">
          <template #default="{ row }">{{ row.returnTime ? formatDate(row.returnTime) : '--' }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="statusTypes[row.status] ?? 'info'" size="small" effect="dark">
              {{ statusLabels[row.status] ?? row.status }}
            </el-tag>
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-else description="暂无借阅记录" />
    </template>

    <!-- 按书名归还对话框 -->
    <el-dialog
      v-model="dialogVisible"
      title="归还图书"
      width="420px"
      :close-on-click-modal="false"
    >
      <p style="margin-bottom: 12px; color: #666;">请输入您要归还的书名</p>
      <el-input
        v-model="returnTitle"
        placeholder="请输入书名"
        clearable
        @keyup.enter="confirmReturnByTitle"
      />
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="returning" @click="confirmReturnByTitle">
          {{ returning ? '归还中...' : '确认归还' }}
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-title {
  font-size: 22px;
  margin: 0;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.book-title {
  font-weight: 600;
}

:deep(.row-overdue) {
  background-color: #fef0f0 !important;
}
</style>
