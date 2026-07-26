<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getBookDetail, type BookDetailDto } from '../api/books'
import { borrowBook } from '../api/borrow'

const route = useRoute()
const router = useRouter()
const book = ref<BookDetailDto | null>(null)
const loading = ref(true)
const showModal = ref(false)
const selectedCopyId = ref<number | null>(null)
const borrowing = ref(false)
const modalError = ref('')

const statusLabels: Record<number, string> = {
  1: '可借', 2: '已借出', 3: '损坏', 4: '丢失', 5: '维修中', 6: '已售'
}

onMounted(async () => {
  try {
    const res = await getBookDetail(Number(route.params.id))
    book.value = res.data
  } finally {
    loading.value = false
  }
})

function openBorrowModal(copyId: number) {
  selectedCopyId.value = copyId
  modalError.value = ''
  showModal.value = true
}

async function confirmBorrow() {
  if (selectedCopyId.value === null) return
  borrowing.value = true
  modalError.value = ''
  try {
    await borrowBook(selectedCopyId.value)
    showModal.value = false
    // refresh
    const res = await getBookDetail(Number(route.params.id))
    book.value = res.data
  } catch (e: any) {
    modalError.value = e.response?.data ?? '借阅失败'
  } finally {
    borrowing.value = false
  }
}

function computedDueTime() {
  const d = new Date()
  d.setDate(d.getDate() + 14)
  return d.toLocaleDateString('zh-CN')
}
</script>

<template>
  <div class="book-detail" v-if="!loading && book">
    <button class="btn-back" @click="router.push('/books')">← 返回列表</button>
    <h2>{{ book.title }}</h2>
    <div class="meta">
      <span>ISBN: {{ book.isbn }}</span>
      <span v-if="book.categoryName">分类: {{ book.categoryName }}</span>
    </div>

    <h3 style="margin: 24px 0 12px;">副本信息</h3>
    <table class="copy-table">
      <thead>
        <tr><th>条码</th><th>序列号</th><th>状态</th><th>操作</th></tr>
      </thead>
      <tbody>
        <tr v-for="copy in book.copies" :key="copy.id">
          <td>{{ copy.barcode }}</td>
          <td class="sn">{{ copy.serialNumber }}</td>
          <td>
            <span :class="['status', copy.status === 1 ? 'available' : 'unavailable']">
              {{ statusLabels[copy.status] ?? copy.status }}
            </span>
          </td>
          <td>
            <button
              v-if="copy.status === 1"
              class="btn-borrow"
              @click="openBorrowModal(copy.id)"
            >借阅</button>
            <span v-else class="hint">--</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
  <div v-else-if="loading" class="loading">加载中...</div>

  <!-- 借阅确认弹窗 -->
  <div v-if="showModal" class="modal-overlay" @click.self="showModal = false">
    <div class="modal">
      <h3>确认借阅</h3>
      <p>您即将借阅 <strong>{{ book?.title }}</strong></p>
      <div class="modal-info">
        <div class="info-row"><span>借出时间:</span><span>{{ new Date().toLocaleDateString('zh-CN') }}</span></div>
        <div class="info-row"><span>应还时间:</span><span>{{ computedDueTime() }}</span></div>
        <div class="info-row"><span>借阅期限:</span><span>14 天</span></div>
      </div>
      <p v-if="modalError" class="error">{{ modalError }}</p>
      <div class="modal-actions">
        <button class="btn-cancel" @click="showModal = false">取消</button>
        <button class="btn-confirm" @click="confirmBorrow" :disabled="borrowing">
          {{ borrowing ? '借阅中...' : '确认借阅' }}
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.btn-back {
  padding: 6px 16px; border: 1px solid #ddd; border-radius: 6px;
  background: #fff; cursor: pointer; font-size: 14px; margin-bottom: 16px;
}
.btn-back:hover { border-color: #1a73e8; color: #1a73e8; }

.book-detail h2 { font-size: 24px; margin-bottom: 12px; }
.meta { display: flex; gap: 20px; color: #888; font-size: 14px; margin-bottom: 8px; }

.copy-table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 10px; overflow: hidden; }
.copy-table th, .copy-table td { padding: 12px 16px; text-align: left; border-bottom: 1px solid #eee; }
.copy-table th { background: #f8f9fa; font-weight: 600; font-size: 14px; color: #555; }
.sn { font-family: monospace; font-size: 13px; color: #888; }

.status { padding: 4px 12px; border-radius: 10px; font-size: 13px; }
.status.available { background: #e6f7e6; color: #2e7d32; }
.status.unavailable { background: #fff3e0; color: #e65100; }

.btn-borrow {
  padding: 5px 16px; border: none; border-radius: 6px;
  background: #1a73e8; color: #fff; cursor: pointer; font-size: 13px;
}
.btn-borrow:hover { background: #1557b0; }
.hint { color: #ccc; }

.loading { text-align: center; color: #999; padding: 80px 0; }

/* modal */
.modal-overlay {
  position: fixed; inset: 0; background: rgba(0,0,0,.4);
  display: flex; align-items: center; justify-content: center; z-index: 1000;
}
.modal {
  width: 420px; padding: 32px; background: #fff; border-radius: 12px; box-shadow: 0 8px 32px rgba(0,0,0,.15);
}
.modal h3 { font-size: 20px; margin-bottom: 16px; }
.modal p { font-size: 14px; color: #555; margin-bottom: 16px; }
.modal-info {
  background: #f8f9fa; border-radius: 8px; padding: 16px; margin-bottom: 16px;
}
.info-row { display: flex; justify-content: space-between; padding: 6px 0; font-size: 14px; }
.info-row span:first-child { color: #888; }
.error { color: #e74c3c; font-size: 13px; }
.modal-actions { display: flex; gap: 12px; justify-content: flex-end; }
.btn-cancel, .btn-confirm {
  padding: 10px 24px; border: none; border-radius: 8px; cursor: pointer; font-size: 14px;
}
.btn-cancel { background: #f0f2f5; color: #555; }
.btn-cancel:hover { background: #ddd; }
.btn-confirm { background: #1a73e8; color: #fff; }
.btn-confirm:hover { background: #1557b0; }
.btn-confirm:disabled { opacity: .6; cursor: not-allowed; }
</style>
