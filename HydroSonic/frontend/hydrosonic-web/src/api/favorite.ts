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

export interface FavoritesResponse {
  success: boolean
  data: Song[]
  message: string
}

export interface ApiResponse {
  success: boolean
  data: unknown
  message: string
}

export async function getFavorites(): Promise<FavoritesResponse> {
  return await request.get('/favorites') as unknown as FavoritesResponse
}

export async function addFavorite(songId: number): Promise<ApiResponse> {
  return await request.post('/favorites/' + songId) as unknown as ApiResponse
}

export async function removeFavorite(songId: number): Promise<ApiResponse> {
  return await request.delete('/favorites/' + songId) as unknown as ApiResponse
}