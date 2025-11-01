import { useEffect, useMemo, useState } from 'react'
import { useParams } from 'react-router-dom'
import { Button, CircularProgress, Divider, Grid2 as Grid, IconButton, Paper, Stack, TextField, Typography } from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import DeleteIcon from '@mui/icons-material/Delete'
import PictureAsPdfIcon from '@mui/icons-material/PictureAsPdf'
import { calculateLinePrice } from '../../api/pricing'
import PricingTracePanel from '../../components/PricingTracePanel'
import RecommendationsPanel from '../../components/RecommendationsPanel'
import { createOrder, getOrder, downloadOrderPdf } from '../../api/orders'
import CustomerPicker from '../../components/CustomerPicker'
import ItemPicker from '../../components/ItemPicker'
import { Recommendation } from '../../api/recommendations'
import { useQuery } from '@tanstack/react-query'
import { useToast } from '../../components/ToastProvider'

type Line = { itemId: string; itemName: string; quantity: number; unitId: string; unitPrice: number, trace?: any }

export default function OrderEdit() {
  const { id } = useParams<{ id: string }>()
  const isNewOrder = !id
  const orderId = id ? parseInt(id, 10) : null
  const { showSuccess, showError } = useToast()

  const [customerId, setCustomerId] = useState('')
  const [lines, setLines] = useState<Line[]>([])
  const [notes, setNotes] = useState('')

  const { data: existingOrder, isLoading: isLoadingOrder } = useQuery({
    queryKey: ['order', orderId],
    queryFn: () => orderId ? getOrder(orderId) : null,
    enabled: !!orderId,
  })

  useEffect(() => {
    if (existingOrder) {
      setCustomerId(existingOrder.customerId)
      setNotes(existingOrder.notes || '')
      const orderLines: Line[] = existingOrder.lines.map((l: any) => ({
        itemId: l.itemId,
        itemName: l.itemName,
        quantity: l.quantity,
        unitId: l.unitId,
        unitPrice: l.unitPrice,
      }))
      setLines(orderLines.length > 0 ? orderLines : [{ itemId: '', itemName: '', quantity: 1, unitId: 'PCS', unitPrice: 0 }])
    } else if (isNewOrder && lines.length === 0) {
      // ensure at least one line for new orders
      setLines([{ itemId: '', itemName: '', quantity: 1, unitId: 'PCS', unitPrice: 0 }])
    }
  }, [existingOrder, isNewOrder])

  const totals = useMemo(() => {
    const sub = lines.reduce((s, l) => s + l.quantity * l.unitPrice, 0)
    return { subTotal: sub, total: sub }
  }, [lines])

  async function recalc(index: number) {
    const l = lines[index]
    if (!customerId || !l.itemId || !l.quantity || !l.unitId) return
    const res = await calculateLinePrice({ customerId, itemId: l.itemId, quantity: l.quantity, unitId: l.unitId })
    const updated = [...lines]
    updated[index] = { ...l, unitPrice: res.finalPrice, trace: res }
    setLines(updated)
  }

  function updateLine(index: number, patch: Partial<Line>) {
    const updated = [...lines]
    updated[index] = { ...updated[index], ...patch }
    setLines(updated)
  }

  async function handleRecommendationSelect(lineIndex: number, rec: Recommendation) {
    // Replace current line with recommended item
    const updated = [...lines]
    updated[lineIndex] = { 
      ...updated[lineIndex], 
      itemId: rec.itemId, 
      itemName: rec.itemName,
      unitPrice: rec.unitPrice 
    }
    setLines(updated)
    // Recalculate price for the new item
    await recalc(lineIndex)
  }

  async function save() {
    try {
      const payload = {
        customerId,
        notes,
        lines: lines.filter(l => l.itemId).map(l => ({ itemId: l.itemId, quantity: l.quantity, unitId: l.unitId })),
      }
      const created = await createOrder(payload)
      showSuccess('Auftrag erfolgreich erstellt')
      window.location.href = `/orders/${created.salesOrderId}`
    } catch (error: any) {
      showError(error?.response?.data?.message || 'Fehler beim Speichern des Auftrags')
    }
  }

  async function handleDownloadPdf() {
    if (!orderId) return
    try {
      await downloadOrderPdf(orderId)
      showSuccess('PDF wird heruntergeladen')
    } catch (error: any) {
      console.error('Failed to download PDF:', error)
      showError('PDF konnte nicht heruntergeladen werden')
    }
  }

  if (isLoadingOrder) {
    return (
      <Stack spacing={2} alignItems="center" sx={{ py: 4 }}>
        <CircularProgress />
        <Typography variant="body2" color="text.secondary">Lädt Auftrag...</Typography>
      </Stack>
    )
  }

  return (
    <Stack spacing={2}>
      <Stack direction="row" spacing={2} alignItems="center" justifyContent="space-between">
        <Typography variant="h5">{isNewOrder ? 'Auftrag erfassen' : `Auftrag ${existingOrder?.orderNumber || id}`}</Typography>
        {!isNewOrder && orderId && (
          <Button
            variant="outlined"
            startIcon={<PictureAsPdfIcon />}
            onClick={handleDownloadPdf}
          >
            PDF herunterladen
          </Button>
        )}
      </Stack>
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
      {lines.map((l, i) => (
        <Stack key={`line-details-${i}`} spacing={1}>
          <PricingTracePanel trace={l.trace} />
          {customerId && l.itemId && l.quantity > 0 && (
            <RecommendationsPanel
              customerId={customerId}
              itemId={l.itemId}
              quantity={l.quantity}
              unitId={l.unitId}
              currencyCode="EUR"
              onSelect={(rec) => handleRecommendationSelect(i, rec)}
            />
          )}
        </Stack>
      ))}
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


