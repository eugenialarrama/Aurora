using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageContratacion
{
    public class SustituirModel : PageModel
    {
        public Contratacion contratacion { get; set; }
        public LineaContratacion linea { get; set; }
        public UnidadEquipamiento unidadActual { get; set; }
        public List<UnidadEquipamiento> Candidatas { get; set; }
        public List<string> Estados { get; set; }
        public string Mensaje { get; set; } = "";

        [BindProperty] public int idCont { get; set; }
        [BindProperty] public int idLin { get; set; }
        [BindProperty] public int idVieja { get; set; }
        [BindProperty] public int idNueva { get; set; }
        [BindProperty] public string estadoViejo { get; set; }

        public IActionResult OnGet(int idContratacion, int idLinea, int idUnidad)
        {
            idCont = idContratacion;
            idLin = idLinea;
            idVieja = idUnidad;
            estadoViejo = "En mantenimiento";

            CargarDatos();
            if (contratacion == null || linea == null || unidadActual == null)
            {
                return Redirect("/PageContratacion/Listar");
            }
            return Page();
        }

        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            unaControladora.ListarContrataciones();
            contratacion = unaControladora.BuscarContratacion(idCont);
            linea = null;
            unidadActual = null;

            if (contratacion != null)
            {
                foreach (LineaContratacion unaLinea in contratacion.Lineas)
                {
                    if (unaLinea.Id == idLin)
                    {
                        linea = unaLinea;
                    }
                }
            }
            if (linea != null)
            {
                foreach (UnidadEquipamiento unaUnidad in linea.Unidades)
                {
                    if (unaUnidad.Id == idVieja)
                    {
                        unidadActual = unaUnidad;
                    }
                }
                Candidatas = unaControladora.UnidadesParaSustituir(contratacion, linea);
            }
            Estados = unaControladora.ListarEstados();
        }

        public IActionResult OnPostSustituir()
        {
            CargarDatos();
            if (contratacion == null || linea == null || unidadActual == null)
            {
                return Redirect("/PageContratacion/Listar");
            }

            if (idNueva == 0)
            {
                Mensaje = "Debe seleccionar la unidad que va a reemplazar";
                return Page();
            }

            Controladora unaControladora = new Controladora();
            Mensaje = unaControladora.SustituirUnidad(idCont, idLin, idVieja, idNueva, estadoViejo);

            if (Mensaje == "")
            {
                return Redirect("/PageContratacion/Detalle?id=" + idCont);
            }
            CargarDatos();
            return Page();
        }
    }
}