using Aurora.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Aurora.Pages.PageDevolucion
{
    public class AltaModel : PageModel
    {
        public Contratacion contratacion { get; set; }
        public List<UnidadEquipamiento> Unidades { get; set; }
        public List<string> Estados { get; set; }
        public string Mensaje { get; set; } = "";

        [BindProperty] public int idCont { get; set; }

        public IActionResult OnGet(int idContratacion)
        {
            idCont = idContratacion;
            if (!CargarDatos())
            {
                return Redirect("/PageContratacion/Listar");
            }
            return Page();
        }

        private bool CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            unaControladora.ListarContrataciones();
            unaControladora.ListarDevoluciones();
            contratacion = unaControladora.BuscarContratacion(idCont);
            Estados = unaControladora.ListarEstadosDevolucion();
            Unidades = new List<UnidadEquipamiento>();

            if (contratacion == null)
            {
                return false;
            }
            if (contratacion.Solicitud.Estado != "Aceptada")
            {
                return false;
            }
            if (unaControladora.BuscarDevolucionDeContratacion(idCont) != null)
            {
                return false;
            }

            foreach (LineaContratacion unaLinea in contratacion.Lineas)
            {
                foreach (UnidadEquipamiento unaUnidad in unaLinea.Unidades)
                {
                    Unidades.Add(unaUnidad);
                }
            }
            return true;
        }
        public string Valor(string pCampo)
        {
            if (Request.HasFormContentType)
            {
                return Request.Form[pCampo].ToString();
            }
            return "";
        }

        public IActionResult OnPostGuardar()
        {
            if (!CargarDatos())
            {
                return Redirect("/PageContratacion/Listar");
            }
            Controladora unaControladora = new Controladora();

            try
            {
                Devolucion unaDevolucion = new Devolucion(unaControladora.ProximoIdDevolucion(), DateTime.Today, contratacion);
                int idDetalle = unaControladora.ProximoIdDetalleDevolucion();

                foreach (UnidadEquipamiento unaUnidad in Unidades)
                {
                    string Estado = Request.Form["estado_" + unaUnidad.Id];
                    string Cargo = Request.Form["cargo_" + unaUnidad.Id];
                    string Observacion = Request.Form["obs_" + unaUnidad.Id];

                    if (string.IsNullOrEmpty(Estado))
                    {
                        throw new Exception("Debe indicar el estado de la unidad " + unaUnidad.Identificador);
                    }

                    int CargoAdicional = 0;
                    if (!string.IsNullOrEmpty(Cargo))
                    {
                        if (!int.TryParse(Cargo, out CargoAdicional))
                        {
                            throw new Exception("El cargo adicional de " + unaUnidad.Identificador + " debe ser un número entero");
                        }
                    }
                    if (CargoAdicional < 0)
                    {
                        throw new Exception("El cargo adicional de " + unaUnidad.Identificador + " no puede ser negativo");
                    }
                    if (Observacion == null)
                    {
                        Observacion = "";
                    }

                    unaDevolucion.Detalles.Add(new DetalleDevolucion(idDetalle, unaUnidad, Estado, CargoAdicional, Observacion));
                    idDetalle += 1;
                }

                string Resultado = unaControladora.RegistrarDevolucion(unaDevolucion);
                if (Resultado != "")
                {
                    throw new Exception(Resultado);
                }
                return Redirect("/PageContratacion/Detalle?id=" + idCont);
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}