using Aurora.Dominio;
using System.Data;

namespace Aurora.Persistencia
{
    public class PDevolucion
    {
        private Conexion Conexion = new Conexion();

        public List<Devolucion> ListaDevoluciones()
        {
            string sql = "SELECT id, fecha, idContratacion FROM Devolucion";

            DataSet datos = Conexion.Consultar(sql);

            List<Devolucion> lista = new List<Devolucion>();
            List<Contratacion> contrataciones = new PContratacion().ListaContrataciones();
            List<UnidadEquipamiento> unidades = new PUnidadEquipamiento().ListaUnidades();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int Id = int.Parse(fila[0].ToString());
                int IdContratacion = int.Parse(fila[2].ToString());

                Contratacion unaContratacion = null;
                foreach (Contratacion otraContratacion in contrataciones)
                {
                    if (otraContratacion.Id == IdContratacion)
                    {
                        unaContratacion = otraContratacion;
                    }
                }

                Devolucion unaDevolucion = new Devolucion(Id, DateTime.Parse(fila[1].ToString()), unaContratacion);
                unaDevolucion.Detalles = ListaDetalles(Id, unidades);
                lista.Add(unaDevolucion);
            }
            return lista;
        }

        public List<DetalleDevolucion> ListaDetalles(int pIdDevolucion, List<UnidadEquipamiento> pUnidades)
        {
            string sql = "SELECT id, idUnidad, estado, cargoAdicional, observacion FROM DetalleDevolucion WHERE idDevolucion = " + pIdDevolucion.ToString();

            DataSet datos = Conexion.Consultar(sql);

            List<DetalleDevolucion> lista = new List<DetalleDevolucion>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int IdUnidad = int.Parse(fila[1].ToString());
                UnidadEquipamiento unaUnidad = null;
                foreach (UnidadEquipamiento otraUnidad in pUnidades)
                {
                    if (otraUnidad.Id == IdUnidad)
                    {
                        unaUnidad = otraUnidad;
                    }
                }

                DetalleDevolucion unDetalle = new DetalleDevolucion(
                    int.Parse(fila[0].ToString()),
                    unaUnidad,
                    fila[2].ToString(),
                    decimal.Parse(fila[3].ToString()),
                    fila[4].ToString()
                    );
                lista.Add(unDetalle);
            }
            return lista;
        }

        public bool Alta(Devolucion unaDevolucion)
        {
            string sql = "INSERT INTO Devolucion (id, fecha, idContratacion) "
                + "VALUES (" + unaDevolucion.Id + ",'" + unaDevolucion.Fecha.ToString("yyyyMMdd") + "',"
                + unaDevolucion.Contratacion.Id + ")";

            if (Conexion.Ejecutar(sql))
            {
                return AltaDetalles(unaDevolucion.Detalles, unaDevolucion.Id);
            }
            return false;
        }

        public bool AltaDetalles(List<DetalleDevolucion> pDetalles, int pIdDevolucion)
        {
            string sql = "";
            foreach (DetalleDevolucion unDetalle in pDetalles)
            {
                sql += " INSERT INTO DetalleDevolucion (id, idDevolucion, idUnidad, estado, cargoAdicional, observacion) "
                    + "VALUES (" + unDetalle.Id + "," + pIdDevolucion + "," + unDetalle.Unidad.Id + ",'" + unDetalle.Estado + "',"
                    + unDetalle.CargoAdicional.ToString().Replace(",", ".") + ",'" + unDetalle.Observacion.Replace("'", "''") + "'); ";
            }
            return Conexion.Ejecutar(sql);
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Devolucion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public int ProximoIdDetalle()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM DetalleDevolucion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }
    }
}