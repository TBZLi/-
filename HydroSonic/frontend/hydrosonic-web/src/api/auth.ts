import request from './request'

export interface LoginResponse {
  success: boolean
  data: {
    token: string
    username: string
    role: string
  }
  message: string
}

export async function login(username: string, password: string): Promise<LoginResponse> {
  return await request.post('/auth/login', { username, password }) as unknown as LoginResponse
}