namespace Aurora.Dominio
{
    public class Devolucion
    {
        private int aId;
        private DateTime aFecha;
        private Contratacion aContratacion;
        private List<DetalleDevolucion> aDetalles;

        public int Id { get { return aId; } set { aId = value; } }
        public DateTime Fecha { get { return aFecha; } set { aFecha = value; } }
        public Contratacion Contratacion { get { return aContratacion; } set { aContratacion = value; } }
        public List<DetalleDevolucion> Detalles { get { return aDetalles; } set { aDetalles = value; } }

        public Devolucion(int pId, DateTime pFecha, Contratacion pContratacion)
        {
            aId = pId;
            aFecha = pFecha;
            aContratacion = pContratacion;
            aDetalles = new List<DetalleDevolucion>();
        }
    }
}