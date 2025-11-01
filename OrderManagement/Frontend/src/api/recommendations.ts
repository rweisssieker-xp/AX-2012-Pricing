import { api } from './client'

export interface RecommendationRequest {
  customerId: string
  itemId: string
  quantity: number
  unitId: string
  currencyCode?: string
}

export interface Recommendation {
  itemId: string
  itemName: string
  unitPrice: number
  type: 'cheaper' | 'higher-margin' | 'upsell'
  reason: string
}

export async function getRecommendations(payload: RecommendationRequest): Promise<Recommendation[]> {
  const res = await api.post('/api/recommendations', payload)
  return res.data as Recommendation[]
}

