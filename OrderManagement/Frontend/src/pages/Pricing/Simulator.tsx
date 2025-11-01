import { useState } from 'react'
import { Button, Card, CardContent, Grid2 as Grid, Stack, TextField, Typography } from '@mui/material'
import { simulatePricing } from '../../api/pricing'
import PricingTracePanel from '../../components/PricingTracePanel'

export default function Simulator() {
  const [a, setA] = useState({ customerId: '', itemId: '', quantity: 1, unitId: 'PCS' })
  const [b, setB] = useState({ customerId: '', itemId: '', quantity: 1, unitId: 'PCS' })
  const [result, setResult] = useState<{ a?: any; b?: any }>({})

  async function run() {
    const res = await simulatePricing(a, b)
    setResult(res)
  }

  function Field({ label, value, onChange }: { label: string; value: string | number; onChange: (v: string) => void }) {
    return <TextField label={label} size="small" value={value} onChange={e => onChange(e.target.value)} />
  }

  return (
    <Stack spacing={2}>
      <Typography variant="h5">What-if Pricing Simulator</Typography>
      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 6 }}>
          <Card variant="outlined"><CardContent>
            <Typography variant="subtitle1">Szenario A</Typography>
            <Stack direction="row" spacing={1} flexWrap="wrap">
              <Field label="Customer" value={a.customerId} onChange={v => setA({ ...a, customerId: v })} />
              <Field label="Item" value={a.itemId} onChange={v => setA({ ...a, itemId: v })} />
              <Field label="Qty" value={a.quantity} onChange={v => setA({ ...a, quantity: Number(v) || 0 })} />
              <Field label="Unit" value={a.unitId} onChange={v => setA({ ...a, unitId: v })} />
            </Stack>
            <PricingTracePanel trace={result.a} />
          </CardContent></Card>
        </Grid>
        <Grid size={{ xs: 12, md: 6 }}>
          <Card variant="outlined"><CardContent>
            <Typography variant="subtitle1">Szenario B</Typography>
            <Stack direction="row" spacing={1} flexWrap="wrap">
              <Field label="Customer" value={b.customerId} onChange={v => setB({ ...b, customerId: v })} />
              <Field label="Item" value={b.itemId} onChange={v => setB({ ...b, itemId: v })} />
              <Field label="Qty" value={b.quantity} onChange={v => setB({ ...b, quantity: Number(v) || 0 })} />
              <Field label="Unit" value={b.unitId} onChange={v => setB({ ...b, unitId: v })} />
            </Stack>
            <PricingTracePanel trace={result.b} />
          </CardContent></Card>
        </Grid>
      </Grid>
      <Stack direction="row" spacing={2}>
        <Button variant="contained" onClick={run} disabled={!a.customerId || !a.itemId || !b.customerId || !b.itemId}>Simulieren</Button>
      </Stack>
    </Stack>
  )
}


