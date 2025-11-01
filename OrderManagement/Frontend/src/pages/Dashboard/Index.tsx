import { useQuery } from '@tanstack/react-query'
import { Button, Card, CardContent, CircularProgress, Grid2 as Grid, Skeleton, Stack, Typography } from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import ShoppingCartIcon from '@mui/icons-material/ShoppingCart'
import AttachMoneyIcon from '@mui/icons-material/AttachMoney'
import PendingActionsIcon from '@mui/icons-material/PendingActions'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import { Link } from 'react-router-dom'
import { api } from '../../api/client'

interface DashboardStats {
  totalOrders: number
  totalRevenue: number
  openOrders: number
  confirmedOrders: number
  revenueByMonth: Array<{
    year: number
    month: number
    revenue: number
    orderCount: number
  }>
  topCustomers: Array<{
    customerId: string
    customerName: string
    revenue: number
    orderCount: number
  }>
}

async function getDashboardStats(): Promise<DashboardStats> {
  const res = await api.get<DashboardStats>('/api/dashboard/stats')
  return res.data
}

export default function Dashboard() {
  const { data, isLoading } = useQuery({
    queryKey: ['dashboard-stats'],
    queryFn: getDashboardStats,
  })

  if (isLoading) {
    return (
      <Stack spacing={3}>
        <Stack direction="row" spacing={2} alignItems="center" justifyContent="space-between">
          <Typography variant="h5">Dashboard</Typography>
          <Button variant="contained" startIcon={<AddIcon />} component={Link} to="/orders/new">
            Neuer Auftrag
          </Button>
        </Stack>
        <Grid container spacing={2}>
          {[1, 2, 3, 4].map((i) => (
            <Grid key={i} size={{ xs: 12, sm: 6, md: 3 }}>
              <Card>
                <CardContent>
                  <Stack direction="row" spacing={2} alignItems="center">
                    <Skeleton variant="circular" width={40} height={40} />
                    <Stack spacing={1}>
                      <Skeleton variant="text" width={60} height={40} />
                      <Skeleton variant="text" width={100} />
                    </Stack>
                  </Stack>
                </CardContent>
              </Card>
            </Grid>
          ))}
        </Grid>
        <Stack spacing={2} alignItems="center" sx={{ py: 4 }}>
          <CircularProgress />
          <Typography variant="body2" color="text.secondary">Lädt Dashboard-Daten...</Typography>
        </Stack>
      </Stack>
    )
  }

  if (!data) {
    return <Typography>Keine Daten verfügbar</Typography>
  }

  return (
    <Stack spacing={3}>
      <Stack direction="row" spacing={2} alignItems="center" justifyContent="space-between">
        <Typography variant="h5">Dashboard</Typography>
        <Button variant="contained" startIcon={<AddIcon />} component={Link} to="/orders/new">
          Neuer Auftrag
        </Button>
      </Stack>

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, sm: 6, md: 3 }}>
          <Card>
            <CardContent>
              <Stack direction="row" spacing={2} alignItems="center">
                <ShoppingCartIcon sx={{ fontSize: 40, color: 'primary.main' }} />
                <Stack>
                  <Typography variant="h4">{data.totalOrders}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    Gesamt Aufträge
                  </Typography>
                </Stack>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, sm: 6, md: 3 }}>
          <Card>
            <CardContent>
              <Stack direction="row" spacing={2} alignItems="center">
                <AttachMoneyIcon sx={{ fontSize: 40, color: 'success.main' }} />
                <Stack>
                  <Typography variant="h4">{data.totalRevenue.toFixed(2)} EUR</Typography>
                  <Typography variant="body2" color="text.secondary">
                    Gesamtumsatz
                  </Typography>
                </Stack>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, sm: 6, md: 3 }}>
          <Card>
            <CardContent>
              <Stack direction="row" spacing={2} alignItems="center">
                <PendingActionsIcon sx={{ fontSize: 40, color: 'warning.main' }} />
                <Stack>
                  <Typography variant="h4">{data.openOrders}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    Offene Aufträge
                  </Typography>
                </Stack>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, sm: 6, md: 3 }}>
          <Card>
            <CardContent>
              <Stack direction="row" spacing={2} alignItems="center">
                <CheckCircleIcon sx={{ fontSize: 40, color: 'info.main' }} />
                <Stack>
                  <Typography variant="h4">{data.confirmedOrders}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    Bestätigte Aufträge
                  </Typography>
                </Stack>
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Grid container spacing={2}>
        <Grid size={{ xs: 12, md: 6 }}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Umsatzverlauf (letzte 6 Monate)
              </Typography>
              <Stack spacing={1}>
                {data.revenueByMonth.length === 0 ? (
                  <Typography variant="body2" color="text.secondary">
                    Keine Daten verfügbar
                  </Typography>
                ) : (
                  data.revenueByMonth.map((rm) => (
                    <Stack key={`${rm.year}-${rm.month}`} direction="row" justifyContent="space-between">
                      <Typography variant="body2">
                        {new Date(rm.year, rm.month - 1).toLocaleDateString('de-DE', {
                          month: 'short',
                          year: 'numeric',
                        })}
                      </Typography>
                      <Stack direction="row" spacing={2}>
                        <Typography variant="body2" color="text.secondary">
                          {rm.orderCount} Aufträge
                        </Typography>
                        <Typography variant="body2" fontWeight="bold">
                          {rm.revenue.toFixed(2)} EUR
                        </Typography>
                      </Stack>
                    </Stack>
                  ))
                )}
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Top-Kunden (letzte 30 Tage)
              </Typography>
              <Stack spacing={1}>
                {data.topCustomers.length === 0 ? (
                  <Typography variant="body2" color="text.secondary">
                    Keine Daten verfügbar
                  </Typography>
                ) : (
                  data.topCustomers.map((tc) => (
                    <Stack key={tc.customerId} direction="row" justifyContent="space-between">
                      <Stack>
                        <Typography variant="body2" fontWeight="bold">
                          {tc.customerName}
                        </Typography>
                        <Typography variant="caption" color="text.secondary">
                          {tc.customerId} • {tc.orderCount} Aufträge
                        </Typography>
                      </Stack>
                      <Typography variant="body2" fontWeight="bold">
                        {tc.revenue.toFixed(2)} EUR
                      </Typography>
                    </Stack>
                  ))
                )}
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Stack>
  )
}

