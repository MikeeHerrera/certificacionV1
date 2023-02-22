using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class MantenimientoEspController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: MantenimientoEsp
        public ActionResult Index()
        {
            var especialidades = (from User in db.Especialidad

                                  select new MttmEsp
                                  {
                                      identificador = User.Especialidad_ID,
                                      descr1 = User.Descripcion,
                                      conse1 = User.ConsejoEspecialidad.Descripcion,
                                      activo1 = User.Activo,
                                  }).ToList();

            var consejo = db.ConsejoEspecialidad.ToList();

            ViewBag.consejostotales = consejo;
            ViewBag.query = especialidades;
            return View();
        }
        public ActionResult IndexP()
        {         
            var especialidades = (from User in db.Especialidad
                         select new MttmEsp
                         {
                             identificador = User.Especialidad_ID,
                             descr1 = User.Descripcion,
                             conse1 = User.ConsejoEspecialidad.Descripcion,
                             activo1 = User.Activo,
                         }).ToList();

            var consejo = db.ConsejoEspecialidad.ToList();

            ViewBag.consejostotales = consejo;

            ViewBag.query = especialidades;


            return PartialView("Index");
        }
        public ActionResult NuevoRegistro(int id, string NombreEspe,int Consejo,int Activo)
        {
            try
            {
                if (id == 0)
                {
                    Especialidad objetos = new Especialidad();
                    objetos.Descripcion = NombreEspe;
                    objetos.ConsejoEspecialidad_ID = Consejo;
                    objetos.Activo = Activo ;

                    db.Especialidad.Add(objetos);
                    db.SaveChanges();

                    var query = (from User in db.Especialidad
                                 select new
                                 {
                                     Id = User.Especialidad_ID,
                                     descr = User.Descripcion,
                                     conse = User.ConsejoEspecialidad.Descripcion,
                                     activo = User.Activo,
                                 }).ToList();
                    var result = new { R = 1, user = query };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else {
                    var Data = db.Especialidad.Find(id);
                    Data.Descripcion = NombreEspe;
                    Data.ConsejoEspecialidad_ID = Consejo;
                    Data.Activo = Activo;

                    db.Entry(Data).State = EntityState.Modified;
                    db.SaveChanges();

                    var query = (from User in db.Especialidad
                                 where User.Especialidad_ID == id
                                 select new
                                 {
                                     Id = User.Especialidad_ID,
                                     descr = User.Descripcion,
                                     conse = User.ConsejoEspecialidad.Descripcion,
                                    // activo = User.Activo,
                                 }).ToList();


                    var result = new { R = 2, user = query };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                                                                                  


            }
            catch (Exception e)
            {
                return Json(new { R = 0 });
            }
        }




        public ActionResult AccionesUsuario(int Id, int Est)
        {
            try
            {
                var datos= db.Especialidad.Find(Id);

               
                datos.Activo = Est;
                db.Entry(datos).State = EntityState.Modified;
                db.SaveChanges();

                
                                var query = (from User in db.Especialidad
                                             select new
                                             {
                                                 Id = User.Especialidad_ID,
                                                 descr = User.Descripcion,
                                                 conse = User.ConsejoEspecialidad.Descripcion,
                                                 activo = User.Activo,
                                             }).ToList();
                               


                var result = new { R = 1, user = query,id= Id };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult consultarUser(int id)
        {
            try
            {

                var query = (from User in db.Especialidad
                             where User.Especialidad_ID == id
                             select new
                             {
                                 id=User.Especialidad_ID,
                                 descr = User.Descripcion,
                                 conse = User.ConsejoEspecialidad_ID,
                                 activo = User.Activo,
                             }).FirstOrDefault();



                var result = new { R = 1 , User=query};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: MantenimientoEsp/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MantenimientoEsp/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MantenimientoEsp/Create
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

        // GET: MantenimientoEsp/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: MantenimientoEsp/Edit/5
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

        // GET: MantenimientoEsp/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MantenimientoEsp/Delete/5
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
