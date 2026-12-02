using Aurora.Persistencia;

namespace Aurora.Dominio
{
    public class Controladora
    {
        private PControladora Persistencia;
        private static List<Cliente> aListaClientes = new List<Cliente>();
        private static List<Deposito> aListaDepositos = new List<Deposito>();
        private static List<TipoEquipamiento> aListaTiposEquipamiento = new List<TipoEquipamiento>();
        private static List<UnidadEquipamiento> aListaUnidades = new List<UnidadEquipamiento>();
        private static List<SolicitudAlquiler> aListaSolicitudes = new List<SolicitudAlquiler>();
        private static List<LineaSolicitud> aListaLineasSolicitud = new List<LineaSolicitud>();
        private static List<Contratacion> aListaContrataciones = new List<Contratacion>();
        private static List<Devolucion> aListaDevoluciones = new List<Devolucion>();
        private static List<Pago> aListaPagos = new List<Pago>();

        public Controladora()
        {
            Persistencia = new PControladora();
        }
        public void CargarListas()
        {
            ListarClientes();
            ListarDepositos();
            ListarTiposEquipamiento();
            ListarUnidades();
            ListarSolicitudes();
            ListarContrataciones();
        }

        #region Clientes

        public List<Cliente> ListarClientes()
        {
            aListaClientes = Persistencia.ListaClientes();
            return aListaClientes;
        }

        public Cliente BuscarCliente(int pId)
        {
            foreach (Cliente unCliente in aListaClientes)
            {
                if (unCliente.Id == pId)
                {
                    return unCliente;
                }
            }
            return null;
        }

        public bool AltaCliente(Cliente pCliente)
        {
            Cliente ComparoCliente = BuscarCliente(pCliente.Id);
            if (ComparoCliente == null)
            {
                if (Persistencia.AltaCliente(pCliente))
                {
                    aListaClientes.Add(pCliente);
                    return true;
                }
            }
            return false;
        }

        public bool ModificarCliente(int pId, string pTipo, string pNombre, string pDocumento, string pTelefono, string pEmail, string pDireccion)
        {
            Cliente ClienteAModificar = BuscarCliente(pId);
            if (ClienteAModificar != null)
            {
                ClienteAModificar.Tipo = pTipo;
                ClienteAModificar.Nombre = pNombre;
                ClienteAModificar.Documento = pDocumento;
                ClienteAModificar.Telefono = pTelefono;
                ClienteAModificar.Email = pEmail;
                ClienteAModificar.Direccion = pDireccion;
                return Persistencia.ModificarCliente(ClienteAModificar);
            }
            return false;
        }

        public bool DesactivarCliente(int pId)
        {
            Cliente ClienteADesactivar = BuscarCliente(pId);
            if (ClienteADesactivar != null)
            {
                if (Persistencia.DesactivarCliente(pId))
                {
                    ClienteADesactivar.Activo = false;
                    return true;
                }
            }
            return false;
        }
        public int ProximoIdCliente()
        {
            return Persistencia.ProximoClienteId();
        }

        #endregion

        #region Depositos

        public List<Deposito> ListarDepositos()
        {
            aListaDepositos = Persistencia.ListaDepositos();
            return aListaDepositos;
        }

        public Deposito BuscarDeposito(int pId)
        {
            foreach (Deposito unDeposito in aListaDepositos)
            {
                if (unDeposito.Id == pId)
                {
                    return unDeposito;
                }
            }
            return null;
        }

        public bool AltaDeposito(Deposito pDeposito)
        {
            Deposito ComparoDeposito = BuscarDeposito(pDeposito.Id);
            if (ComparoDeposito == null)
            {
                if (Persistencia.AltaDeposito(pDeposito))
                {
                    aListaDepositos.Add(pDeposito);
                    return true;
                }
            }
            return false;
        }

        public bool BajaDeposito(int pId)
        {
            Deposito DepositoAEliminar = BuscarDeposito(pId);
            if (DepositoAEliminar != null)
            {
                foreach (TipoEquipamiento unTipo in ListarTiposEquipamiento())
                {
                    if (unTipo.Deposito.Id == pId)
                    {
                        return false;
                    }
                }
                foreach (UnidadEquipamiento unaUnidad in ListarUnidades())
                {
                    if (unaUnidad.Deposito.Id == pId)
                    {
                        return false;
                    }
                }
                if (Persistencia.BajaDeposito(pId))
                {
                    aListaDepositos.Remove(DepositoAEliminar);
                    return true;
                }
            }
            return false;
        }

        public bool ModificarDeposito(int pId, string pNombre, string pDireccion)
        {
            Deposito DepositoAModificar = BuscarDeposito(pId);
            if (DepositoAModificar != null)
            {
                DepositoAModificar.Nombre = pNombre;
                DepositoAModificar.Direccion = pDireccion;
                return Persistencia.ModificarDeposito(DepositoAModificar);
            }
            return false;
        }
        public int ProximoIdDeposito()
        {
            return Persistencia.ProximoDepositoId();
        }

        #endregion

        #region TiposEquipamiento

        public List<TipoEquipamiento> ListarTiposEquipamiento()
        {
            aListaTiposEquipamiento = Persistencia.ListaTiposEquipamiento();
            return aListaTiposEquipamiento;
        }

        public TipoEquipamiento BuscarTipoEquipamiento(int pId)
        {
            foreach (TipoEquipamiento unTipo in aListaTiposEquipamiento)
            {
                if (unTipo.Id == pId)
                {
                    return unTipo;
                }
            }
            return null;
        }

        public bool AltaTipoEquipamiento(TipoEquipamiento pTipo)
        {
            TipoEquipamiento ComparoTipo = BuscarTipoEquipamiento(pTipo.Id);
            if (ComparoTipo == null)
            {
                if (Persistencia.AltaTipoEquipamiento(pTipo))
                {
                    aListaTiposEquipamiento.Add(pTipo);
                    return true;
                }
            }
            return false;
        }

        public bool BajaTipoEquipamiento(int pId)
        {
            TipoEquipamiento TipoAEliminar = BuscarTipoEquipamiento(pId);
            if (TipoAEliminar != null)
            {
                foreach (UnidadEquipamiento unaUnidad in ListarUnidades())
                {
                    if (unaUnidad.Tipo.Id == pId)
                    {
                        return false;
                    }
                }
                if (Persistencia.BajaTipoEquipamiento(pId))
                {
                    aListaTiposEquipamiento.Remove(TipoAEliminar);
                    return true;
                }
            }
            return false;
        }

        public bool ModificarTipoEquipamiento(int pId, string pNombre, string pDescripcion, string pCaracteristicas, decimal pPrecioAlquiler, Deposito pDeposito)
        {
            TipoEquipamiento TipoAModificar = BuscarTipoEquipamiento(pId);
            if (TipoAModificar != null)
            {
                TipoAModificar.Nombre = pNombre;
                TipoAModificar.Descripcion = pDescripcion;
                TipoAModificar.Caracteristicas = pCaracteristicas;
                TipoAModificar.PrecioAlquiler = pPrecioAlquiler;
                TipoAModificar.Deposito = pDeposito;
                return Persistencia.ModificarTipoEquipamiento(TipoAModificar);
            }
            return false;
        }
        public int ProximoIdTipoEquipamiento()
        {
            return Persistencia.ProximoTipoEquipamientoId();
        }

        #endregion

        #region Unidades

        public List<string> ListarEstados()
        {
            List<string> Estados = new List<string>();
            Estados.Add("Disponible");
            Estados.Add("Reservado");
            Estados.Add("En preparación");
            Estados.Add("Alquilado");
            Estados.Add("En mantenimiento");
            Estados.Add("Fuera de servicio");
            return Estados;
        }

        public List<UnidadEquipamiento> ListarUnidades()
        {
            aListaUnidades = Persistencia.ListaUnidades();
            return aListaUnidades;
        }

        public UnidadEquipamiento BuscarUnidad(int pId)
        {
            foreach (UnidadEquipamiento unaUnidad in aListaUnidades)
            {
                if (unaUnidad.Id == pId)
                {
                    return unaUnidad;
                }
            }
            return null;
        }

        public UnidadEquipamiento BuscarUnidadPorIdentificador(string pIdentificador)
        {
            foreach (UnidadEquipamiento unaUnidad in aListaUnidades)
            {
                if (unaUnidad.Identificador == pIdentificador)
                {
                    return unaUnidad;
                }
            }
            return null;
        }

        public bool AltaUnidad(UnidadEquipamiento pUnidad)
        {
            UnidadEquipamiento ComparoUnidad = BuscarUnidad(pUnidad.Id);
            if (ComparoUnidad == null)
            {
                if (Persistencia.AltaUnidad(pUnidad))
                {
                    aListaUnidades.Add(pUnidad);
                    return true;
                }
            }
            return false;
        }

        public bool BajaUnidad(int pId)
        {
            UnidadEquipamiento UnidadAEliminar = BuscarUnidad(pId);
            if (UnidadAEliminar != null)
            {
                if (Persistencia.BajaUnidad(pId))
                {
                    aListaUnidades.Remove(UnidadAEliminar);
                    return true;
                }
            }
            return false;
        }

        public bool ModificarUnidad(int pId, string pIdentificador, string pEstado, TipoEquipamiento pTipo, Deposito pDeposito)
        {
            UnidadEquipamiento UnidadAModificar = BuscarUnidad(pId);
            if (UnidadAModificar != null)
            {
                UnidadAModificar.Identificador = pIdentificador;
                UnidadAModificar.Estado = pEstado;
                UnidadAModificar.Tipo = pTipo;
                UnidadAModificar.Deposito = pDeposito;
                return Persistencia.ModificarUnidad(UnidadAModificar);
            }
            return false;
        }
        public int ProximoIdUnidad()
        {
            return Persistencia.ProximoUnidadId();
        }

        #endregion

        #region Solicitudes

        public int ProximoIdEvento()
        {
            return Persistencia.ProximoEventoId();
        }

        public int ProximoIdSolicitud()
        {
            return Persistencia.ProximoSolicitudId();
        }

        public List<SolicitudAlquiler> ListarSolicitudes()
        {
            aListaSolicitudes = Persistencia.ListaSolicitudes();
            return aListaSolicitudes;
        }

        public SolicitudAlquiler BuscarSolicitud(int pId)
        {
            foreach (SolicitudAlquiler unaSolicitud in aListaSolicitudes)
            {
                if (unaSolicitud.Id == pId)
                {
                    return unaSolicitud;
                }
            }
            return null;
        }

        public bool AltaSolicitud(SolicitudAlquiler pSolicitud)

        {
            SolicitudAlquiler ComparoSolicitud = BuscarSolicitud(pSolicitud.Id);
            if (ComparoSolicitud == null)
            {
                if (Persistencia.AltaEvento(pSolicitud.Evento))
                {
                    if (Persistencia.AltaSolicitud(pSolicitud))
                    {
                        aListaSolicitudes.Add(pSolicitud);
                        LimpiarLineasSolicitud();
                        return true;
                    }
                }
            }
            return false;
        }
        public int ProximoIdLinea()
        {
            return Persistencia.ProximoLineaSolicitudId();
        }

        public List<LineaSolicitud> ListarLineasSolicitud()
        {
            return aListaLineasSolicitud;
        }

        public bool AltaLineaSolicitud(LineaSolicitud pLinea)
        {
            aListaLineasSolicitud.Add(pLinea);
            return true;
        }

        public bool QuitarLineaSolicitud(int pId)
        {
            foreach (LineaSolicitud unaLinea in aListaLineasSolicitud)
            {
                if (unaLinea.Id == pId)
                {
                    aListaLineasSolicitud.Remove(unaLinea);
                    return true;
                }
            }
            return false;
        }

        public void LimpiarLineasSolicitud()
        {
            aListaLineasSolicitud.Clear();
        }
        public bool CambiarEstadoSolicitud(int pId, string pEstado)
        {
            SolicitudAlquiler unaSolicitud = BuscarSolicitud(pId);
            if (unaSolicitud != null)
            {
                bool Permitido = false;

                if (unaSolicitud.Estado == "Pendiente")
                {
                    if (pEstado == "Aceptada" || pEstado == "Rechazada" || pEstado == "Cancelada")
                    {
                        Permitido = true;
                    }
                }
                if (unaSolicitud.Estado == "Aceptada")
                {
                    if (pEstado == "Cancelada" || pEstado == "Finalizada")
                    {
                        Permitido = true;
                    }
                }
            

                if (Permitido)
                {
                    if (Persistencia.CambiarEstadoSolicitud(pId, pEstado))
                    {
                        unaSolicitud.Estado = pEstado;
                        return true;
                    }
                }
            }
            return false;
        }
        public int CantidadDisponible(int pIdTipo)
        {
            int Cantidad = 0;
            foreach (UnidadEquipamiento unaUnidad in ListarUnidades())
            {
                if (unaUnidad.Tipo.Id == pIdTipo && unaUnidad.Estado == "Disponible")
                {
                    Cantidad += 1;
                }
            }
            return Cantidad;
        }

        public int CantidadComprometida(int pIdTipo, SolicitudAlquiler pSolicitud)
        {
            int Cantidad = 0;
            foreach (SolicitudAlquiler otraSolicitud in aListaSolicitudes)
            {
                if (otraSolicitud.Id != pSolicitud.Id && otraSolicitud.Estado == "Aceptada")
                {
                    if (pSolicitud.Evento.FechaHoraInicio() < otraSolicitud.Evento.FechaHoraFin()
                        && otraSolicitud.Evento.FechaHoraInicio() < pSolicitud.Evento.FechaHoraFin())
                    {
                        foreach (LineaSolicitud unaLinea in otraSolicitud.Lineas)
                        {
                            if (unaLinea.Tipo.Id == pIdTipo)
                            {
                                Cantidad += unaLinea.Cantidad;
                            }
                        }
                    }
                }
            }
            return Cantidad;
        }

        public string VerificarDisponibilidad(SolicitudAlquiler pSolicitud)
        {
            foreach (LineaSolicitud unaLinea in pSolicitud.Lineas)
            {
                int Libres = CantidadDisponible(unaLinea.Tipo.Id) - CantidadComprometida(unaLinea.Tipo.Id, pSolicitud);
                if (Libres < unaLinea.Cantidad)
                {
                    if (Libres < 0)
                    {
                        Libres = 0;
                    }
                    return "No hay disponibilidad de " + unaLinea.Tipo.Nombre + ": se piden " + unaLinea.Cantidad + " y hay " + Libres + " para esa fecha y horario.";
                }
            }
            return "";
        }
        public string ModificarSolicitud(int pId, Cliente pCliente, string pNombre, DateTime pFecha, string pUbicacion, TimeSpan pHoraInicio, TimeSpan pHoraFin, int pCantAsistentes, List<LineaSolicitud> pLineas)
        {
            SolicitudAlquiler unaSolicitud = BuscarSolicitud(pId);
            if (unaSolicitud == null)
            {
                return "La solicitud no existe";
            }
            if (unaSolicitud.Estado != "Pendiente")
            {
                return "Solo se pueden modificar solicitudes Pendientes";
            }
            if (!pLineas.Any())
            {
                return "Debe agregar al menos un Tipo de equipamiento a la solicitud";
            }

            Evento unEvento = new Evento(unaSolicitud.Evento.Id, pNombre, pFecha, pUbicacion, pHoraInicio, pHoraFin, pCantAsistentes);
            SolicitudAlquiler SolicitudNueva = new SolicitudAlquiler(pId, unaSolicitud.Fecha, unaSolicitud.Estado, pCliente, unEvento);
            SolicitudNueva.Lineas = pLineas;

            if (Persistencia.ModificarSolicitud(SolicitudNueva))
            {
                unaSolicitud.Cliente = pCliente;
                unaSolicitud.Evento = unEvento;
                unaSolicitud.Lineas = pLineas;
                return "";
            }
            return "No se pudo modificar la solicitud";
        }

        #endregion

        #region Contrataciones

        public List<Contratacion> ListarContrataciones()
        {
            aListaContrataciones = Persistencia.ListaContrataciones();
            return aListaContrataciones;
        }

        public Contratacion BuscarContratacion(int pId)
        {
            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (unaContratacion.Id == pId)
                {
                    return unaContratacion;
                }
            }
            return null;
        }

        public bool UnidadLibre(int pIdUnidad, DateTime pInicio, DateTime pFin)
        {
            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (unaContratacion.Solicitud.Estado == "Aceptada")
                {
                    if (pInicio < unaContratacion.FechaFin && unaContratacion.FechaInicio < pFin)
                    {
                        foreach (LineaContratacion unaLinea in unaContratacion.Lineas)
                        {
                            foreach (UnidadEquipamiento unaUnidad in unaLinea.Unidades)
                            {
                                if (unaUnidad.Id == pIdUnidad)
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        public string AceptarSolicitud(int pId)
        {
            SolicitudAlquiler unaSolicitud = BuscarSolicitud(pId);
            if (unaSolicitud == null)
            {
                return "La solicitud no existe";
            }
            if (unaSolicitud.Estado != "Pendiente")
            {
                return "Solo se pueden aceptar solicitudes Pendientes";
            }

            string Faltante = VerificarDisponibilidad(unaSolicitud);
            if (Faltante != "")
            {
                return Faltante;
            }

            DateTime Inicio = unaSolicitud.Evento.FechaHoraInicio();
            DateTime Fin = unaSolicitud.Evento.FechaHoraFin();

            ListarContrataciones();
            List<UnidadEquipamiento> Unidades = ListarUnidades();

            Contratacion unaContratacion = new Contratacion(Persistencia.ProximaContratacionId(), DateTime.Today, Inicio, Fin, 0, unaSolicitud);
            int idLinea = Persistencia.ProximaLineaContratacionId();

            foreach (LineaSolicitud unaLineaSolicitud in unaSolicitud.Lineas)
            {
                decimal Importe = unaLineaSolicitud.Tipo.PrecioAlquiler * unaLineaSolicitud.Cantidad;
                LineaContratacion unaLinea = new LineaContratacion(idLinea, unaLineaSolicitud.Tipo, unaLineaSolicitud.Cantidad, Importe);
                idLinea += 1;

                foreach (UnidadEquipamiento unaUnidad in Unidades)
                {
                    if (unaLinea.Unidades.Count < unaLinea.Cantidad)
                    {
                        if (unaUnidad.Tipo.Id == unaLinea.Tipo.Id && unaUnidad.Estado == "Disponible" && UnidadLibre(unaUnidad.Id, Inicio, Fin))
                        {
                            unaLinea.Unidades.Add(unaUnidad);
                        }
                    }
                }

                if (unaLinea.Unidades.Count < unaLinea.Cantidad)
                {
                    return "No hay unidades libres de " + unaLinea.Tipo.Nombre + " para asignar";
                }

                unaContratacion.Lineas.Add(unaLinea);
                unaContratacion.ImporteTotal += Importe;
            }

            if (!Persistencia.AltaContratacion(unaContratacion))
            {
                return "No se pudo generar la contratación";
            }
            aListaContrataciones.Add(unaContratacion);

            if (!CambiarEstadoSolicitud(pId, "Aceptada"))
            {
                return "Se generó la contratación pero no se pudo cambiar el estado de la solicitud";
            }
            return "";
        }
        public List<UnidadEquipamiento> UnidadesParaSustituir(Contratacion pContratacion, LineaContratacion pLinea)
        {
            List<UnidadEquipamiento> Candidatas = new List<UnidadEquipamiento>();
            foreach (UnidadEquipamiento unaUnidad in ListarUnidades())
            {
                if (unaUnidad.Tipo.Id == pLinea.Tipo.Id && unaUnidad.Estado == "Disponible"
                    && UnidadLibre(unaUnidad.Id, pContratacion.FechaInicio, pContratacion.FechaFin))
                {
                    Candidatas.Add(unaUnidad);
                }
            }
            return Candidatas;
        }

        public string SustituirUnidad(int pIdContratacion, int pIdLinea, int pIdUnidadVieja, int pIdUnidadNueva, string pEstadoViejo)
        {
            Contratacion unaContratacion = BuscarContratacion(pIdContratacion);
            if (unaContratacion == null)
            {
                return "La contratación no existe";
            }
            if (unaContratacion.Solicitud.Estado != "Aceptada")
            {
                return "Solo se pueden sustituir unidades de contrataciones vigentes";
            }

            LineaContratacion unaLinea = null;
            foreach (LineaContratacion otraLinea in unaContratacion.Lineas)
            {
                if (otraLinea.Id == pIdLinea)
                {
                    unaLinea = otraLinea;
                }
            }
            if (unaLinea == null)
            {
                return "La línea no existe";
            }

            UnidadEquipamiento UnidadVieja = null;
            foreach (UnidadEquipamiento unaUnidad in unaLinea.Unidades)
            {
                if (unaUnidad.Id == pIdUnidadVieja)
                {
                    UnidadVieja = unaUnidad;
                }
            }
            if (UnidadVieja == null)
            {
                return "La unidad a sustituir no pertenece a esta línea";
            }

            UnidadEquipamiento UnidadNueva = BuscarUnidad(pIdUnidadNueva);
            if (UnidadNueva == null || UnidadNueva.Tipo.Id != unaLinea.Tipo.Id)
            {
                return "La unidad nueva no es válida para este tipo de equipamiento";
            }
            if (UnidadNueva.Estado != "Disponible" || !UnidadLibre(UnidadNueva.Id, unaContratacion.FechaInicio, unaContratacion.FechaFin))
            {
                return "La unidad nueva no está disponible para esas fechas";
            }

            if (!Persistencia.SustituirUnidad(pIdLinea, pIdUnidadVieja, pIdUnidadNueva))
            {
                return "No se pudo sustituir la unidad";
            }

            if (!ModificarUnidad(UnidadVieja.Id, UnidadVieja.Identificador, pEstadoViejo, UnidadVieja.Tipo, UnidadVieja.Deposito))
            {
                return "Se sustituyó la unidad pero no se pudo cambiar el estado de la unidad anterior";
            }
            return "";
        }

        #endregion

        #region Devoluciones

        public List<string> ListarEstadosDevolucion()
        {
            List<string> Estados = new List<string>();
            Estados.Add("Correcta");
            Estados.Add("Con daños");
            Estados.Add("Faltante");
            Estados.Add("Requiere mantenimiento");
            return Estados;
        }

        public string EstadoUnidadSegunDevolucion(string pEstadoDevolucion)
        {
            if (pEstadoDevolucion == "Correcta")
            {
                return "Disponible";
            }
            if (pEstadoDevolucion == "Requiere mantenimiento")
            {
                return "En mantenimiento";
            }
            return "Fuera de servicio";
        }

        public List<Devolucion> ListarDevoluciones()
        {
            aListaDevoluciones = Persistencia.ListaDevoluciones();
            return aListaDevoluciones;
        }

        public Devolucion BuscarDevolucionDeContratacion(int pIdContratacion)
        {
            foreach (Devolucion unaDevolucion in aListaDevoluciones)
            {
                if (unaDevolucion.Contratacion.Id == pIdContratacion)
                {
                    return unaDevolucion;
                }
            }
            return null;
        }

        public decimal CargosAdicionales(Devolucion pDevolucion)
        {
            decimal Total = 0;
            foreach (DetalleDevolucion unDetalle in pDevolucion.Detalles)
            {
                Total += unDetalle.CargoAdicional;
            }
            return Total;
        }

        public int ProximoIdDevolucion()
        {
            return Persistencia.ProximoDevolucionId();
        }

        public int ProximoIdDetalleDevolucion()
        {
            return Persistencia.ProximoDetalleDevolucionId();
        }

        public string RegistrarDevolucion(Devolucion pDevolucion)
        {
            ListarContrataciones();
            ListarDevoluciones();
            ListarUnidades();
            ListarSolicitudes();

            Contratacion unaContratacion = BuscarContratacion(pDevolucion.Contratacion.Id);
            if (unaContratacion == null)
            {
                return "La contratación no existe";
            }
            if (unaContratacion.Solicitud.Estado != "Aceptada")
            {
                return "Solo se puede registrar la devolución de contrataciones vigentes";
            }
            if (BuscarDevolucionDeContratacion(unaContratacion.Id) != null)
            {
                return "La contratación ya tiene una devolución registrada";
            }

            foreach (DetalleDevolucion unDetalle in pDevolucion.Detalles)
            {
                if (unDetalle.CargoAdicional < 0)
                {
                    return "El cargo adicional no puede ser negativo";
                }
                if (unDetalle.Estado == "Correcta" && unDetalle.CargoAdicional > 0)
                {
                    return "Una unidad devuelta correctamente no puede tener cargo adicional";
                }
            }

            if (!Persistencia.AltaDevolucion(pDevolucion))
            {
                return "No se pudo registrar la devolución";
            }
            aListaDevoluciones.Add(pDevolucion);

            foreach (DetalleDevolucion unDetalle in pDevolucion.Detalles)
            {
                string NuevoEstado = EstadoUnidadSegunDevolucion(unDetalle.Estado);
                if (!ModificarUnidad(unDetalle.Unidad.Id, unDetalle.Unidad.Identificador, NuevoEstado, unDetalle.Unidad.Tipo, unDetalle.Unidad.Deposito))
                {
                    return "Se registró la devolución pero no se pudo actualizar el estado de " + unDetalle.Unidad.Identificador;
                }
            }

            CambiarEstadoSolicitud(unaContratacion.Solicitud.Id, "Finalizada");
            return "";
        }

        #endregion

        #region Pagos

        public List<Pago> ListarPagos()
        {
            aListaPagos = Persistencia.ListaPagos();
            return aListaPagos;
        }

        public Pago BuscarPagoDeContratacion(int pIdContratacion)
        {
            foreach (Pago unPago in aListaPagos)
            {
                if (unPago.Contratacion.Id == pIdContratacion)
                {
                    return unPago;
                }
            }
            return null;
        }

        public string RegistrarPago(int pIdContratacion)
        {
            ListarContrataciones();
            ListarDevoluciones();
            ListarPagos();

            Contratacion unaContratacion = BuscarContratacion(pIdContratacion);
            if (unaContratacion == null)
            {
                return "La contratación no existe";
            }

            Devolucion unaDevolucion = BuscarDevolucionDeContratacion(pIdContratacion);
            if (unaDevolucion == null)
            {
                return "Debe registrar la devolución antes de registrar el pago";
            }
            if (BuscarPagoDeContratacion(pIdContratacion) != null)
            {
                return "La contratación ya fue pagada";
            }

            decimal Importe = unaContratacion.ImporteTotal + CargosAdicionales(unaDevolucion);
            Pago unPago = new Pago(Persistencia.ProximoPagoId(), DateTime.Today, Importe, unaContratacion);

            if (!Persistencia.AltaPago(unPago))
            {
                return "No se pudo registrar el pago";
            }
            aListaPagos.Add(unPago);
            return "";
        }

        #endregion

        #region Reportes

        private bool ContratacionVigente(Contratacion pContratacion)
        {
            return pContratacion.Solicitud.Estado == "Aceptada" || pContratacion.Solicitud.Estado == "Finalizada";
        }

        public List<Contratacion> ListarContratacionesXTipo(int pIdTipo)
        {
            List<Contratacion> aListaContratacionesXTipo = new List<Contratacion>();

            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (ContratacionVigente(unaContratacion))
                {
                    foreach (LineaContratacion unaLinea in unaContratacion.Lineas)
                    {
                        if (unaLinea.Tipo.Id == pIdTipo)
                        {
                            aListaContratacionesXTipo.Add(unaContratacion);
                        }
                    }
                }
            }
            return aListaContratacionesXTipo;
        }

        public List<Contratacion> ListarContratacionesComprometidas(int pIdTipo, DateTime pFechaDesde, DateTime pFechaHasta)
        {
            List<Contratacion> aListaComprometidas = new List<Contratacion>();

            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (unaContratacion.Solicitud.Estado == "Aceptada"
                    && unaContratacion.FechaInicio < pFechaHasta.AddDays(1)
                    && unaContratacion.FechaFin >= pFechaDesde)
                {
                    foreach (LineaContratacion unaLinea in unaContratacion.Lineas)
                    {
                        if (unaLinea.Tipo.Id == pIdTipo)
                        {
                            aListaComprometidas.Add(unaContratacion);
                        }
                    }
                }
            }
            return aListaComprometidas;
        }

        public List<Contratacion> ListarContratacionesXCliente(int pIdCliente, DateTime pFechaDesde, DateTime pFechaHasta)
        {
            List<Contratacion> aListaContratacionesXCliente = new List<Contratacion>();

            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (ContratacionVigente(unaContratacion)
                    && unaContratacion.Solicitud.Cliente.Id == pIdCliente
                    && unaContratacion.FechaInicio >= pFechaDesde
                    && unaContratacion.FechaInicio < pFechaHasta.AddDays(1))
                {
                    aListaContratacionesXCliente.Add(unaContratacion);
                }
            }
            return aListaContratacionesXCliente;
        }

        public List<Contratacion> ListarContratacionesXPago(string pFiltro)
        {
            List<Contratacion> aListaContratacionesXPago = new List<Contratacion>();

            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (ContratacionVigente(unaContratacion))
                {
                    bool Pagada = BuscarPagoDeContratacion(unaContratacion.Id) != null;
                    if (pFiltro == "Todas" || (pFiltro == "Pagadas" && Pagada) || (pFiltro == "Pendientes" && !Pagada))
                    {
                        aListaContratacionesXPago.Add(unaContratacion);
                    }
                }
            }
            return aListaContratacionesXPago;
        }

        public decimal CargosDeContratacion(int pIdContratacion)
        {
            Devolucion unaDevolucion = BuscarDevolucionDeContratacion(pIdContratacion);
            if (unaDevolucion != null)
            {
                return CargosAdicionales(unaDevolucion);
            }
            return 0;
        }

        public decimal ImportePagado(int pIdContratacion)
        {
            Pago unPago = BuscarPagoDeContratacion(pIdContratacion);
            if (unPago != null)
            {
                return unPago.Importe;
            }
            return 0;
        }

        public bool DetalleCoincide(DetalleDevolucion pDetalle, int pIdTipo, string pIncidencia)
        {
            bool EsIncidencia = pDetalle.Estado == "Con daños" || pDetalle.Estado == "Faltante";
            if (!EsIncidencia)
            {
                return false;
            }
            if (pIdTipo != 0 && pDetalle.Unidad.Tipo.Id != pIdTipo)
            {
                return false;
            }
            if (pIncidencia != "Todas" && pDetalle.Estado != pIncidencia)
            {
                return false;
            }
            return true;
        }

        public List<Devolucion> ListarDevolucionesConIncidencias(int pIdTipo, string pIncidencia)
        {
            List<Devolucion> aListaDevolucionesConIncidencias = new List<Devolucion>();

            foreach (Devolucion unaDevolucion in aListaDevoluciones)
            {
                bool Coincide = false;
                foreach (DetalleDevolucion unDetalle in unaDevolucion.Detalles)
                {
                    if (DetalleCoincide(unDetalle, pIdTipo, pIncidencia))
                    {
                        Coincide = true;
                    }
                }
                if (Coincide)
                {
                    aListaDevolucionesConIncidencias.Add(unaDevolucion);
                }
            }
            return aListaDevolucionesConIncidencias;
        }

        #endregion
    }
}


