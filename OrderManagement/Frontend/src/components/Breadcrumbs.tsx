import { Breadcrumbs, Link, Typography } from '@mui/material'
import { useLocation, Link as RouterLink } from 'react-router-dom'
import NavigateNextIcon from '@mui/icons-material/NavigateNext'

const routeLabels: Record<string, string> = {
  '/': 'Startseite',
  '/orders': 'Aufträge',
  '/orders/new': 'Neuer Auftrag',
  '/pricing/simulator': 'Preiskalkulation',
  '/dashboard': 'Dashboard',
  '/admin/agreements': 'Handelsvereinbarungen',
}

export default function AppBreadcrumbs() {
  const location = useLocation()
  const pathnames = location.pathname.split('/').filter((x) => x)

  return (
    <Breadcrumbs
      separator={<NavigateNextIcon fontSize="small" />}
      aria-label="Breadcrumb"
      sx={{ mb: 2 }}
    >
      <Link
        component={RouterLink}
        color="inherit"
        to="/"
        underline="hover"
      >
        Startseite
      </Link>
      {pathnames.map((value, index) => {
        const last = index === pathnames.length - 1
        const to = `/${pathnames.slice(0, index + 1).join('/')}`
        const label = routeLabels[to] || value

        return last ? (
          <Typography color="text.primary" key={to}>
            {label}
          </Typography>
        ) : (
          <Link
            component={RouterLink}
            color="inherit"
            to={to}
            underline="hover"
            key={to}
          >
            {label}
          </Link>
        )
      })}
    </Breadcrumbs>
  )
}
