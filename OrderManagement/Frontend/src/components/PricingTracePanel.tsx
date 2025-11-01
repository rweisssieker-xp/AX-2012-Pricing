import { Card, CardContent, Chip, Stack, Typography } from '@mui/material'

export default function PricingTracePanel({ trace }: { trace?: { steps?: string[]; basePrice?: number; finalPrice?: number; appliedPriceAgreementId?: string; appliedLineDiscAgreementId?: string; lineDiscountPercent?: number; lineDiscountAmount?: number } }) {
  if (!trace) return null
  return (
    <Card variant="outlined">
      <CardContent>
        <Stack spacing={1}>
          <Stack direction="row" spacing={1} alignItems="center">
            {trace.appliedPriceAgreementId && <Chip size="small" label={trace.appliedPriceAgreementId} color="primary" />}
            {trace.appliedLineDiscAgreementId && <Chip size="small" label={trace.appliedLineDiscAgreementId} color="secondary" />}
          </Stack>
          <Typography variant="body2">Base: {trace.basePrice?.toFixed(4)} → Final: {trace.finalPrice?.toFixed(4)}</Typography>
          <Stack>
            {(trace.steps || []).map((s, i) => (
              <Typography key={i} variant="caption" color="text.secondary">• {s}</Typography>
            ))}
          </Stack>
        </Stack>
      </CardContent>
    </Card>
  )
}


