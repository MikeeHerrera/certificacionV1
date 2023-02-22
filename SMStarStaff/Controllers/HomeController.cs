using System;
using System.Linq;
using System.Web.Mvc;
using SMStarStaff.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private FuncionesGenericas fn = new FuncionesGenericas();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult IndexP()
        {
            return PartialView("Index");
        }

        public async Task<ActionResult> NotificacionesDocumentos() {
            try
            {
                DateTime hoy = DateTime.Today.AddHours(0).AddMinutes(0).AddSeconds(0);

                DateTime fechaLimite = DateTime.Today.AddDays(7).AddHours(23).AddMinutes(59).AddSeconds(59);

                //Tabla documentos
                int documentos = (from d in db.Documento
                                  join c in db.Catalogo_Documento on d.Catalogo_Documento_ID equals c.Catalogo_Documento_ID
                                  join p in db.DatosGeneralesStarStaf on d.NumRegistro equals p.NumRegistro
                                  where d.FinVigencia != null && d.FinVigencia <= fechaLimite && p.folio != null && c.FechaFinVig
                                  select d).Count();

                //Tabla contratos por proveedor
                int contratos = (from d in db.ContratosXProveedor
                                 join p in db.DatosGeneralesStarStaf on d.NumRegistro equals p.NumRegistro
                                 where d.FinVigencia != null && d.FinVigencia <= fechaLimite && p.folio != null
                                 select d).Count();

                var result = new { r = 1, Numero = documentos + contratos };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 1, Error = e.Message};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> NotificacionesProveedores() {
            try {
                
                var Proveedor = (from es in db.EspecialidadesXSolicitud
                                                         join p in db.DatosGeneralesStarStaf on es.NumRegistro equals p.NumRegistro
                                                         join e in db.Especialidad on es.Especialidad_ID equals e.Especialidad_ID
                                                         where es.ProveedorSAP_ID == null || es.ProveedorSAP_ID == ""
                                                         select new
                                                         {
                                                             Especialidad = es.Especialidad_ID,
                                                             EspecialidadDescripcion = e.Descripcion,
                                                             EspecialidadMontoEsperado = "$" + e.MontoEsperado.ToString(),
                                                             MontoAnual = p.MontoAnual,
                                                             MontoEsperado = p.MontoEsperado,
                                                         }).ToList();
                int z = 0;

                foreach (var proveedor in Proveedor)
                {
                    float monto = 0f;
                    string Cadena = "";

                    //Usar monto esperado
                    if (string.IsNullOrEmpty(proveedor.MontoAnual))
                    {
                        if (!string.IsNullOrEmpty(proveedor.MontoEsperado))
                        {
                            Cadena = proveedor.MontoEsperado.Replace(",", "");
                            Cadena = Cadena.Replace("$", "");
                        }
                    }

                    //usar monto anual
                    else
                    {
                        Cadena = proveedor.MontoAnual.Replace(",", "");
                        Cadena = Cadena.Replace("$", "");
                    }

                    if (Cadena != "")
                    {
                        monto = float.Parse(Cadena);
                    }

                    float montoEspecialidad = 0;
                    if (!string.IsNullOrEmpty(proveedor.EspecialidadMontoEsperado))
                    {
                        montoEspecialidad = float.Parse(proveedor.EspecialidadMontoEsperado.Replace("$", "").Replace(",", ""));
                    }

                    if (monto >= montoEspecialidad)
                    {
                        z++;
                    }
                }

                var result = new { r = 1, Numero = z };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, Error = e.Message };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}