using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageReportes
{
    public class ContratacionesXClienteModel : PageModel
    {
        public List<Contratacion> Contrataciones { get; set; }
        public List<Cliente> Clientes { get; set; }
        public string Mensaje { get; set; } = "";
        [BindProperty] public int idCliente { get; set; }
        [BindProperty] public DateTime fechaDesde { get; set; }
        [BindProperty] public DateTime fechaHasta { get; set; }
        public int CantContrataciones { get; set; }
        public decimal TotalContratado { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            Clientes = unaControladora.ListarClientes();
            fechaDesde = DateTime.Now.AddDays(-30);
            fechaHasta = DateTime.Now.AddDays(30);
        }

        public IActionResult OnPostListar()
        {
            Controladora unaControladora = new Controladora();
            if (idCliente != 0)
            {
                if (fechaHasta < fechaDesde)
                {
                    Mensaje = "La fecha hasta no puede ser anterior a la fecha desde.";
                }
                else
                {
                    unaControladora.ListarContrataciones();
                    Contrataciones = unaControladora.ListarContratacionesXCliente(idCliente, fechaDesde, fechaHasta);
                    foreach (Contratacion unaContratacion in Contrataciones)
                    {
                        CantContrataciones += 1;
                        TotalContratado += unaContratacion.ImporteTotal;
                    }
                }
            }
            else
            {
                Mensaje = "Debe seleccionar un cliente.";
            }
            Clientes = unaControladora.ListarClientes();
            return Page();
        }
    }
}