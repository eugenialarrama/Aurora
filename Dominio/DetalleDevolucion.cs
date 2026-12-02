namespace Aurora.Dominio
{
    public class DetalleDevolucion
    {
        private int aId;
        private UnidadEquipamiento aUnidad;
        private string aEstado;
        private decimal aCargoAdicional;
        private string aObservacion;

        public int Id { get { return aId; } set { aId = value; } }
        public UnidadEquipamiento Unidad { get { return aUnidad; } set { aUnidad = value; } }
        public string Estado { get { return aEstado; } set { aEstado = value; } }
        public decimal CargoAdicional { get { return aCargoAdicional; } set { aCargoAdicional = value; } }
        public string Observacion { get { return aObservacion; } set { aObservacion = value; } }

        public DetalleDevolucion(int pId, UnidadEquipamiento pUnidad, string pEstado, decimal pCargoAdicional, string pObservacion)
        {
            aId = pId;
            aUnidad = pUnidad;
            aEstado = pEstado;
            aCargoAdicional = pCargoAdicional;
            aObservacion = pObservacion;
        }
    }
}