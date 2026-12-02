namespace Aurora.Dominio
{
    public class Contratacion
    {
        private int aId;
        private DateTime aFecha;
        private DateTime aFechaInicio;
        private DateTime aFechaFin;
        private decimal aImporteTotal;
        private SolicitudAlquiler aSolicitud;
        private List<LineaContratacion> aLineas;

        public int Id { get { return aId; } set { aId = value; } }
        public DateTime Fecha { get { return aFecha; } set { aFecha = value; } }
        public DateTime FechaInicio { get { return aFechaInicio; } set { aFechaInicio = value; } }
        public DateTime FechaFin { get { return aFechaFin; } set { aFechaFin = value; } }
        public decimal ImporteTotal { get { return aImporteTotal; } set { aImporteTotal = value; } }
        public SolicitudAlquiler Solicitud { get { return aSolicitud; } set { aSolicitud = value; } }
        public List<LineaContratacion> Lineas { get { return aLineas; } set { aLineas = value; } }

        public Contratacion(int pId, DateTime pFecha, DateTime pFechaInicio, DateTime pFechaFin, decimal pImporteTotal, SolicitudAlquiler pSolicitud)
        {
            aId = pId;
            aFecha = pFecha;
            aFechaInicio = pFechaInicio;
            aFechaFin = pFechaFin;
            aImporteTotal = pImporteTotal;
            aSolicitud = pSolicitud;
            aLineas = new List<LineaContratacion>();
        }
    }
}