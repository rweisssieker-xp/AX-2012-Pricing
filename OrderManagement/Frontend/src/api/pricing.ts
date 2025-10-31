import { api } from './client'

export interface PriceCalcRequest {
  customerId: string
  itemId: string
  quantity: number
  unitId: string
}

export async function calculateLinePrice(payload: PriceCalcRequest) {
  const res = await api.post(`/api/pricing/calculate-line-price`, payload)
  return res.data as {
    basePrice: number
    finalPrice: number
    lineDiscountPercent: number
    lineDiscountAmount: number
    calculationSteps: string[]
  }
}


