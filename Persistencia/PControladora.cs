using Aurora.Dominio;

namespace Aurora.Persistencia
{
    public class PControladora
    {
        #region "Clientes"
        public List<Cliente> ListaClientes()
        {
            return new PCliente().ListaClientes();
        }
        public bool AltaCliente(Cliente mCliente)
        {
            return new PCliente().Alta(mCliente);
        }
        public bool ModificarCliente(Cliente mCliente)
        {
            return new PCliente().Modificar(mCliente);
        }
        public bool DesactivarCliente(int pId)
        {
            return new PCliente().Desactivar(pId);
        }
        public int ProximoClienteId()
        {
            return new PCliente().ProximoId();
        }
        #endregion

        #region "Depositos"
        public List<Deposito> ListaDepositos()
        {
            return new PDeposito().ListaDepositos();
        }
        public bool AltaDeposito(Deposito mDeposito)
        {
            return new PDeposito().Alta(mDeposito);
        }
        public bool BajaDeposito(int pId)
        {
            return new PDeposito().Baja(pId);
        }
        public bool ModificarDeposito(Deposito mDeposito)
        {
            return new PDeposito().Modificar(mDeposito);
        }
        public int ProximoDepositoId()
        {
            return new PDeposito().ProximoId();
        }
        #endregion

        #region "TiposEquipamiento"
        public List<TipoEquipamiento> ListaTiposEquipamiento()
        {
            return new PTipoEquipamiento().ListaTipos();
        }
        public bool AltaTipoEquipamiento(TipoEquipamiento mTipo)
        {
            return new PTipoEquipamiento().Alta(mTipo);
        }
        public bool BajaTipoEquipamiento(int pId)
        {
            return new PTipoEquipamiento().Baja(pId);
        }
        public bool ModificarTipoEquipamiento(TipoEquipamiento mTipo)
        {
            return new PTipoEquipamiento().Modificar(mTipo);
        }
        public int ProximoTipoEquipamientoId()
        {
            return new PTipoEquipamiento().ProximoId();
        }
        #endregion

        #region "Unidades"
        public List<UnidadEquipamiento> ListaUnidades()
        {
            return new PUnidadEquipamiento().ListaUnidades();
        }
        public bool AltaUnidad(UnidadEquipamiento mUnidad)
        {
            return new PUnidadEquipamiento().Alta(mUnidad);
        }
        public bool BajaUnidad(int pId)
        {
            return new PUnidadEquipamiento().Baja(pId);
        }
        public bool ModificarUnidad(UnidadEquipamiento mUnidad)
        {
            return new PUnidadEquipamiento().Modificar(mUnidad);
        }
        public int ProximoUnidadId()
        {
            return new PUnidadEquipamiento().ProximoId();
        }
        #endregion

        #region "Solicitudes"
        public List<SolicitudAlquiler> ListaSolicitudes()
        {
            return new PSolicitud().ListaSolicitudes();
        }
        public bool AltaEvento(Evento mEvento)
        {
            return new PEvento().Alta(mEvento);
        }
        public bool AltaSolicitud(SolicitudAlquiler mSolicitud)
        {
            return new PSolicitud().Alta(mSolicitud);
        }
        public int ProximoEventoId()
        {
            return new PEvento().ProximoId();
        }
        public int ProximoSolicitudId()
        {
            return new PSolicitud().ProximoId();
        }
        public int ProximoLineaSolicitudId()
        {
            return new PSolicitud().ProximoIdLinea();
        }
        public bool CambiarEstadoSolicitud(int pId, string pEstado)
        {
            return new PSolicitud().CambiarEstado(pId, pEstado);
        }
        public bool ModificarSolicitud(SolicitudAlquiler mSolicitud)
        {
            return new PSolicitud().Modificar(mSolicitud);
        }
        #endregion

        #region "Contrataciones"
        public List<Contratacion> ListaContrataciones()
        {
            return new PContratacion().ListaContrataciones();
        }
        public bool AltaContratacion(Contratacion mContratacion)
        {
            return new PContratacion().Alta(mContratacion);
        }
        public int ProximaContratacionId()
        {
            return new PContratacion().ProximoId();
        }
        public int ProximaLineaContratacionId()
        {
            return new PContratacion().ProximoIdLinea();
        }
        public bool SustituirUnidad(int pIdLinea, int pIdUnidadVieja, int pIdUnidadNueva)
        {
            return new PContratacion().SustituirUnidad(pIdLinea, pIdUnidadVieja, pIdUnidadNueva);
        }
        #endregion

        #region "Devoluciones"
        public List<Devolucion> ListaDevoluciones()
        {
            return new PDevolucion().ListaDevoluciones();
        }
        public bool AltaDevolucion(Devolucion mDevolucion)
        {
            return new PDevolucion().Alta(mDevolucion);
        }
        public int ProximoDevolucionId()
        {
            return new PDevolucion().ProximoId();
        }
        public int ProximoDetalleDevolucionId()
        {
            return new PDevolucion().ProximoIdDetalle();
        }
        #endregion

        #region "Pagos"
        public List<Pago> ListaPagos()
        {
            return new PPago().ListaPagos();
        }
        public bool AltaPago(Pago mPago)
        {
            return new PPago().Alta(mPago);
        }
        public int ProximoPagoId()
        {
            return new PPago().ProximoId();
        }
        #endregion
    }
}
