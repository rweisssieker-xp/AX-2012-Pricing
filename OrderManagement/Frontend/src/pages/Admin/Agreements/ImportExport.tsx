import { useState } from 'react'
import { Button, Card, CardContent, Stack, Typography } from '@mui/material'
import { api } from '../../../api/client'

export default function AgreementsImportExport() {
  const [file, setFile] = useState<File | null>(null)
  const [dryRunResult, setDryRunResult] = useState<string>('')

  async function dryRun() {
    if (!file) return
    const fd = new FormData()
    fd.append('file', file)
    const res = await api.post('/api/agreements/import?dryRun=true', fd, { headers: { 'Content-Type': 'multipart/form-data' } })
    setDryRunResult(JSON.stringify(res.data))
  }

  async function doImport() {
    if (!file) return
    const fd = new FormData()
    fd.append('file', file)
    await api.post('/api/agreements/import?dryRun=false', fd, { headers: { 'Content-Type': 'multipart/form-data' } })
    setDryRunResult('Imported successfully')
  }

  return (
    <Stack spacing={2}>
      <Typography variant="h5">Agreements Import/Export</Typography>
      <Card variant="outlined"><CardContent>
        <Stack spacing={2}>
          <input type="file" accept=".csv" onChange={e => setFile(e.target.files?.[0] || null)} />
          <Stack direction="row" spacing={2}>
            <Button variant="outlined" onClick={dryRun} disabled={!file}>Dry Run</Button>
            <Button variant="contained" onClick={doImport} disabled={!file}>Import</Button>
            <Button variant="text" href="/api/agreements/export" target="_blank">Export CSV</Button>
          </Stack>
          {dryRunResult && <Typography variant="body2">{dryRunResult}</Typography>}
        </Stack>
      </CardContent></Card>
    </Stack>
  )
}


