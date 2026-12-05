import type { ApiResponse } from '../types/api'

export function unwrapApiResponse<T>(response: ApiResponse<T>, fallback: string): T {
  if (!response.succeeded || response.data === null) {
    const message = response.message?.trim()
      || (response.errors.length > 0 ? response.errors.join(' ') : fallback)
    throw new Error(message)
  }

  return response.data
}
