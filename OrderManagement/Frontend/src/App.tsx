import { useState } from 'react'
import { AppBar, Box, Container, Drawer, IconButton, List, ListItem, ListItemButton, ListItemIcon, ListItemText, Toolbar, Typography } from '@mui/material'
import MenuIcon from '@mui/icons-material/Menu'
import ShoppingCartIcon from '@mui/icons-material/ShoppingCart'
import CalculateIcon from '@mui/icons-material/Calculate'
import DashboardIcon from '@mui/icons-material/Dashboard'
import AdminPanelSettingsIcon from '@mui/icons-material/AdminPanelSettings'
import { Outlet, useNavigate, useLocation } from 'react-router-dom'
import { LanguageSwitch, useI18n } from './i18n/I18nProvider'

const drawerWidth = 240

function NavigationContent() {
  const navigate = useNavigate()
  const location = useLocation()
  const { t } = useI18n()

  const menuItems = [
    { text: t('nav.orders'), icon: <ShoppingCartIcon />, path: '/orders' },
    { text: t('nav.pricing'), icon: <CalculateIcon />, path: '/pricing/simulator' },
    { text: t('nav.dashboard'), icon: <DashboardIcon />, path: '/dashboard' },
    { text: t('nav.admin'), icon: <AdminPanelSettingsIcon />, path: '/admin/agreements' },
  ]

  return (
    <List>
      {menuItems.map((item) => (
        <ListItem key={item.path} disablePadding>
          <ListItemButton
            selected={location.pathname === item.path || (item.path === '/orders' && location.pathname.startsWith('/orders'))}
            onClick={() => navigate(item.path)}
          >
            <ListItemIcon>{item.icon}</ListItemIcon>
            <ListItemText primary={item.text} />
          </ListItemButton>
        </ListItem>
      ))}
    </List>
  )
}

export default function App() {
  const [drawerOpen, setDrawerOpen] = useState(false)
  const { t } = useI18n()

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <AppBar position="static">
        <Toolbar>
          <IconButton
            size="large"
            edge="start"
            color="inherit"
            sx={{ mr: 2 }}
            onClick={() => setDrawerOpen(true)}
          >
            <MenuIcon />
          </IconButton>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            {t('app.title')}
          </Typography>
          <LanguageSwitch />
        </Toolbar>
      </AppBar>
      <Drawer
        anchor="left"
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
      >
        <Box sx={{ width: drawerWidth, pt: 2 }}>
          <NavigationContent />
        </Box>
      </Drawer>
      <Container maxWidth="lg" sx={{ py: 3, flexGrow: 1 }}>
        <Outlet />
      </Container>
    </Box>
  )
}


