using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity.EntityFramework;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class AutorizacionesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Autorizaciones
        public ActionResult Index()
        {
            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];

            var Autorizaciones = (from au in db.Catalogo_Autorizacion select au).ToList();
            ViewBag.Autorizaciones = Autorizaciones;

            return View();
        }

        public ActionResult IndexP() {
            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];

            var Autorizaciones = (from au in db.Catalogo_Autorizacion select au).ToList();
            ViewBag.Autorizaciones = Autorizaciones;
            return PartialView("Index");
        }

        public ActionResult ConsultaPrioridad(int Prioridad, string NombreAuto, int Catalogo_ID) {
            try
            {
                bool existe = false;
                int CampoRepetido = 0;


                var CA = (from a in db.Catalogo_Autorizacion select a).ToList();

                if (Catalogo_ID == 0)
                { //Nuevo registro

                    Catalogo_Autorizacion nuevo = new Catalogo_Autorizacion()
                    {
                        Prioridad = Prioridad,
                        Descripcion = NombreAuto,
                        Ind_Activo = true,
                    };

                    CA.Add(nuevo);

                    var Prioridades = CA.Where(x => x.Prioridad.Equals(Prioridad)).ToList();

                    var Descripciones = CA.Where(x => x.Descripcion.Equals(NombreAuto)).ToList();

                    var Ambos = CA.Where(x => x.Descripcion.Equals(NombreAuto) && x.Prioridad.Equals(Prioridad)).ToList();

                    if (Prioridades.Count > 1 || Descripciones.Count > 1 || Ambos.Count > 1)
                    {
                        existe = true;

                        if (Ambos.Count > 1)
                        {
                            CampoRepetido = 3;
                        }
                        else if (Descripciones.Count > 1)
                        {
                            CampoRepetido = 2;

                        }
                        else if (Prioridades.Count > 1)
                        {
                            CampoRepetido = 1;
                        }
                    }

                    var result = new { r = 1, Validacion = existe, CampoRepetido = CampoRepetido };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                else 
                { //Actualizacion
                    Catalogo_Autorizacion mod = db.Catalogo_Autorizacion.Find(Catalogo_ID);
                    CA.Remove(mod);

                    var Prioridades = CA.Where(x=>x.Prioridad.Equals(Prioridad)).ToList();

                    var Descripciones = CA.Where(x=>x.Descripcion.Equals(NombreAuto)).ToList();

                    var Ambos = CA.Where(x => x.Descripcion.Equals(NombreAuto) && x.Prioridad.Equals(Prioridad)).ToList();

                    if (Prioridades.Count > 0 || Descripciones.Count > 0 || Ambos.Count > 0) {
                        existe = true;

                        if (Ambos.Count > 0) 
                        {
                            CampoRepetido = 3;
                        }
                        else if (Descripciones.Count > 0)
                        {
                            CampoRepetido = 2;

                        }
                        else if (Prioridades.Count > 0)
                        {
                            CampoRepetido = 1;
                        }
                    }

                    var result = new { r = 1, Validacion = existe, CampoRepetido = CampoRepetido};
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaAutorizacion(int Catalogo_Autorizacion_ID)
        {
            try
            {
                Catalogo_Autorizacion CA = db.Catalogo_Autorizacion.Find(Catalogo_Autorizacion_ID);

                var usuarios = (from us in db.AutorizacionesXUsuario
                                where us.Catalogo_Autorizacion_ID == Catalogo_Autorizacion_ID
                                select us).ToList();

                var result = new { r = 1, Autorizacion = CA, Usuarios = usuarios};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaCatalogo()
        {
            try
            {
                var CA = db.Catalogo_Autorizacion;

                var result = new { r = 1, Auto = CA, };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult AccionesUsuario(int Id, int Est)
        {
            try
            {
                var datos = db.Catalogo_Autorizacion.Find(Id);

                if (Est == 1) 
                    datos.Ind_Activo = true;
                
                else 
                    datos.Ind_Activo = false;
                

                db.Entry(datos).State = EntityState.Modified;
                db.SaveChanges();

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0 , e = e.Message};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult NuevaAutorizacion(string NombreAuto, int Prioridad, int Catalogo_ID)
        {
            try
            {
                if (Catalogo_ID == 0)
                { //NuevoRegistro 

                    Catalogo_Autorizacion CA = new Catalogo_Autorizacion()
                    {
                        Descripcion = NombreAuto,
                        Prioridad = Prioridad,
                        Ind_Activo = true,
                    };

                    db.Catalogo_Autorizacion.Add(CA);
                    db.SaveChanges();
                }

                else
                { //Actualizacion
                    Catalogo_Autorizacion CA = db.Catalogo_Autorizacion.Find(Catalogo_ID);

                    CA.Descripcion = NombreAuto;
                    CA.Prioridad = Prioridad;

                    db.Entry(CA).State = EntityState.Modified;
                    db.SaveChanges();
                }

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        // GET: Autorizaciones/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Autorizaciones/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Autorizaciones/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Autorizaciones/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Autorizaciones/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Autorizaciones/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Autorizaciones/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
