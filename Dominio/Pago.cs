namespace Aurora.Dominio
{
    public class Pago
    {
        private int aId;
        private DateTime aFecha;
        private decimal aImporte;
        private Contratacion aContratacion;

        public int Id { get { return aId; } set { aId = value; } }
        public DateTime Fecha { get { return aFecha; } set { aFecha = value; } }
        public decimal Importe { get { return aImporte; } set { aImporte = value; } }
        public Contratacion Contratacion { get { return aContratacion; } set { aContratacion = value; } }

        public Pago(int pId, DateTime pFecha, decimal pImporte, Contratacion pContratacion)
        {
            aId = pId;
            aFecha = pFecha;
            aImporte = pImporte;
            aContratacion = pContratacion;
        }
    }
}
