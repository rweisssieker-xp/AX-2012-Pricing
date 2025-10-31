import { api } from './client'

export interface ItemLite {
  itemId: string
  itemName: string
  itemGroupId?: string
  salesPrice: number
  salesUnitId?: string
  description?: string
}

export async function searchItems(search: string) {
  const res = await api.get<ItemLite[]>(`/api/items`, { params: { search } })
  return res.data
}

export async function getInventory(itemId: string) {
  const res = await api.get(`/api/items/${encodeURIComponent(itemId)}/inventory`)
  return res.data as { itemId: string; totalAvailable: number; warehouses: any[] }
}


