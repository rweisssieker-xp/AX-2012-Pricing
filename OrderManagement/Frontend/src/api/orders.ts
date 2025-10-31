import { api } from './client'

export interface SalesOrderLineRequest {
  itemId: string
  quantity: number
  unitId: string
  requestedDeliveryDate?: string | null
}

export interface CreateSalesOrderRequest {
  customerId: string
  requestedDeliveryDate?: string | null
  notes?: string | null
  lines: SalesOrderLineRequest[]
}

export interface SalesOrderListItem {
  salesOrderId: number
  orderNumber: string
  customerId: string
  customerName: string
  orderDate: string
  status: string
  total: number
  currencyCode: string
}

export async function listOrders(params?: { customerId?: string; status?: string; skip?: number; take?: number }) {
  const res = await api.get<SalesOrderListItem[]>(`/api/salesorders`, { params })
  return res.data
}

export async function getOrder(id: number) {
  const res = await api.get(`/api/salesorders/${id}`)
  return res.data
}

export async function createOrder(payload: CreateSalesOrderRequest) {
  const res = await api.post(`/api/salesorders`, payload)
  return res.data
}


