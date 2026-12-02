import { BrowserRouter, Route, Routes } from 'react-router-dom'
import { Diseno } from './componentes/Diseno'
import { ProveedorConfirmacion } from './componentes/ProveedorConfirmacion'
import { ProveedorNotificacion } from './componentes/ProveedorNotificacion'
import { CategoriaPagina } from './paginas/CategoriaPagina'
import { ClientePagina } from './paginas/ClientePagina'
import { DetallePedidoPagina } from './paginas/DetallePedidoPagina'
import { MesaPagina } from './paginas/MesaPagina'
import { NoEncontradoPagina } from './paginas/NoEncontradoPagina'
import { NuevoPedidoPagina } from './paginas/NuevoPedidoPagina'
import { PanelPrincipalPagina } from './paginas/PanelPrincipalPagina'
import { PedidoPagina } from './paginas/PedidoPagina'
import { ProductoPagina } from './paginas/ProductoPagina'
import { ReportePagina } from './paginas/ReportePagina'

export function App() {
  return (
    <ProveedorNotificacion>
      <ProveedorConfirmacion>
        <BrowserRouter>
          <Routes>
            <Route element={<Diseno />}>
              <Route index element={<PanelPrincipalPagina />} />
              <Route path="categorias" element={<CategoriaPagina />} />
              <Route path="productos" element={<ProductoPagina />} />
              <Route path="clientes" element={<ClientePagina />} />
              <Route path="mesas" element={<MesaPagina />} />
              <Route path="pedidos" element={<PedidoPagina />} />
              <Route path="pedidos/nuevo" element={<NuevoPedidoPagina />} />
              <Route path="pedidos/:idPedido" element={<DetallePedidoPagina />} />
              <Route path="reportes" element={<ReportePagina />} />
              <Route path="*" element={<NoEncontradoPagina />} />
            </Route>
          </Routes>
        </BrowserRouter>
      </ProveedorConfirmacion>
    </ProveedorNotificacion>
  )
}
