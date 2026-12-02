namespace Aurora.Dominio
{
    public class LineaContratacion
    {
        private int aId;
        private TipoEquipamiento aTipo;
        private int aCantidad;
        private decimal aImporte;
        private List<UnidadEquipamiento> aUnidades;

        public int Id { get { return aId; } set { aId = value; } }
        public TipoEquipamiento Tipo { get { return aTipo; } set { aTipo = value; } }
        public int Cantidad { get { return aCantidad; } set { aCantidad = value; } }
        public decimal Importe { get { return aImporte; } set { aImporte = value; } }
        public List<UnidadEquipamiento> Unidades { get { return aUnidades; } set { aUnidades = value; } }

        public LineaContratacion(int pId, TipoEquipamiento pTipo, int pCantidad, decimal pImporte)
        {
            aId = pId;
            aTipo = pTipo;
            aCantidad = pCantidad;
            aImporte = pImporte;
            aUnidades = new List<UnidadEquipamiento>();
        }
    }
}