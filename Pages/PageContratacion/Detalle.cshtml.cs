using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageContratacion
{
    public class DetalleModel : PageModel
    {
        public Contratacion contratacion { get; set; }
        public Devolucion devolucion { get; set; }
        public Pago pago { get; set; }
        public decimal CargosAdicionales { get; set; }
        public decimal TotalAPagar { get; set; }
        public string Mensaje { get; set; } = "";

        public IActionResult OnGet(int id)
        {
            if (!CargarDatos(id))
            {
                return Redirect("/PageContratacion/Listar");
            }
            return Page();
        }

        public IActionResult OnPostRegistrarPago(int id)
        {
            Controladora unaControladora = new Controladora();
            Mensaje = unaControladora.RegistrarPago(id);

            if (!CargarDatos(id))
            {
                return Redirect("/PageContratacion/Listar");
            }
            return Page();
        }

        private bool CargarDatos(int pId)
        {
            Controladora unaControladora = new Controladora();
            unaControladora.ListarContrataciones();
            unaControladora.ListarDevoluciones();
            unaControladora.ListarPagos();

            contratacion = unaControladora.BuscarContratacion(pId);
            if (contratacion == null)
            {
                return false;
            }

            devolucion = unaControladora.BuscarDevolucionDeContratacion(pId);
            pago = unaControladora.BuscarPagoDeContratacion(pId);

            CargosAdicionales = 0;
            if (devolucion != null)
            {
                CargosAdicionales = unaControladora.CargosAdicionales(devolucion);
            }
            TotalAPagar = contratacion.ImporteTotal + CargosAdicionales;
            return true;
        }
    }
}