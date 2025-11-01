import { Alert, Card, CardContent, Chip, Stack, Typography, Button } from '@mui/material'
import { useQuery } from '@tanstack/react-query'
import { getRecommendations, Recommendation } from '../api/recommendations'
import { useI18n } from '../i18n/I18nProvider'

interface RecommendationsPanelProps {
  customerId: string
  itemId: string
  quantity: number
  unitId: string
  currencyCode?: string
  onSelect?: (rec: Recommendation) => void
}

export default function RecommendationsPanel({ customerId, itemId, quantity, unitId, currencyCode = 'EUR', onSelect }: RecommendationsPanelProps) {
  const { t } = useI18n()
  
  const { data: recommendations, isLoading } = useQuery({
    queryKey: ['recommendations', customerId, itemId, quantity, unitId, currencyCode],
    queryFn: () => getRecommendations({ customerId, itemId, quantity, unitId, currencyCode }),
    enabled: !!customerId && !!itemId && quantity > 0,
    staleTime: 30000, // 30s cache
  })

  if (!customerId || !itemId || quantity <= 0) return null

  if (isLoading) {
    return (
      <Card variant="outlined">
        <CardContent>
          <Typography variant="caption" color="text.secondary">Lade Empfehlungen...</Typography>
        </CardContent>
      </Card>
    )
  }

  if (!recommendations || recommendations.length === 0) return null

  const getColor = (type: string) => {
    switch (type) {
      case 'cheaper': return 'success'
      case 'higher-margin': return 'info'
      case 'upsell': return 'warning'
      default: return 'default'
    }
  }

  const getLabel = (type: string) => {
    switch (type) {
      case 'cheaper': return 'Günstiger'
      case 'higher-margin': return 'Höhere Marge'
      case 'upsell': return 'Upsell'
      default: return type
    }
  }

  return (
    <Card variant="outlined" sx={{ mt: 1 }}>
      <CardContent>
        <Stack spacing={1}>
          <Typography variant="subtitle2" color="text.secondary">
            💡 Empfehlungen
          </Typography>
          <Stack spacing={1}>
            {recommendations.map((rec, idx) => (
              <Stack key={idx} direction="row" spacing={1} alignItems="center" flexWrap="wrap">
                <Chip 
                  size="small" 
                  label={getLabel(rec.type)} 
                  color={getColor(rec.type) as any}
                  variant="outlined"
                />
                <Typography variant="body2" sx={{ flex: 1 }}>
                  <strong>{rec.itemName}</strong> ({rec.itemId})
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  {rec.unitPrice.toFixed(2)} {currencyCode}
                </Typography>
                <Typography variant="caption" color="text.secondary" sx={{ width: '100%' }}>
                  {rec.reason}
                </Typography>
                {onSelect && (
                  <Button 
                    size="small" 
                    variant="outlined" 
                    onClick={() => onSelect(rec)}
                    sx={{ mt: 0.5 }}
                  >
                    Verwenden
                  </Button>
                )}
              </Stack>
            ))}
          </Stack>
        </Stack>
      </CardContent>
    </Card>
  )
}

