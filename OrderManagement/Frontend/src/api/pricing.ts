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

export interface SimulationInput {
  customerId: string
  itemId: string
  quantity: number
  unitId: string
}

export async function simulatePricing(a: SimulationInput, b: SimulationInput, currencyCode = 'EUR') {
  const res = await api.post(`/api/pricing/simulate`, {
    a,
    b,
    currencyCode
  })
  return res.data as { a: any; b: any }
}


