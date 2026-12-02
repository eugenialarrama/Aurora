using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageReportes
{
    public class EquipamientoMasAlquiladoModel : PageModel
    {
        public List<Contratacion> Contrataciones { get; set; }
        public List<TipoEquipamiento> Tipos { get; set; }
        public string Mensaje { get; set; } = "";
        [BindProperty] public int idTipo { get; set; }
        public int CantContrataciones { get; set; }
        public int CantUnidades { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            Tipos = unaControladora.ListarTiposEquipamiento();
        }

        public IActionResult OnPostListar()
        {
            Controladora unaControladora = new Controladora();
            if (idTipo != 0)
            {
                unaControladora.ListarContrataciones();
                Contrataciones = unaControladora.ListarContratacionesXTipo(idTipo);
                foreach (Contratacion unaContratacion in Contrataciones)
                {
                    CantContrataciones += 1;
                    foreach (LineaContratacion unaLinea in unaContratacion.Lineas)
                    {
                        if (unaLinea.Tipo.Id == idTipo)
                        {
                            CantUnidades += unaLinea.Cantidad;
                        }
                    }
                }
            }
            else
            {
                Mensaje = "Debe seleccionar un tipo de equipamiento.";
            }
            Tipos = unaControladora.ListarTiposEquipamiento();
            return Page();
        }
    }
}