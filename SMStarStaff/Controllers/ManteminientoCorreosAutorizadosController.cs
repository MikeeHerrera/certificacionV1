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
    public class ManteminientoCorreosAutorizadosController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public FuncionesGenericas FN = new FuncionesGenericas();
        public ActionResult Index()
        {
            var MensajeCorreo = db.MensajesCorreos.Where(x => x.Activo == 1).ToList();
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();// db.UnidadesMedicas.Where(x => x.Ind_Activo).OrderBy(X => X.NombreUnidad).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.OrderBy(x => x.Descripcion_Jerarquia).ToList();
            var Perfil = db.Perfiles.ToList();
            var usuarios = db.Users.ToList();


            var Estatus = db.Estatus.Where(x => x.Estatus_ID > 1 && x.Estatus_ID < 10).ToList();


            //var cor = db.ConfiguracionCorreos.Select(x => new confcorreo { id = x.Configuracion_ID, cesa = x.IdUnidadesMedicas.NombreUnidad, proceso = x.Proceso, estatus = x.IdEstatus.Descripcion, nombre = x.IdApplicationUser.NombreCompleto, correo = x.IdApplicationUser.Email, rol = x.Id_Rol, link = x.link, activo = x.Activo }).ToList();
            var cor = db.Users.Where(x => x.IndAct).ToList();

            ViewBag.MensajeCorreo = MensajeCorreo;
            ViewBag.Correo = cor;

            ViewBag.estatus = Estatus;

            ViewBag.usuarios = usuarios;

            ViewBag.Jerarquia = jerarquia;
            ViewBag.Perfil = Perfil;
            ViewBag.TipoPersona = tipopersona;
            ViewBag.Hospitales = UniMed;
            ViewBag.Esp = Esp;
            ViewBag.Est = est;

            return View();
        }
        public ActionResult IndexP()
        {
            var MensajeCorreo = db.MensajesCorreos.Where(x => x.Activo == 1).ToList();



            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.OrderBy(x => x.Descripcion_Jerarquia).ToList();
            var Perfil = db.Perfiles.ToList();
            var usuarios = db.Users.ToList();

            var Estatus = db.Estatus.Where(x => x.Estatus_ID > 1 && x.Estatus_ID < 10).ToList();

            //var cor = db.ConfiguracionCorreos.Select(x => new confcorreo { id = x.Configuracion_ID, cesa = x.IdUnidadesMedicas.NombreUnidad, proceso = x.Proceso, estatus = x.IdEstatus.Descripcion, nombre = x.IdApplicationUser.NombreCompleto, correo = x.IdApplicationUser.Email, rol = x.Id_Rol, link = x.link, activo = x.Activo })
            //    .GroupBy(y => y.nombre).ToList();

            var cor = db.Users.Where(x => x.IndAct).ToList();

            // List<confcorreo> confc = new List<confcorreo>();
            // foreach(var item in cor) {
            //     confcorreo c = new confcorreo();
            //     c.id = item.Id;
            //     c.nombre = item.NombreCompleto;
            //     c.st1 = db.ConfiguracionCorreos.Where(x => x.IdApplicationUser.Id == item.Id && x.Estatus_ID == 4).Select(x => x.IdEstatus.Estatus_ID).FirstOrDefault();
            //     c.st2 = db.ConfiguracionCorreos.Where(x => x.IdApplicationUser.Id == item.Id && x.Estatus_ID == 6).Select(x => x.IdEstatus.Estatus_ID).FirstOrDefault();
            //     c.st3 = db.ConfiguracionCorreos.Where(x => x.IdApplicationUser.Id == item.Id && x.Estatus_ID == 8).Select(x => x.IdEstatus.Estatus_ID).FirstOrDefault();
            //     c.st4 = db.ConfiguracionCorreos.Where(x => x.IdApplicationUser.Id == item.Id && x.Estatus_ID == 10).Select(x => x.IdEstatus.Estatus_ID).FirstOrDefault();
            //     c.activo = db.ConfiguracionCorreos.Where(x => x.IdApplicationUser.Id == item.Id && x.Estatus_ID == 10).Select(x => x.Activo).FirstOrDefault();
            //     confc.Add(c);
            //// var cor2 = cor.Select(x=> new confcorreo { id=x.Key.Id,st1=})
            // }
            ViewBag.MensajeCorreo = MensajeCorreo;
            ViewBag.Correo = cor;
            ViewBag.estatus = Estatus;
            ViewBag.usuarios = usuarios;

            ViewBag.Jerarquia = jerarquia;
            ViewBag.Perfil = Perfil;
            ViewBag.TipoPersona = tipopersona;
            ViewBag.Hospitales = UniMed;
            ViewBag.Esp = Esp;
            ViewBag.Est = est;

            return PartialView("Index");
        }
        public ActionResult GetUSer(string Id_User)
        {
            try
            {
                var query = (from User in db.Users
                             where User.Id == Id_User.ToString()
                             select new
                             {
                                 Id_Usuario = User.Id,
                                 nomcom = User.NombreCompleto,
                                 email = User.Email,
                                 username = User.UserName,
                                 Roles = (from r in db.Roles where r.Id == User.Roles.FirstOrDefault().RoleId select r.Name).FirstOrDefault()
                             }).FirstOrDefault();

                var result = new { User = query };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Error = "ErrorDetails" });
            }

        }

        public ActionResult ActMensaje(int IdMensaje, string Mensaje) {
            try
            {
                var m = db.MensajesCorreos.Find(IdMensaje);
                m.Mensaje = Mensaje;
                db.Entry(m).State = EntityState.Modified;
                db.SaveChanges();
                var result = new { r = 1,id= IdMensaje , Mensaje };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GuardarSt(string Id_User, int[] st,int[] um)
        {
            try
            {
                var stActuales = db.ConfiguracionCorreos.Where(x => x.UserID == Id_User).ToList();
                foreach (var item in stActuales) {
                    db.Entry(item).State = EntityState.Deleted;
                    db.SaveChanges();
                }



                if (st == null) {
                    var result2 = new { r = 1 };
                    return Json(result2, JsonRequestBehavior.AllowGet);
                }

                foreach (var idEst in st)
                {
                    foreach(var isUm in um) { 
                        ConfiguracionCorreos o = new ConfiguracionCorreos();
                        o.Id_UnidadMedica = isUm;
                        o.UserID = Id_User;
                        o.Estatus_ID = idEst;
                        o.Activo = 1;
                        db.ConfiguracionCorreos.Add(o);
                        db.SaveChanges();

                    }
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

        //    public ActionResult NuevoRegistro(int id, int proceso,int hospital, String autorizador, int estatus,String link,String Rol,int Activo)
        //{
        //    try
        //    {

        //        if (id == 0)
        //        {//nuevo registro
        //            ConfiguracionCorreos o = new ConfiguracionCorreos();

        //            o.Proceso = proceso;
        //            o.Id_UnidadMedica = hospital;
        //            o.UserID = autorizador;
        //            o.Estatus_ID = estatus;
        //            o.link = link;
        //            o.Id_Rol = Rol;
        //            o.Activo = Activo;
        //            db.ConfiguracionCorreos.Add(o);
        //            db.SaveChanges();


        //            var query = (from User in db.ConfiguracionCorreos
        //                         select new
        //                         {
        //                             Identificador = User.Configuracion_ID,
        //                             //unidad = User.Id_UnidadMedica,
        //                             unidad = User.IdUnidadesMedicas.NombreUnidad,
        //                             proc = User.Proceso,
        //                             estatus = User.IdEstatus.Descripcion,
        //                             username = User.IdApplicationUser.NombreCompleto,
        //                             email = User.IdApplicationUser.Email,
        //                             rol = User.Id_Rol,
        //                             links = User.link,
        //                             activo = User.Activo
        //                         }).ToArray();


        //            var result = new { r = 1,totales=query};
        //            return Json(result, JsonRequestBehavior.AllowGet);
        //        }
        //       else {

        //           // DatosGeneralesStarStaf d = db.DatosGeneralesStarStaf.Find(id);
        //            ConfiguracionCorreos d = db.ConfiguracionCorreos.Find(id);
        //            d.Proceso = proceso;
        //            d.Id_UnidadMedica = hospital;
        //            d.UserID = autorizador;
        //            d.Estatus_ID = estatus;
        //            d.link = link;
        //            d.Id_Rol = Rol;
        //            d.Activo = Activo;
        //            db.Entry(d).State = EntityState.Modified;
        //            db.SaveChanges();

        //            var query = (from User in db.ConfiguracionCorreos
        //                         where User.Configuracion_ID == id
        //                         select new
        //                         {
        //                             // unidad = User.Id_UnidadMedica,
        //                             unidad = User.IdUnidadesMedicas.NombreUnidad,
        //                             proc = User.Proceso,
        //                             estatus=User.IdEstatus.Descripcion,
        //                             username = User.IdApplicationUser.NombreCompleto,
        //                             email = User.IdApplicationUser.Email,
        //                             rol = User.Id_Rol,
                                    
        //                             links =User.link,
        //                             activo=User.Activo
        //                         }).FirstOrDefault();



        //            var result = new { r = 2 ,idServer=id,Valores=query};
        //            return Json(result, JsonRequestBehavior.AllowGet);

        //        }
                
        //    }
        //    catch (Exception e)
        //    {
        //        var result = new { r = 0, error = e };
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }

        //}

        public ActionResult GetUSere(string Id_User)
        {
            try
            {

                var query = (from User in db.Users
                            
                             where User.Id == Id_User
                             select new
                             {
                                 nombre=User.NombreCompleto,
                                 email=User.Email
                                 
                             }).FirstOrDefault();

                
                var estUs = db.ConfiguracionCorreos.Where(x => x.UserID == Id_User).ToList();

                var result = new { User = query, id = Id_User ,estUs};
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new { Error = "ErrorDetails" + e });
            }

        }
        public ActionResult AccionesUsuario(int Id_Usuario, int Est)
        {
            try
            {
                var Data = db.ConfiguracionCorreos.Find(Id_Usuario);
                Data.Activo = Est;
                db.Entry(Data).State = EntityState.Modified;
                db.SaveChanges();

                var result = new { R = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        //public ActionResult Eliminacion(int Id_Usuario)
        //{
        //    try
        //    {
        //        var Data = db.ConfiguracionCorreos.Find(Id_Usuario);
        //        db.ConfiguracionCorreos.Remove(Data);
        //        db.SaveChanges();


        //        var query = (from User in db.ConfiguracionCorreos
        //                     select new
        //                     {
        //                         Identificador = User.Configuracion_ID,
        //                         // unidad = User.Id_UnidadMedica,
        //                         unidad = User.IdUnidadesMedicas.NombreUnidad,
        //                         proc = User.Proceso,
        //                         estatus = User.IdEstatus.Descripcion,
        //                         username = User.IdApplicationUser.NombreCompleto,
        //                         email = User.IdApplicationUser.Email,
        //                         rol = User.Id_Rol,
        //                         links = User.link,
        //                         activo = User.Activo
        //                     }).ToArray();


        //        var result = new { R = 1 , datosBase=query};
        //       return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception e)
        //    {
        //        var result = new { R = 0 };
        //        return Json(result, JsonRequestBehavior.AllowGet);
        //    }
        //}



        // GET: ManteminientoCorreosAutorizados/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ManteminientoCorreosAutorizados/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ManteminientoCorreosAutorizados/Create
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

        // GET: ManteminientoCorreosAutorizados/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ManteminientoCorreosAutorizados/Edit/5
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

        // GET: ManteminientoCorreosAutorizados/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ManteminientoCorreosAutorizados/Delete/5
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
