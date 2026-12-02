using Aurora.Dominio;
using System.Data;

namespace Aurora.Persistencia
{
    public class PPago
    {
        private Conexion Conexion = new Conexion();

        public List<Pago> ListaPagos()
        {
            string sql = "SELECT id, fecha, importe, idContratacion FROM Pago";

            DataSet datos = Conexion.Consultar(sql);

            List<Pago> lista = new List<Pago>();
            List<Contratacion> contrataciones = new PContratacion().ListaContrataciones();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                int IdContratacion = int.Parse(fila[3].ToString());

                Contratacion unaContratacion = null;
                foreach (Contratacion otraContratacion in contrataciones)
                {
                    if (otraContratacion.Id == IdContratacion)
                    {
                        unaContratacion = otraContratacion;
                    }
                }

                Pago unPago = new Pago(
                    int.Parse(fila[0].ToString()),
                    DateTime.Parse(fila[1].ToString()),
                    decimal.Parse(fila[2].ToString()),
                    unaContratacion
                    );
                lista.Add(unPago);
            }
            return lista;
        }

        public bool Alta(Pago unPago)
        {
            string sql = "INSERT INTO Pago (id, fecha, importe, idContratacion) "
                + "VALUES (" + unPago.Id + ",'" + unPago.Fecha.ToString("yyyyMMdd") + "',"
                + unPago.Importe.ToString().Replace(",", ".") + "," + unPago.Contratacion.Id + ")";

            return Conexion.Ejecutar(sql);
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Pago";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }
    }
}