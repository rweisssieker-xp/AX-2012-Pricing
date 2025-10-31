import { Autocomplete, TextField } from '@mui/material'
import { useQuery } from '@tanstack/react-query'
import { useMemo, useState } from 'react'
import { searchCustomers } from '../api/customers'

export default function CustomerPicker({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  const [input, setInput] = useState('')
  const { data } = useQuery({ queryKey: ['customers', input], queryFn: () => searchCustomers(input), enabled: input.length >= 2 })
  const options = useMemo(() => (data || []).map(c => ({ id: c.customerId, label: `${c.customerId} — ${c.customerName}` })), [data])

  return (
    <Autocomplete
      options={options}
      value={options.find(o => o.id === value) || null}
      onChange={(_, v) => onChange(v?.id || '')}
      onInputChange={(_, v) => setInput(v)}
      renderInput={(params) => <TextField {...params} label="Kunde" />}
      isOptionEqualToValue={(a, b) => a.id === b.id}
      clearOnBlur
    />
  )
}


