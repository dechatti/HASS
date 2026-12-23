import { env } from '@/lib/env'

export interface SystemInfo {
  name: string
  version: string
  environment: string
  serverTimeUtc: string
}

export async function apiGet<T>(path: string): Promise<T> {
  const response = await fetch(`${env.apiBaseUrl}${path}`, {
    headers: { Accept: 'application/json' },
  })
  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`)
  }
  return (await response.json()) as T
}

export const getSystemInfo = () => apiGet<SystemInfo>('/api/v1/system/info')