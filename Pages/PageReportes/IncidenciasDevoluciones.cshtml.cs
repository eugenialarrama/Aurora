using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageReportes
{
    public class IncidenciasDevolucionesModel : PageModel
    {
        public List<Devolucion> Devoluciones { get; set; }
        public List<TipoEquipamiento> Tipos { get; set; }
        [BindProperty] public int idTipo { get; set; }
        [BindProperty] public string incidencia { get; set; }
        public int CantDevoluciones { get; set; }
        public int CantIncidencias { get; set; }
        public decimal TotalCargos { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            Tipos = unaControladora.ListarTiposEquipamiento();
            incidencia = "Todas";
        }

        public bool Coincide(DetalleDevolucion pDetalle)
        {
            Controladora unaControladora = new Controladora();
            return unaControladora.DetalleCoincide(pDetalle, idTipo, incidencia);
        }

        public IActionResult OnPostListar()
        {
            Controladora unaControladora = new Controladora();
            unaControladora.ListarDevoluciones();

            Devoluciones = unaControladora.ListarDevolucionesConIncidencias(idTipo, incidencia);
            foreach (Devolucion unaDevolucion in Devoluciones)
            {
                CantDevoluciones += 1;
                foreach (DetalleDevolucion unDetalle in unaDevolucion.Detalles)
                {
                    if (Coincide(unDetalle))
                    {
                        CantIncidencias += 1;
                        TotalCargos += unDetalle.CargoAdicional;
                    }
                }
            }
            Tipos = unaControladora.ListarTiposEquipamiento();
            return Page();
        }
    }
}