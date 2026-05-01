import request from './request'

export interface QueueItem {
  QueueId: number
  SongId: number
  Title: string
  Artist: string
  Duration: number
  RequestedByUserId: number
  Status: string
  Priority: number
}

export interface QueueResponse {
  success: boolean
  data: QueueItem[]
  message: string
}

export interface ApiResponse {
  success: boolean
  data: unknown
  message: string
}

export async function getQueue(roomId: number): Promise<QueueResponse> {
  return await request.get(`/queue/room/${roomId}`) as unknown as QueueResponse
}

export async function addToQueue(roomId: number, songId: number): Promise<ApiResponse> {
  return await request.post('/queue', { roomId, songId }) as unknown as ApiResponse
}

export async function setPriority(queueId: number): Promise<ApiResponse> {
  return await request.put(`/queue/${queueId}/priority`) as unknown as ApiResponse
}

export async function removeFromQueue(queueId: number): Promise<ApiResponse> {
  return await request.delete(`/queue/${queueId}`) as unknown as ApiResponse
}