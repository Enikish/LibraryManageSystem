<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { Search, Loading } from '@element-plus/icons-vue'
import { getBooks, type BookDto } from '../api/books'

const router = useRouter()

const books = ref<BookDto[]>([])
const loading = ref(true)        // 首次加载
const loadingMore = ref(false)   // 加载更多
const page = ref(1)
const pageSize = 40
const totalCount = ref(0)
const searchTitle = ref('')
const searchIsbn = ref('')

const allLoaded = computed(() => books.value.length >= totalCount.value && totalCount.value > 0)
const loadedText = computed(() => `已加载 ${books.value.length} / ${totalCount.value} 本`)

let observer: IntersectionObserver | null = null
const sentinelRef = ref<HTMLElement | null>(null)

async function fetchBooks(reset = false) {
  if (reset) {
    page.value = 1
    books.value = []
    loading.value = true
  } else {
    loadingMore.value = true
  }

  try {
    const params: Record<string, any> = {
      page: page.value,
      pageSize,
    }
    if (searchTitle.value.trim()) params.title = searchTitle.value.trim()
    if (searchIsbn.value.trim()) params.isbn = searchIsbn.value.trim()

    const res = await getBooks(params)
    const data = res.data

    if (reset) {
      books.value = data.items
    } else {
      books.value.push(...data.items)
    }
    totalCount.value = data.totalCount
  } finally {
    loading.value = false
    loadingMore.value = false
  }
}

async function loadMore() {
  if (loadingMore.value || allLoaded.value) return
  page.value++
  await fetchBooks(false)
}

function goDetail(id: number) {
  router.push(`/books/${id}`)
}

function doSearch() {
  fetchBooks(true)
}

// IntersectionObserver 监听底部哨兵元素
onMounted(() => {
  observer = new IntersectionObserver(
    (entries) => {
      if (entries[0].isIntersecting) {
        loadMore()
      }
    },
    { rootMargin: '200px' }
  )

  fetchBooks(true).then(() => {
    nextTick(() => {
      if (sentinelRef.value) {
        observer!.observe(sentinelRef.value)
      }
    })
  })
})

onUnmounted(() => {
  observer?.disconnect()
})
</script>

<template>
  <div class="book-list">
    <h2 class="page-title">图书列表</h2>

    <el-card shadow="never" class="search-card">
      <el-form :inline="true" @submit.prevent="doSearch">
        <el-form-item>
          <el-input
            v-model="searchTitle"
            placeholder="书名搜索..."
            clearable
            prefix-icon="Search"
            @keyup.enter="doSearch"
          />
        </el-form-item>
        <el-form-item>
          <el-input
            v-model="searchIsbn"
            placeholder="ISBN 搜索..."
            clearable
            prefix-icon="Barcode"
            @keyup.enter="doSearch"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="doSearch" :icon="Search">搜索</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 首次加载骨架屏 -->
    <el-skeleton v-if="loading" animated :count="6" class="book-skeleton">
      <template #template>
        <div style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px;">
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
        </div>
      </template>
    </el-skeleton>

    <template v-else>
      <!-- 加载计数 -->
      <p v-if="books.length > 0" class="load-info">{{ loadedText }}</p>

      <!-- 图书卡片网格 -->
      <div v-if="books.length > 0" class="book-grid">
        <el-card
          v-for="book in books"
          :key="book.id"
          shadow="hover"
          class="book-card"
          @click="goDetail(book.id)"
        >
          <div class="book-title">{{ book.title }}</div>
          <div class="book-meta">
            <el-tag size="small" type="info" effect="plain">
              ISBN: {{ book.isbn }}
            </el-tag>
            <el-tag v-if="book.categoryName" size="small" type="primary" effect="plain">
              {{ book.categoryName }}
            </el-tag>
          </div>
        </el-card>
      </div>

      <!-- 空状态 -->
      <el-empty v-else description="未找到匹配的图书" />

      <!-- 加载更多指示器 -->
      <div v-if="books.length > 0" class="load-more">
        <el-icon v-if="loadingMore" class="is-loading" :size="20">
          <Loading />
        </el-icon>
        <span v-if="loadingMore" class="load-more-text">加载中...</span>
        <span v-else-if="!allLoaded" class="load-more-text">向下滚动加载更多</span>
        <span v-else class="load-more-text done">已全部加载</span>
      </div>

      <!-- IntersectionObserver 哨兵元素 -->
      <div ref="sentinelRef" class="sentinel" />
    </template>
  </div>
</template>

<style scoped>
.page-title {
  font-size: 22px;
  margin-bottom: 20px;
}

.search-card {
  margin-bottom: 24px;
}

.load-info {
  font-size: 13px;
  color: #909399;
  margin-bottom: 12px;
}

.book-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 16px;
}

.book-card {
  cursor: pointer;
  transition: transform 0.2s;
}

.book-card:hover {
  transform: translateY(-2px);
}

.book-title {
  font-size: 16px;
  font-weight: 600;
  margin-bottom: 14px;
  color: #303133;
}

.book-meta {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.load-more {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px 0 8px;
  gap: 6px;
}

.load-more-text {
  font-size: 14px;
  color: #909399;
}

.load-more-text.done {
  color: #67c23a;
}

.sentinel {
  height: 1px;
}
</style>
