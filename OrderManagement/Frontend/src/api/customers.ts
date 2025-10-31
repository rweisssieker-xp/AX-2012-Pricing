import { api } from './client'

export interface Customer {
  customerId: string
  customerName: string
}

export async function searchCustomers(search: string) {
  const res = await api.get<Customer[]>(`/api/customers`, { params: { search } })
  return res.data
}


