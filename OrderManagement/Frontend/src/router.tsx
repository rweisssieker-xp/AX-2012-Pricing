import { createBrowserRouter } from 'react-router-dom'
import OrdersList from './pages/Orders/List'
import OrderEdit from './pages/Orders/Edit'

const router = createBrowserRouter([
  { path: '/', element: <OrdersList /> },
  { path: '/orders', element: <OrdersList /> },
  { path: '/orders/new', element: <OrderEdit /> },
  { path: '/orders/:id', element: <OrderEdit /> },
])

export default router


