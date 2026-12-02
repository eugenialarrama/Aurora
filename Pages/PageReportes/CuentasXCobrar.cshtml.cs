using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageReportes
{
    public class CuentasXCobrarModel : PageModel
    {
        public List<Contratacion> Contrataciones { get; set; }
        [BindProperty] public string estadoPago { get; set; }
        public decimal TotalAPagar { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal TotalPendiente { get; set; }

        public void OnGet()
        {
            estadoPago = "Todas";
        }

        public decimal Cargos(int pIdContratacion)
        {
            Controladora unaControladora = new Controladora();
            return unaControladora.CargosDeContratacion(pIdContratacion);
        }

        public decimal Pagado(int pIdContratacion)
        {
            Controladora unaControladora = new Controladora();
            return unaControladora.ImportePagado(pIdContratacion);
        }

        public IActionResult OnPostListar()
        {
            Controladora unaControladora = new Controladora();
            unaControladora.ListarContrataciones();
            unaControladora.ListarDevoluciones();
            unaControladora.ListarPagos();

            Contrataciones = unaControladora.ListarContratacionesXPago(estadoPago);
            foreach (Contratacion unaContratacion in Contrataciones)
            {
                TotalAPagar += unaContratacion.ImporteTotal + Cargos(unaContratacion.Id);
                TotalPagado += Pagado(unaContratacion.Id);
            }
            TotalPendiente = TotalAPagar - TotalPagado;
            return Page();
        }
    }
}