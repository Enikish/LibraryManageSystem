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

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}

export function getBooks(params?: {
  title?: string
  isbn?: string
  categoryId?: number
  page?: number
  pageSize?: number
}) {
  return api.get<PagedResult<BookDto>>('/books', { params })
}

export function getBookDetail(id: number) {
  return api.get<BookDetailDto>(`/books/${id}`)
}
