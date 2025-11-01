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

export function getOrderPdfUrl(id: number): string {
  const baseURL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7001'
  return `${baseURL}/api/salesorders/${id}/confirmation.pdf`
}

export async function downloadOrderPdf(id: number): Promise<void> {
  const url = getOrderPdfUrl(id)
  const res = await api.get(url, { responseType: 'blob' })
  const blob = new Blob([res.data], { type: 'application/pdf' })
  const downloadUrl = window.URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = downloadUrl
  link.download = `order-${id}-confirmation.pdf`
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  window.URL.revokeObjectURL(downloadUrl)
}


