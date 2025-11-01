import { useQuery } from '@tanstack/react-query'
import { Button, Card, CardContent, CircularProgress, Stack, TextField, Typography } from '@mui/material'
import { listOrders } from '../../api/orders'
import { useState } from 'react'
import { Link } from 'react-router-dom'

export default function OrdersList() {
  const [customerId, setCustomerId] = useState('')
  const { data, isLoading, refetch } = useQuery({
    queryKey: ['orders', customerId],
    queryFn: () => listOrders({ customerId, take: 50 }),
  })

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Aufträge</Typography>
      <Stack direction="row" spacing={2}>
        <TextField size="small" label="Kunde" value={customerId} onChange={e => setCustomerId(e.target.value)} />
        <Button variant="contained" onClick={() => refetch()}>Suchen</Button>
        <Button variant="outlined" component={Link} to="/orders/new">Neuer Auftrag</Button>
      </Stack>
      <Stack spacing={1}>
        {isLoading ? (
          <Stack alignItems="center" spacing={2} sx={{ py: 4 }}>
            <CircularProgress />
            <Typography variant="body2" color="text.secondary">Lädt Aufträge...</Typography>
          </Stack>
        ) : data && data.length > 0 ? (
          data.map(o => (
            <Card key={o.salesOrderId} variant="outlined">
              <CardContent>
                <Stack direction="row" spacing={2} alignItems="center" justifyContent="space-between">
                  <Stack>
                    <Typography variant="subtitle1">{o.orderNumber} — {o.customerName}</Typography>
                    <Typography variant="body2" color="text.secondary">{new Date(o.orderDate).toLocaleDateString()} • {o.status}</Typography>
                  </Stack>
                  <Stack direction="row" spacing={2} alignItems="center">
                    <Typography variant="subtitle1">{o.total.toFixed(2)} {o.currencyCode}</Typography>
                    <Button size="small" component={Link} to={`/orders/${o.salesOrderId}`}>Öffnen</Button>
                  </Stack>
                </Stack>
              </CardContent>
            </Card>
          ))
        ) : (
          <Typography variant="body2" color="text.secondary" sx={{ py: 4, textAlign: 'center' }}>
            Keine Aufträge gefunden
          </Typography>
        )}
      </Stack>
    </Stack>
  )
}


