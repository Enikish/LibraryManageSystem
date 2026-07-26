import api from './index'

export interface BookDto {
  id: number
  title: string
  isbn: string
  categoryId: number | null
  categoryName: string | null
}

export interface BookCopyDto {
  id: number
  barcode: string
  serialNumber: string
  status: number
}

export interface BookDetailDto {
  id: number
  title: string
  isbn: string
  categoryId: number | null
  categoryName: string | null
  copies: BookCopyDto[]
}

export function getBooks(params?: { title?: string; isbn?: string; categoryId?: number }) {
  return api.get<BookDto[]>('/books', { params })
}

export function getBookDetail(id: number) {
  return api.get<BookDetailDto>(`/books/${id}`)
}
