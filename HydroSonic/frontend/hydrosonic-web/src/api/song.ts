import request from './request'

export interface Song {
  id: number
  title: string
  artist: string | null
  genre: string | null
  coverPath: string
  filePath: string
  duration: number
  playCount: number
  createdAt: string
}

export interface SongsResponse {
  success: boolean
  data: {
    total: number
    list: Song[]
  }
  message: string
}

export interface SongResponse {
  success: boolean
  data: Song
  message: string
}

export interface ApiResponse {
  success: boolean
  data: unknown
  message: string
}

export interface GetSongsParams {
  search?: string
  genre?: string
  page?: number
  pageSize?: number
  sortBy?: string
  sortOrder?: string
}

export async function getSongs(params: GetSongsParams): Promise<SongsResponse> {
  return await request.get('/songs', { params }) as unknown as SongsResponse
}

export async function getSong(id: number): Promise<SongResponse> {
  return await request.get('/songs/' + id) as unknown as SongResponse
}