import { createBrowserRouter } from 'react-router-dom'
import App from './App'
import OrdersList from './pages/Orders/List'
import OrderEdit from './pages/Orders/Edit'
import Simulator from './pages/Pricing/Simulator'
import AgreementsImportExport from './pages/Admin/Agreements/ImportExport'
import Dashboard from './pages/Dashboard/Index'

const router = createBrowserRouter([
  {
    path: '/',
    element: <App />,
    children: [
      { index: true, element: <OrdersList /> },
      { path: '/orders', element: <OrdersList /> },
      { path: '/orders/new', element: <OrderEdit /> },
      { path: '/orders/:id', element: <OrderEdit /> },
      { path: '/pricing/simulator', element: <Simulator /> },
      { path: '/dashboard', element: <Dashboard /> },
      { path: '/admin/agreements', element: <AgreementsImportExport /> },
    ],
  },
])

export default router


