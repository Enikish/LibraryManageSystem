<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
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
    <h2>图书列表</h2>

    <div class="search-bar">
      <input v-model="searchTitle" placeholder="书名搜索..." @keyup.enter="fetchBooks" />
      <input v-model="searchIsbn" placeholder="ISBN 搜索..." @keyup.enter="fetchBooks" />
      <button class="btn-search" @click="fetchBooks">搜索</button>
    </div>

    <div v-if="loading" class="loading">加载中...</div>

    <div v-else class="book-grid">
      <div v-for="book in books" :key="book.id" class="book-card" @click="goDetail(book.id)">
        <div class="book-title">{{ book.title }}</div>
        <div class="book-info">
          <span class="tag">ISBN: {{ book.isbn }}</span>
          <span v-if="book.categoryName" class="tag category">{{ book.categoryName }}</span>
        </div>
      </div>
    </div>

    <div v-if="!loading && books.length === 0" class="empty">未找到匹配的图书</div>
  </div>
</template>

<style scoped>
.book-list h2 { font-size: 22px; margin-bottom: 20px; }

.search-bar { display: flex; gap: 12px; margin-bottom: 24px; }
.search-bar input {
  flex: 1; padding: 10px 14px; border: 1px solid #ddd; border-radius: 8px;
  font-size: 14px; outline: none; transition: .2s;
}
.search-bar input:focus { border-color: #1a73e8; }
.btn-search {
  padding: 10px 28px; border: none; border-radius: 8px;
  background: #1a73e8; color: #fff; cursor: pointer; font-size: 14px;
}
.btn-search:hover { background: #1557b0; }

.loading, .empty { text-align: center; color: #999; padding: 60px 0; }

.book-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 16px; }
.book-card {
  padding: 20px; background: #fff; border-radius: 10px; cursor: pointer;
  border: 1px solid #eee; transition: .2s;
}
.book-card:hover { border-color: #1a73e8; box-shadow: 0 4px 12px rgba(26,115,232,.1); }
.book-title { font-size: 16px; font-weight: 600; margin-bottom: 12px; }
.book-info { display: flex; gap: 8px; flex-wrap: wrap; }
.tag {
  padding: 3px 10px; border-radius: 10px; font-size: 12px;
  background: #f0f2f5; color: #666;
}
.tag.category { background: #e8f0fe; color: #1a73e8; }
</style>
