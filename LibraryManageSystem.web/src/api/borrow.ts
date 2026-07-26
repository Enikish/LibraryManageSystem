import api from './index'

export interface BorrowDto {
  id: number
  userId: number
  bookId: number
  bookTitle: string | null
  isbn: string | null
  serialNumber: string | null
  dueTime: string
  borrowTime: string
  returnTime: string | null
  status: number
}

export interface DashboardDto {
  borrowingCount: number
  overdueCount: number
  availableCopyCount: number
}

export function getDashboard() {
  return api.get<DashboardDto>('/dashboard')
}

export function borrowBook(bookCopyId: number) {
  return api.post<BorrowDto>(`/borrow/${bookCopyId}`)
}

export function returnBook(bookTitle: string) {
  return api.post<BorrowDto>('/borrow/return', null, { params: { bookTitle } })
}

export function returnBookById(recordId: number) {
  return api.post<BorrowDto>(`/borrow/return/${recordId}`)
}

export function getMyBorrows() {
  return api.get<BorrowDto[]>('/borrow/my')
}
