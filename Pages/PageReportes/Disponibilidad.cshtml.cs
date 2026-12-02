using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageReportes
{
    public class DisponibilidadModel : PageModel
    {
        public List<Contratacion> Contrataciones { get; set; }
        public List<TipoEquipamiento> Tipos { get; set; }
        public TipoEquipamiento Tipo { get; set; }
        public string Mensaje { get; set; } = "";
        [BindProperty] public int idTipo { get; set; }
        [BindProperty] public DateTime fechaDesde { get; set; }
        [BindProperty] public DateTime fechaHasta { get; set; }
        public int Total { get; set; }
        public int Comprometida { get; set; }
        public int Disponible { get; set; }

        public void OnGet()
        {
            Controladora unaControladora = new Controladora();
            Tipos = unaControladora.ListarTiposEquipamiento();
            fechaDesde = DateTime.Now;
            fechaHasta = DateTime.Now;
        }

        public IActionResult OnPostListar()
        {
            Controladora unaControladora = new Controladora();
            Tipos = unaControladora.ListarTiposEquipamiento();

            if (idTipo != 0)
            {
                if (fechaHasta < fechaDesde)
                {
                    Mensaje = "La fecha hasta no puede ser anterior a la fecha desde.";
                }
                else
                {
                    unaControladora.ListarContrataciones();
                    Tipo = unaControladora.BuscarTipoEquipamiento(idTipo);
                    Contrataciones = unaControladora.ListarContratacionesComprometidas(idTipo, fechaDesde, fechaHasta);
                    foreach (Contratacion unaContratacion in Contrataciones)
                    {
                        foreach (LineaContratacion unaLinea in unaContratacion.Lineas)
                        {
                            if (unaLinea.Tipo.Id == idTipo)
                            {
                                Comprometida += unaLinea.Cantidad;
                            }
                        }
                    }
                    Total = unaControladora.CantidadDisponible(idTipo);
                    Disponible = Total - Comprometida;
                    if (Disponible < 0)
                    {
                        Disponible = 0;
                    }
                }
            }
            else
            {
                Mensaje = "Debe seleccionar un tipo de equipamiento.";
            }
            return Page();
        }
    }
}