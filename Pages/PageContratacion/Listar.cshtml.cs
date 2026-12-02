using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageContratacion
{
    public class ListarModel : PageModel
    {
        public List<Contratacion> Contrataciones { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            Contrataciones = unaControladora.ListarContrataciones();
        }
    }
}