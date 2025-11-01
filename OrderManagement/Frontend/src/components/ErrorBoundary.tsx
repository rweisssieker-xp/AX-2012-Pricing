import React, { Component, ErrorInfo, ReactNode } from 'react'
import { Box, Button, Card, CardContent, Stack, Typography } from '@mui/material'
import ErrorOutlineIcon from '@mui/icons-material/ErrorOutline'

interface Props {
  children: ReactNode
}

interface State {
  hasError: boolean
  error: Error | null
}

export class ErrorBoundary extends Component<Props, State> {
  public state: State = {
    hasError: false,
    error: null,
  }

  public static getDerivedStateFromError(error: Error): State {
    return { hasError: true, error }
  }

  public componentDidCatch(error: Error, errorInfo: ErrorInfo) {
    console.error('ErrorBoundary caught an error:', error, errorInfo)
  }

  public render() {
    if (this.state.hasError) {
      return (
        <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '400px' }}>
          <Card sx={{ maxWidth: 600 }}>
            <CardContent>
              <Stack spacing={2} alignItems="center">
                <ErrorOutlineIcon sx={{ fontSize: 64, color: 'error.main' }} />
                <Typography variant="h5">Etwas ist schiefgelaufen</Typography>
                <Typography variant="body2" color="text.secondary" align="center">
                  {this.state.error?.message || 'Ein unerwarteter Fehler ist aufgetreten.'}
                </Typography>
                <Stack direction="row" spacing={2}>
                  <Button
                    variant="contained"
                    onClick={() => {
                      this.setState({ hasError: false, error: null })
                      window.location.href = '/'
                    }}
                  >
                    Zur Startseite
                  </Button>
                  <Button
                    variant="outlined"
                    onClick={() => {
                      this.setState({ hasError: false, error: null })
                      window.location.reload()
                    }}
                  >
                    Seite neu laden
                  </Button>
                </Stack>
              </Stack>
            </CardContent>
          </Card>
        </Box>
      )
    }

    return this.props.children
  }
}

