<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import { getBooks, type BookDto } from '../api/books'

const router = useRouter()
const books = ref<BookDto[]>([])
const loading = ref(true)
const searchTitle = ref('')
const searchIsbn = ref('')

async function fetchBooks() {
  loading.value = true
  try {
    const params: Record<string, string> = {}
    if (searchTitle.value.trim()) params.title = searchTitle.value.trim()
    if (searchIsbn.value.trim()) params.isbn = searchIsbn.value.trim()
    const res = await getBooks(params)
    books.value = res.data
  } finally {
    loading.value = false
  }
}

function goDetail(id: number) {
  router.push(`/books/${id}`)
}

onMounted(fetchBooks)
</script>

<template>
  <div class="book-list">
    <h2 class="page-title">图书列表</h2>

    <el-card shadow="never" class="search-card">
      <el-form :inline="true" @submit.prevent="fetchBooks">
        <el-form-item>
          <el-input
            v-model="searchTitle"
            placeholder="书名搜索..."
            clearable
            prefix-icon="Search"
            @keyup.enter="fetchBooks"
          />
        </el-form-item>
        <el-form-item>
          <el-input
            v-model="searchIsbn"
            placeholder="ISBN 搜索..."
            clearable
            prefix-icon="Barcode"
            @keyup.enter="fetchBooks"
          />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="fetchBooks" :icon="Search">搜索</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-skeleton :loading="loading" animated :count="6" class="book-skeleton">
      <template #template>
        <div style="display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px;">
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
          <el-skeleton-item variant="rect" style="height: 120px; border-radius: 8px;" />
        </div>
      </template>

      <template #default>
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

        <el-empty v-else description="未找到匹配的图书" />
      </template>
    </el-skeleton>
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
</style>
