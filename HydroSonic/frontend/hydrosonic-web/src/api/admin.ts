import request from './request'
import type { Song } from './song'

export interface DashboardData {
  roomCount: number
  todayOrderCount: number
  todayRevenue: number
  userCount: number
}

export interface DashboardResponse {
  success: boolean
  data: DashboardData
  message: string
}

export interface ApiResponse {
  success: boolean
  data: unknown
  message: string
}

export interface Account {
  id: number
  username: string
  role: 'Admin' | 'User'
  balance: number
  status: 'Active' | 'Disabled'
  createdAt: string
}

export interface GetAccountsParams {
  search?: string
  page?: number
  pageSize?: number
}

export interface GetAccountsResponse {
  success: boolean
  data: {
    total: number
    list: Account[]
  }
  message: string
}

export async function getDashboard(): Promise<DashboardResponse> {
  return await request.get('/admin/dashboard') as unknown as DashboardResponse
}

export async function getAccounts(params: GetAccountsParams): Promise<GetAccountsResponse> {
  return await request.get('/admin/accounts', { params }) as unknown as GetAccountsResponse
}

export async function updateAccountStatus(id: number, status: 'Active' | 'Disabled'): Promise<ApiResponse> {
  return await request.put(`/admin/accounts/${id}/status`, { status }) as unknown as ApiResponse
}

export async function updateAccountBalance(id: number, balance: number): Promise<ApiResponse> {
  return await request.put(`/admin/accounts/${id}/balance`, { balance }) as unknown as ApiResponse
}

export interface CreateAccountData {
  username: string
  password: string
  role: 'Admin' | 'User'
}

export async function createAccount(data: CreateAccountData): Promise<ApiResponse> {
  return await request.post('/admin/accounts', data) as unknown as ApiResponse
}

export interface GetSongsForAdminParams {
  search?: string
  genre?: string
  page?: number
  pageSize?: number
}

export interface GetSongsForAdminResponse {
  success: boolean
  data: {
    total: number
    list: Song[]
  }
  message: string
}

export interface UpdateSongData {
  title: string
  artist: string
  genre: string
  duration: number
}

export async function getSongsForAdmin(params: GetSongsForAdminParams): Promise<GetSongsForAdminResponse> {
  return await request.get('/admin/songs', { params }) as unknown as GetSongsForAdminResponse
}

export async function updateSong(id: number, data: UpdateSongData): Promise<ApiResponse> {
  return await request.put(`/admin/songs/${id}`, data) as unknown as ApiResponse
}

export async function deleteSong(id: number): Promise<ApiResponse> {
  return await request.delete(`/admin/songs/${id}`) as unknown as ApiResponse
}

export async function createSong(data: UpdateSongData): Promise<ApiResponse> {
  return await request.post('/admin/songs', data) as unknown as ApiResponse
}

// 房间管理
export type RoomStatus = 'Idle' | 'Busy' | 'Cleaning'

export interface Room {
  id: number
  name: string
  status: RoomStatus
  currentOrderId: number | null
  createdAt: string
}

export interface GetRoomsForAdminResponse {
  success: boolean
  data: Room[]
  message: string
}

export interface GetRoomByIdResponse {
  success: boolean
  data: Room
  message: string
}

export async function getRoomsForAdmin(): Promise<GetRoomsForAdminResponse> {
  return await request.get('/admin/rooms') as unknown as GetRoomsForAdminResponse
}

export async function getRoomById(id: number): Promise<GetRoomByIdResponse> {
  return await request.get(`/admin/rooms/${id}`) as unknown as GetRoomByIdResponse
}

export async function updateRoomStatus(id: number, status: RoomStatus): Promise<ApiResponse> {
  return await request.put(`/admin/rooms/${id}/status`, { status }) as unknown as ApiResponse
}

// 订单管理
export type OrderStatus = 'InProgress' | 'Completed' | 'Cancelled'

export interface Order {
  id: number
  orderNo: string
  roomId: number
  amount: number
  status: OrderStatus
  createdAt: string
}

export interface GetOrdersForAdminParams {
  page?: number
  pageSize?: number
}

export interface GetOrdersForAdminResponse {
  success: boolean
  data: {
    total: number
    list: Order[]
  }
  message: string
}

export async function getOrdersForAdmin(params: GetOrdersForAdminParams): Promise<GetOrdersForAdminResponse> {
  return await request.get('/admin/orders', { params }) as unknown as GetOrdersForAdminResponse
}

export async function updateOrderStatus(id: number, status: OrderStatus): Promise<ApiResponse> {
  return await request.put(`/admin/orders/${id}/status`, { status }) as unknown as ApiResponse
}

export interface SystemSettings {
  [key: string]: string
}

export interface GetSettingsResponse {
  success: boolean
  data: SystemSettings
  message: string
}

export async function getSettings(): Promise<GetSettingsResponse> {
  return await request.get('/admin/settings') as unknown as GetSettingsResponse
}

export async function updateSettings(settings: SystemSettings): Promise<ApiResponse> {
  return await request.put('/admin/settings', settings) as unknown as ApiResponse
}