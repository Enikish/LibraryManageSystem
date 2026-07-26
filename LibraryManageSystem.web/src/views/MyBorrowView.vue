<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { getMyBorrows, returnBook, returnBookById, type BorrowDto } from '../api/borrow'

const records = ref<BorrowDto[]>([])
const loading = ref(true)
const showReturnModal = ref(false)
const returnTitle = ref('')
const returning = ref(false)
const returnError = ref('')
const returnSuccess = ref('')
const checkedIds = ref<Set<number>>(new Set())

const borrowRecords = computed(() => records.value.filter(r => r.status === 1))
const hasSelection = computed(() => checkedIds.value.size > 0)
const selectAll = computed({
  get: () => borrowRecords.value.length > 0 && checkedIds.value.size === borrowRecords.value.length,
  set: (val: boolean) => {
    if (val) borrowRecords.value.forEach(r => checkedIds.value.add(r.id))
    else checkedIds.value.clear()
  }
})

const statusLabels: Record<number, string> = {
  1: '借阅中', 2: '已归还', 3: '已逾期'
}

async function fetchRecords() {
  loading.value = true
  try {
    const res = await getMyBorrows()
    records.value = res.data
    checkedIds.value.clear()
  } finally {
    loading.value = false
  }
}

function toggleCheck(id: number) {
  const s = checkedIds.value
  s.has(id) ? s.delete(id) : s.add(id)
}

function openReturnModal() {
  returnTitle.value = ''
  returnError.value = ''
  returnSuccess.value = ''
  showReturnModal.value = true
}

async function confirmReturn() {
  if (!returnTitle.value.trim()) {
    returnError.value = '请输入书名'
    return
  }
  returning.value = true
  returnError.value = ''
  try {
    await returnBook(returnTitle.value.trim())
    showReturnModal.value = false
    returnSuccess.value = '归还成功！'
    setTimeout(() => returnSuccess.value = '', 3000)
    await fetchRecords()
  } catch (e: any) {
    returnError.value = e.response?.data ?? '归还失败，请确认书名是否正确'
  } finally {
    returning.value = false
  }
}

async function returnSelected() {
  if (checkedIds.value.size === 0) return
  returning.value = true
  returnError.value = ''
  let done = 0
  for (const id of checkedIds.value) {
    try {
      await returnBookById(id)
      done++
    } catch { /* skip failed */ }
  }
  returnSuccess.value = `成功归还 ${done} 本`
  setTimeout(() => returnSuccess.value = '', 3000)
  await fetchRecords()
  returning.value = false
}

function formatDate(d: string) {
  return new Date(d).toLocaleDateString('zh-CN')
}

onMounted(fetchRecords)
</script>

<template>
  <div class="my-borrow">
    <div class="header">
      <h2>我的借阅记录</h2>
      <div class="header-actions">
        <button
          v-if="hasSelection"
          class="btn-return-selected"
          @click="returnSelected"
          :disabled="returning"
        >归还所选 ({{ checkedIds.size }})</button>
        <button class="btn-return" @click="openReturnModal">按书名归还</button>
      </div>
    </div>

    <p v-if="returnSuccess" class="success-msg">{{ returnSuccess }}</p>

    <div v-if="loading" class="loading">加载中...</div>

    <table v-else-if="records.length > 0" class="record-table">
      <thead>
        <tr><th style="width:40px"><input type="checkbox" v-model="selectAll" /></th><th>书名</th><th>ISBN</th><th>借出时间</th><th>应还时间</th><th>归还时间</th><th>状态</th></tr>
      </thead>
      <tbody>
        <tr v-for="r in records" :key="r.id" :class="{ 'row-borrowing': r.status === 1 }">
          <td>
            <input
              v-if="r.status === 1"
              type="checkbox"
              :checked="checkedIds.has(r.id)"
              @change="toggleCheck(r.id)"
            />
          </td>
          <td class="book-title">{{ r.bookTitle }}</td>
          <td>{{ r.isbn }}</td>
          <td>{{ formatDate(r.borrowTime) }}</td>
          <td>{{ formatDate(r.dueTime) }}</td>
          <td>{{ r.returnTime ? formatDate(r.returnTime) : '--' }}</td>
          <td>
            <span :class="['status', r.status === 1 ? 'active' : r.status === 3 ? 'overdue' : 'done']">
              {{ statusLabels[r.status] ?? r.status }}
            </span>
          </td>
        </tr>
      </tbody>
    </table>

    <div v-else class="empty">暂无借阅记录</div>

    <!-- 归还弹窗 -->
    <div v-if="showReturnModal" class="modal-overlay" @click.self="showReturnModal = false">
      <div class="modal">
        <h3>归还图书</h3>
        <p>请输入您要归还的书名</p>
        <input
          v-model="returnTitle"
          type="text"
          placeholder="请输入书名"
          class="return-input"
          @keyup.enter="confirmReturn"
        />
        <p v-if="returnError" class="error">{{ returnError }}</p>
        <div class="modal-actions">
          <button class="btn-cancel" @click="showReturnModal = false">取消</button>
          <button class="btn-confirm" @click="confirmReturn" :disabled="returning">
            {{ returning ? '归还中...' : '确认归还' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.my-bread h2 { font-size: 22px; }

.header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; }
.header h2 { font-size: 22px; }
.header-actions { display: flex; gap: 10px; }
.btn-return {
  padding: 10px 24px; border: none; border-radius: 8px;
  background: #2e7d32; color: #fff; cursor: pointer; font-size: 14px;
}
.btn-return:hover { background: #1b5e20; }
.btn-return-selected {
  padding: 10px 24px; border: none; border-radius: 8px;
  background: #e65100; color: #fff; cursor: pointer; font-size: 14px;
}
.btn-return-selected:hover { background: #bf360c; }
.btn-return-selected:disabled { opacity: .6; cursor: not-allowed; }

.success-msg {
  padding: 10px 16px; background: #e6f7e6; color: #2e7d32;
  border-radius: 8px; margin-bottom: 16px; font-size: 14px;
}

.loading, .empty { text-align: center; color: #999; padding: 60px 0; }

.record-table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 10px; overflow: hidden; }
.record-table th, .record-table td { padding: 12px 16px; text-align: left; border-bottom: 1px solid #eee; font-size: 14px; }
.record-table th { background: #f8f9fa; font-weight: 600; color: #555; }
.book-title { font-weight: 600; }

.status { padding: 4px 12px; border-radius: 10px; font-size: 13px; }
.status.active { background: #e3f2fd; color: #1565c0; }
.status.overdue { background: #fce4ec; color: #c62828; }
.status.done { background: #e8f5e9; color: #2e7d32; }

/* modal */
.modal-overlay {
  position: fixed; inset: 0; background: rgba(0,0,0,.4);
  display: flex; align-items: center; justify-content: center; z-index: 1000;
}
.modal {
  width: 420px; padding: 32px; background: #fff; border-radius: 12px;
  box-shadow: 0 8px 32px rgba(0,0,0,.15);
}
.modal h3 { font-size: 20px; margin-bottom: 12px; }
.modal p { font-size: 14px; color: #555; margin-bottom: 16px; }
.return-input {
  width: 100%; padding: 10px 14px; border: 1px solid #ddd; border-radius: 8px;
  font-size: 14px; outline: none; margin-bottom: 12px;
}
.return-input:focus { border-color: #1a73e8; }
.error { color: #e74c3c; font-size: 13px; margin-bottom: 12px; }
.modal-actions { display: flex; gap: 12px; justify-content: flex-end; }
.btn-cancel, .btn-confirm {
  padding: 10px 24px; border: none; border-radius: 8px; cursor: pointer; font-size: 14px;
}
.btn-cancel { background: #f0f2f5; color: #555; }
.btn-cancel:hover { background: #ddd; }
.btn-confirm { background: #2e7d32; color: #fff; }
.btn-confirm:hover { background: #1b5e20; }
.btn-confirm:disabled { opacity: .6; cursor: not-allowed; }
</style>
