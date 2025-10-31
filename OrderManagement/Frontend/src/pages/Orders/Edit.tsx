import { useEffect, useMemo, useState } from 'react'
import { Button, Divider, Grid2 as Grid, IconButton, Paper, Stack, TextField, Typography } from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import DeleteIcon from '@mui/icons-material/Delete'
import { calculateLinePrice } from '../../api/pricing'
import { createOrder } from '../../api/orders'
import CustomerPicker from '../../components/CustomerPicker'
import ItemPicker from '../../components/ItemPicker'

type Line = { itemId: string; itemName: string; quantity: number; unitId: string; unitPrice: number }

export default function OrderEdit() {
  const [customerId, setCustomerId] = useState('')
  const [lines, setLines] = useState<Line[]>([])
  const [notes, setNotes] = useState('')

  const totals = useMemo(() => {
    const sub = lines.reduce((s, l) => s + l.quantity * l.unitPrice, 0)
    return { subTotal: sub, total: sub }
  }, [lines])

  useEffect(() => {
    // ensure at least one line
    if (lines.length === 0) setLines([{ itemId: '', itemName: '', quantity: 1, unitId: 'PCS', unitPrice: 0 }])
  }, [])

  async function recalc(index: number) {
    const l = lines[index]
    if (!customerId || !l.itemId || !l.quantity || !l.unitId) return
    const res = await calculateLinePrice({ customerId, itemId: l.itemId, quantity: l.quantity, unitId: l.unitId })
    const updated = [...lines]
    updated[index] = { ...l, unitPrice: res.finalPrice }
    setLines(updated)
  }

  function updateLine(index: number, patch: Partial<Line>) {
    const updated = [...lines]
    updated[index] = { ...updated[index], ...patch }
    setLines(updated)
  }

  async function save() {
    const payload = {
      customerId,
      notes,
      lines: lines.filter(l => l.itemId).map(l => ({ itemId: l.itemId, quantity: l.quantity, unitId: l.unitId })),
    }
    const created = await createOrder(payload)
    window.location.href = `/orders/${created.salesOrderId}`
  }

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Auftrag erfassen</Typography>
      <Paper variant="outlined" sx={{ p: 2 }}>
        <Stack spacing={2}>
          <CustomerPicker value={customerId} onChange={v => setCustomerId(v)} />
          <TextField label="Notizen" value={notes} onChange={e => setNotes(e.target.value)} multiline minRows={2} />
        </Stack>
      </Paper>
      <Paper variant="outlined" sx={{ p: 2 }}>
        <Stack spacing={2}>
          {lines.map((l, i) => (
            <Stack key={i} direction="row" spacing={1} alignItems="center">
              <ItemPicker value={{ id: l.itemId, name: l.itemName }} onChange={v => { updateLine(i, { itemId: v?.id || '', itemName: v?.name || '' }); recalc(i) }} />
              <TextField label="Menge" type="number" value={l.quantity} onChange={e => { updateLine(i, { quantity: Number(e.target.value) }); recalc(i) }} sx={{ width: 120 }} />
              <TextField label="Einheit" value={l.unitId} onChange={e => { updateLine(i, { unitId: e.target.value }); recalc(i) }} sx={{ width: 120 }} />
              <TextField label="Preis" value={l.unitPrice.toFixed(2)} InputProps={{ readOnly: true }} sx={{ width: 140 }} />
              <IconButton color="error" onClick={() => setLines(lines.filter((_, idx) => idx !== i))}><DeleteIcon /></IconButton>
            </Stack>
          ))}
          <Button variant="outlined" startIcon={<AddIcon />} onClick={() => setLines([...lines, { itemId: '', itemName: '', quantity: 1, unitId: 'PCS', unitPrice: 0 }])}>Position hinzufügen</Button>
        </Stack>
      </Paper>
      <Paper variant="outlined" sx={{ p: 2 }}>
        <Grid container spacing={2}>
          <Grid size={{ xs: 12, md: 6 }}>
            <Typography variant="subtitle1">Summen</Typography>
          </Grid>
          <Grid size={{ xs: 12, md: 6 }}>
            <Stack alignItems="flex-end" spacing={1}>
              <Typography>Zwischensumme: {totals.subTotal.toFixed(2)} EUR</Typography>
              <Divider flexItem />
              <Typography variant="h6">Gesamt: {totals.total.toFixed(2)} EUR</Typography>
            </Stack>
          </Grid>
        </Grid>
      </Paper>
      <Stack direction="row" spacing={2}>
        <Button variant="contained" onClick={save} disabled={!customerId || lines.filter(l => l.itemId).length === 0}>Speichern</Button>
        <Button variant="outlined" href="/orders">Abbrechen</Button>
      </Stack>
    </Stack>
  )
}


