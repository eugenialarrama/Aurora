using Aurora.Dominio;
using System.Data;

namespace Aurora.Persistencia
{
    public class PContratacion
    {
        private Conexion Conexion = new Conexion();

        public List<Contratacion> ListaContrataciones()
        {
            string sql = "SELECT id, fecha, fechaInicio, fechaFin, importeTotal, idSolicitud FROM Contratacion";

            DataSet datos = Conexion.Consultar(sql);

            List<Contratacion> lista = new List<Contratacion>();
            List<SolicitudAlquiler> solicitudes = new PSolicitud().ListaSolicitudes();
            List<UnidadEquipamiento> unidades = new PUnidadEquipamiento().ListaUnidades();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int Id = int.Parse(fila[0].ToString());
                int IdSolicitud = int.Parse(fila[5].ToString());

                SolicitudAlquiler unaSolicitud = null;
                foreach (SolicitudAlquiler otraSolicitud in solicitudes)
                {
                    if (otraSolicitud.Id == IdSolicitud)
                    {
                        unaSolicitud = otraSolicitud;
                    }
                }

                Contratacion unaContratacion = new Contratacion(
                    Id,
                    DateTime.Parse(fila[1].ToString()),
                    DateTime.Parse(fila[2].ToString()),
                    DateTime.Parse(fila[3].ToString()),
                    decimal.Parse(fila[4].ToString()),
                    unaSolicitud
                    );
                unaContratacion.Lineas = ListaLineas(Id, unidades);
                lista.Add(unaContratacion);
            }
            return lista;
        }

        public List<LineaContratacion> ListaLineas(int pIdContratacion, List<UnidadEquipamiento> pUnidades)
        {
            string sql = "SELECT id, idTipo, cantidad, importe FROM LineaContratacion WHERE idContratacion = " + pIdContratacion.ToString();

            DataSet datos = Conexion.Consultar(sql);

            List<LineaContratacion> lista = new List<LineaContratacion>();
            PTipoEquipamiento unaPTipo = new PTipoEquipamiento();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                LineaContratacion unaLinea = new LineaContratacion(
                    int.Parse(fila[0].ToString()),
                    unaPTipo.Buscar(int.Parse(fila[1].ToString())),
                    int.Parse(fila[2].ToString()),
                    decimal.Parse(fila[3].ToString())
                    );
                unaLinea.Unidades = ListaUnidadesAsignadas(unaLinea.Id, pUnidades);
                lista.Add(unaLinea);
            }
            return lista;
        }

        public List<UnidadEquipamiento> ListaUnidadesAsignadas(int pIdLinea, List<UnidadEquipamiento> pUnidades)
        {
            string sql = "SELECT idUnidad FROM AsignacionUnidad WHERE idLineaContratacion = " + pIdLinea.ToString();

            DataSet datos = Conexion.Consultar(sql);

            List<UnidadEquipamiento> lista = new List<UnidadEquipamiento>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int IdUnidad = int.Parse(fila[0].ToString());
                foreach (UnidadEquipamiento unaUnidad in pUnidades)
                {
                    if (unaUnidad.Id == IdUnidad)
                    {
                        lista.Add(unaUnidad);
                    }
                }
            }
            return lista;
        }

        public bool Alta(Contratacion unaContratacion)
        {
            string sql = "INSERT INTO Contratacion (id, fecha, fechaInicio, fechaFin, importeTotal, idSolicitud) "
                + "VALUES (" + unaContratacion.Id + ",'" + unaContratacion.Fecha.ToString("yyyyMMdd") + "','"
                + unaContratacion.FechaInicio.ToString("yyyyMMdd HH:mm:ss") + "','"
                + unaContratacion.FechaFin.ToString("yyyyMMdd HH:mm:ss") + "',"
                + unaContratacion.ImporteTotal.ToString().Replace(",", ".") + "," + unaContratacion.Solicitud.Id + ")";

            if (Conexion.Ejecutar(sql))
            {
                return AltaLineas(unaContratacion.Lineas, unaContratacion.Id);
            }
            return false;
        }

        public bool AltaLineas(List<LineaContratacion> pLineas, int pIdContratacion)
        {
            string sql = "";
            string sqlUnidades = "";
            foreach (LineaContratacion unaLinea in pLineas)
            {
                sql += " INSERT INTO LineaContratacion (id, idContratacion, idTipo, cantidad, importe) "
                    + "VALUES (" + unaLinea.Id + "," + pIdContratacion + "," + unaLinea.Tipo.Id + "," + unaLinea.Cantidad + ","
                    + unaLinea.Importe.ToString().Replace(",", ".") + "); ";

                foreach (UnidadEquipamiento unaUnidad in unaLinea.Unidades)
                {
                    sqlUnidades += " INSERT INTO AsignacionUnidad (idLineaContratacion, idUnidad) "
                        + "VALUES (" + unaLinea.Id + "," + unaUnidad.Id + "); ";
                }
            }
            if (Conexion.Ejecutar(sql))
            {
                return Conexion.Ejecutar(sqlUnidades);
            }
            return false;
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Contratacion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public int ProximoIdLinea()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM LineaContratacion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }
        public bool SustituirUnidad(int pIdLinea, int pIdUnidadVieja, int pIdUnidadNueva)
        {
            string sql = "UPDATE AsignacionUnidad "
                + "SET idUnidad = " + pIdUnidadNueva.ToString() + " "
                + "WHERE idLineaContratacion = " + pIdLinea.ToString()
                + " AND idUnidad = " + pIdUnidadVieja.ToString();

            return Conexion.Ejecutar(sql);
        }
    }
}