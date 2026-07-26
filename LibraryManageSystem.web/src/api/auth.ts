import api from './index'

export interface LoginRequest {
  userName: string
  password: string
}

export interface LoginResponse {
  token: string
  expiresAt: string
  userId: number
  userName: string
}

export function login(data: LoginRequest) {
  return api.post<LoginResponse>('/auth/login', data)
}
