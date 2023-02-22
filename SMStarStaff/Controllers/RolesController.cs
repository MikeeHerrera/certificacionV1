using Microsoft.AspNet.Identity.EntityFramework;
using SMStarStaff.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class RolesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Roles
        public ActionResult Index()
        {
            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];

            var Roles = (from a in db.Roles
                         select a
               ).ToList();
            ViewBag.Roles = Roles;
            var Funciones = (from F in db.Funciones
                             orderby F.Nombre
                             where F.Ind_Activo == true
                             select F).ToList();
            ViewBag.Funciones = Funciones;

           



            return View();
        }
        public ActionResult IndexP()
        {
            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];

            var Roles = (from a in db.Roles
                         select a
               ).ToList();
            ViewBag.Roles = Roles;
            var Funciones = (from F in db.Funciones
                             orderby F.Nombre
                             where F.Ind_Activo == true
                             select F).ToList();
            ViewBag.Funciones = Funciones;

           



            return PartialView("Index");
        }

        // GET: Roles/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Roles/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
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

        // GET: Roles/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Roles/Edit/5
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

        // GET: Roles/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Roles/Delete/5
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

        public ActionResult ObtenerInfoRol(string Rid)
        {
            try
            {
                var ObtenerRol = (from RL in db.Roles where RL.Id == Rid select new { RL.Id, RL.Name }).FirstOrDefault();

                var FxR = (from FR in db.FuncionesXRol
                           join fun in db.Funciones on FR.Id_Funcion equals fun.Id_Funcion
                           where FR.Id_Rol == ObtenerRol.Id && fun.Ind_Activo==true
                           select FR.Id_Funcion).ToList();

                var result = new
                {
                    Roles = ObtenerRol,
                    FxR = FxR
                };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new { Error = "error" });
            }
        }
        public ActionResult llenaTablaur(string id)
        {
            FuncionesGenericas FN = new FuncionesGenericas();
            var sql = "select u.Id,rol.RoleId, u.NombreCompleto, u.Email from AspNetUsers u inner join AspNetUserRoles rol on rol.UserId = u.Id inner join AspNetRoles r on r.Id = rol.RoleId where r.Id = '" + id + "' and rol.UserId != '" + Session["UserID"].ToString() + "' and u.IndAct=1";
            var Consulta = FN.EjectQJson(sql);
            var result = new { UxROl = Consulta };
            var RJs = Json(result, JsonRequestBehavior.AllowGet);
            RJs.MaxJsonLength = 2147483644;
            return RJs;
        }
        public ActionResult EliminaRol(string idUsu, string rid)
        {
            new FuncionesGenericas().EjectQ("DELETE FROM AspNetUserRoles WHERE UserId='" + idUsu + "'");
            var result = new { R = 1 };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AgregarRol2(string idp, string rol)
        {
            try
            {
                var sql = "select * from AspNetUserRoles a where a.UserId='" + idp + "' ";
                var c = new FuncionesGenericas().EjectQDt(sql);
                if (c.Rows.Count > 0)
                {
                    new FuncionesGenericas().EjectQ("DELETE FROM AspNetUserRoles WHERE UserId='" + idp + "'");
                }

                new FuncionesGenericas().EjectQ("insert into AspNetUserRoles (UserId, RoleId) values('" + idp + "','" + rol + "')");
                var result = new { R = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult llenaSelect(string id)
        {
            FuncionesGenericas FN = new FuncionesGenericas();
            //var sql = "select u.id, u.NombreCompleto from AspNetUsers u join AspNetUserRoles ur on ur.UserId=u.Id where ur.RoleId != '" + id+ "' and u.IndAct=1";
            var sql = "select u.id, u.NombreCompleto from AspNetUsers u left join AspNetUserRoles ur on ur.UserId = u.Id and u.IndAct=1 where u.IndAct=1 AND ur.RoleId  IS NULL or ur.RoleId != '" + id + "' AND u.Id != '" + Session["UserId"].ToString() + "'";// 
            var consulta = FN.EjectQJson(sql);
            var result = new { R = consulta };
            var RJs = Json(result, JsonRequestBehavior.AllowGet);
            RJs.MaxJsonLength = 2147483644;
            return RJs;
        }
        public ActionResult GRolD(string RId, string RN, int[] Func, int[] Func2)
        {
            try
            {

                var EResp = 0;
                var RolId = RId;
                if (RId == "")
                {
                    var ExisteRol = (from RL in db.Roles where RL.Name == RN select RL).Count();
                    if (ExisteRol == 0)
                    {
                        //var ObtenerURol = (from RL in db.Roles orderby RL.Id descending select RL).FirstOrDefault();
                        //var RolNID = Convert.ToInt16(ObtenerURol.Id) + 1;
                        IdentityRole Rol = new IdentityRole
                        {
                            Name = RN,

                        };
                        db.Roles.Add(Rol);
                        db.SaveChanges();
                        RolId = Rol.Id;
                        new FuncionesGenericas().EjectQ("UPDATE dbo.AspNetRoles SET Ind_Activo = 1, Discriminator = 'ApplicationRole' where Id = '" + RolId + "'");
                        //var estatusX = ejecutarConsulta("SELECT IndAct from dbo.AspNetRoles where Id = '" + RolId + "'", "DefaultConnection");
                        //var resultX = new {Resp = 1, RolId = RolId,  Est = estatusX };
                        //var RJss = Json(resultX, JsonRequestBehavior.AllowGet);
                        //RJss.MaxJsonLength = 2147483644;
                        //return RJss;
                        //var IdBit = new FuncionesGenericas().RBitacora("", Session["UserID"].ToString(), "Registro rol");
                    }
                    else
                    {
                        var result2 = new { Resp = 2, RolId = RolId };
                        var RJs2 = Json(result2, JsonRequestBehavior.AllowGet);
                        return RJs2;
                    }

                }
                else
                {
                    var Rol = db.Roles.Find(RId.ToString());
                    //var IdBit = new FuncionesGenericas().RBitacora("", Session["UserID"].ToString(), "Actualización rol");
                    Rol.Name = RN;
                    db.Entry(Rol).State = EntityState.Modified;
                    try
                    {
                        db.SaveChanges();
                    }
                    catch (Exception e)
                    {
                        var result2 = new { Resp = 2, RolId = 0 };
                        var RJs2 = Json(result2, JsonRequestBehavior.AllowGet);
                        return RJs2;
                    }
                    RolId = Rol.Id;
                }

                var funcionesXRol = (from fr in db.FuncionesXRol where fr.Id_Rol.ToString() == RolId.ToString() select fr).ToList();
                foreach (FuncionesXRol fr in funcionesXRol)
                {
                    var existe = false;
                    foreach (int idFunc in Func)
                    {
                        //Funciones f = db.Funciones.Find(idFunc);

                        if (idFunc == fr.Id_Funcion)
                        {
                            existe = true;
                            break;
                        }
                    }
                    if (existe == false)
                    {
                        db.FuncionesXRol.Remove(fr);
                        db.SaveChanges();
                    }

                }

                if (Func != null)
                {
                    foreach (int idFunc in Func)
                    {
                        //Funciones f = db.Funciones.Find(idFunc);
                        var existe = false;
                        foreach (FuncionesXRol fr2 in funcionesXRol)
                        {
                            foreach (int idFunc2 in Func)
                            {
                                if (idFunc == fr2.Id_Funcion)
                                {
                                    existe = true;
                                    break;
                                }
                            }
                        }
                        if (existe == false)
                        {
                            FuncionesXRol fr = new FuncionesXRol
                            {
                                Id_Rol = RolId,
                                Id_Funcion = idFunc
                            };

                            db.FuncionesXRol.Add(fr);
                            db.SaveChanges();
                        }
                    }
                }

                EResp = 1;
                var estatus = new FuncionesGenericas().EjectQJson("SELECT Ind_Activo from dbo.AspNetRoles where Id = '" + RolId + "'");

                var result = new { Resp = EResp, RolId = RolId, Est = estatus };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
                //return Json(new { EResp = 1, RolId = RolId, Est = estatus });

            }
            catch (Exception e)
            {
                var result2 = new { Resp = 3, RolId = 0 };
                var RJs2 = Json(result2, JsonRequestBehavior.AllowGet);
                return RJs2;
            }
        }
        public ActionResult AccionesRol(string Id_Rol, bool Est)
        {
            try
            {
                //var mamadas = "RolGlaseado";
                //var Data = db.Roles.Find(Id_Rol);
                new FuncionesGenericas().EjectQ("UPDATE dbo.AspNetRoles SET Ind_Activo ='" + Est + "' where Id = '" + Id_Rol + "'");
                var result = new { R = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
