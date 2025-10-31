import { Autocomplete, IconButton, Stack, TextField, Tooltip } from '@mui/material'
import InventoryIcon from '@mui/icons-material/Warehouse'
import { useQuery } from '@tanstack/react-query'
import { useMemo, useState } from 'react'
import { getInventory, searchItems } from '../api/items'

export default function ItemPicker({ value, onChange }: { value: { id: string; name: string } | null; onChange: (v: { id: string; name: string } | null) => void }) {
  const [input, setInput] = useState('')
  const { data } = useQuery({ queryKey: ['items', input], queryFn: () => searchItems(input), enabled: input.length >= 2 })
  const options = useMemo(() => (data || []).map(i => ({ id: i.itemId, label: `${i.itemId} — ${i.itemName}` })), [data])

  const [invText, setInvText] = useState<string>('')

  async function showInventory() {
    if (!value?.id) return
    const inv = await getInventory(value.id)
    const total = inv.totalAvailable
    setInvText(`Verfügbar: ${total}`)
    setTimeout(() => setInvText(''), 2500)
  }

  return (
    <Stack direction="row" spacing={1} alignItems="center" sx={{ minWidth: 420 }}>
      <Autocomplete
        sx={{ flex: 1 }}
        options={options}
        value={value ? { id: value.id, label: options.find(o => o.id === value.id)?.label || `${value.id} — ${value.name}` } : null}
        onChange={(_, v) => onChange(v ? { id: v.id, name: v.label } : null)}
        onInputChange={(_, v) => setInput(v)}
        renderInput={(params) => <TextField {...params} label="Artikel" />}
        isOptionEqualToValue={(a, b) => a.id === b.id}
        clearOnBlur
      />
      <Tooltip title={invText || 'Lagerbestand anzeigen'}>
        <span>
          <IconButton onClick={showInventory} disabled={!value?.id}>
            <InventoryIcon />
          </IconButton>
        </span>
      </Tooltip>
    </Stack>
  )
}


