using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using SMStarStaff.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class AdminUsersController : Controller
    {
        private ApplicationUserManager _userManager;
        public FuncionesGenericas FN = new FuncionesGenericas();
        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        // GET: AdminUsers
        private ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Index()
        {
            var Usuario = Session["UserID"].ToString();
            var userRoles = UserManager.GetRoles(Usuario);
            Session["Rol"] = userRoles[0];
            var RID = Session["Rol"].ToString();
            var ObtenerRol = (from Rl in db.Roles where Rl.Name == RID select Rl).FirstOrDefault();
            Session["RolId"] = ObtenerRol.Id.ToString();
            var Rol = Session["RolId"];
            //var RolInt = Convert.ToInt16(Rol);
            if (Rol.ToString() == "a3eec76a-a5b5-446b-8c86-fe3a37e25c3c")
            {
                var UMPU = (from PUUM in db.UnidadesMedicas
                            where PUUM.Ind_Activo == true
                            select PUUM).ToList();
                ViewBag.UniMed = UMPU;
            }
            else
            {
                var UMPU = (from uni in db.UnidadesMedicas where uni.Ind_Activo == true select uni).ToList();
                ViewBag.UniMed = UMPU;
            }

            var Autorizaciones = (from au in db.Catalogo_Autorizacion select au).ToList();
            ViewBag.Autorizaciones = Autorizaciones;

            var Usuarios = (from Us in db.Users
                                /*join R in db.Roles on Us.Roles.FirstOrDefault().RoleId equals R.id*/
                            select Us).ToArray();
            ViewBag.Usuarios = Usuarios;
            var Roles = (from a in db.Roles
                         select a
            ).ToList();

            var sql = "select u.*,r.Name from AspNetUsers u " +
                        " left join AspNetUserRoles ur " +
                        " on ur.UserId = u.Id " +
                        " left join AspNetRoles r " +
                        " on r.Id = ur.RoleId";
            FuncionesGenericas fn = new FuncionesGenericas();
            var U2 = fn.EjectQDt(sql);
            ViewBag.User2 = U2;

            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];
            ViewBag.Roles = Roles;
            return View();
        }
        public ActionResult IndexP()
        {
            var Usuario = Session["UserID"].ToString();
            var userRoles = UserManager.GetRoles(Usuario);
            Session["Rol"] = userRoles[0];
            var RID = Session["Rol"].ToString();
            var ObtenerRol = (from Rl in db.Roles where Rl.Name == RID select Rl).FirstOrDefault();
            Session["RolId"] = ObtenerRol.Id.ToString();
            var Rol = Session["RolId"];
            //var RolInt = Convert.ToInt16(Rol);
            if (Rol.ToString() == "a3eec76a-a5b5-446b-8c86-fe3a37e25c3c")
            {
                var UMPU = (from PUUM in db.UnidadesMedicas
                            where PUUM.Ind_Activo == true
                            select PUUM).ToList();
                ViewBag.UniMed = UMPU;
            }
            else
            {
                var UMPU = (from uni in db.UnidadesMedicas where uni.Ind_Activo == true select uni).ToList();
                ViewBag.UniMed = UMPU;
            }

            var Autorizaciones = (from au in db.Catalogo_Autorizacion select au).ToList();
            ViewBag.Autorizaciones = Autorizaciones;

            var Usuarios = (from Us in db.Users
                            select Us).ToList();

            ViewBag.Usuarios = Usuarios;
            var Roles = (from a in db.Roles
                         select a
            ).ToList();

            var sql = "select u.*,r.Name from AspNetUsers u " +
                        " left join AspNetUserRoles ur " +
                        " on ur.UserId = u.Id " +
                        " left join AspNetRoles r " +
                        " on r.Id = ur.RoleId";
            FuncionesGenericas fn = new FuncionesGenericas();
            var U2 = fn.EjectQDt(sql);
            ViewBag.User2 = U2;



            ViewBag.Nombre = Session["Nombre"];
            ViewBag.Rol = Session["Rol"];
            ViewBag.UIngreso = Session["UIngreso"];
            ViewBag.Roles = Roles;
            return PartialView("Index");
        }

        // GET: AdminUsers/Details/5
        public ActionResult GetUSer(string Id_User)
        {
            try
            {
                var query = (from User in db.Users
                             where User.Id == Id_User.ToString()
                             select new
                             {
                                 Autorizacion=User.Catalogo_Autorizacion_ID,
                                 Id_Usuario = User.Id,
                                 nomcom = User.NombreCompleto,
                                 email = User.Email,
                                 username = User.UserName,
                                 Roles = (from r in db.Roles where r.Id == User.Roles.FirstOrDefault().RoleId select r.Name).FirstOrDefault()
                             }).FirstOrDefault();

                var uniMed = (from Med in db.UsuarioxUmedica
                              join user in db.Users on Med.UserID equals user.Id
                              where Med.UserID == Id_User
                              select Med.Id_UnidadMedica).ToList();

                var result = new { User = query, Umed = uniMed };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Error = "ErrorDetails"+e });
            }

        }
        // GET: AdminUsers/Create
        public ActionResult Create(string Id, string NombreCompleto, string Email, string UserName, string CeSa, string RoleId, string Contraseña, string Autorizacion)
        {
            try
            {
                var Estatus = false;
                var usID = 0;
                var cesa = CeSa.Split(',');
                var userFac = new ApplicationUser();
                var query = (from User in db.Users
                             where User.Id == Id
                             select new { User.Id, User.UserName, User.Email, User.Catalogo_Autorizacion_ID}).ToList();

                if (query.Count == 0)
                {
                    var queryNN = (from NN in db.Users
                                   where NN.UserName == UserName
                                   select NN).ToList();

                    if (queryNN.Count > 0)
                    {
                        return Json(new { Error = "El usuario ya existe en la base de datos" });
                    }
                    else
                    {
                        userFac = new ApplicationUser
                        {
                            NombreCompleto = NombreCompleto,
                            UserName = UserName,
                            Email = Email,
                            IndAct = true,
                            Catalogo_Autorizacion_ID = Autorizacion.ToString(),

                        };
                        if (Contraseña == null || Contraseña == "")
                        {
                            Contraseña = "Inicio.18";
                            userFac.PasswordHash = UserManager.PasswordHasher.HashPassword(Contraseña);
                        }
                        

                        var TodoOk = UserManager.Create(userFac, Contraseña);

                        

                        if (TodoOk.Succeeded)
                        {
                            db.SaveChanges();
                            //new FuncionesGenericas().RBitacora("", Session["UserID"].ToString(), "Registro usuario");
                            string cesas = "";
                            if (cesa.Length > 0)
                            {
                                for (var i = 0; i < cesa.Length; i++)
                                {
                                    try
                                    {
                                        var aux = Convert.ToInt32(cesa[i]);
                                        var hospital = (from hospT in db.UnidadesMedicas
                                                        join UxUM in db.UsuarioxUmedica on hospT.Id_UnidadMed equals UxUM.Id_UnidadMedica
                                                        where hospT.Id_UnidadMed == aux && UxUM.UserID == userFac.Id
                                                        select hospT).FirstOrDefault();
                                        if (hospital == null)
                                        {
                                            var permisosHospital = new UsuarioxUmedica
                                            {
                                                UserID = userFac.Id,
                                                Id_UnidadMedica = aux
                                            };

                                            db.UsuarioxUmedica.Add(permisosHospital);
                                            db.SaveChanges();
                                        }

                                    }
                                    catch (Exception e)
                                    {
                                        var HuboUnErrorNiPedo = ":(";
                                    }

                                }
                                //var resultRol = UserManager.AddToRole(userFac.Id, Rol);
                                //var ListaLlena = "";
                            }
                            else
                            {
                                return Json(new { Error = "ErrorCesa" });
                            }
                            try { var result = UserManager.AddToRole(userFac.Id, RoleId); } catch (Exception e) { }

                        }
                        Estatus = userFac.IndAct;
                        return Json(new { R = 1, Id = userFac.Id, Est = Estatus });
                    }

                }
                else
                {
                    try
                    {
                        //var IdBit = new FuncionesGenericas().RBitacora("", Session["UserID"].ToString(), "Actualización usuario");
                        if (Contraseña == null)
                            Contraseña = "";

                        userFac = UserManager.FindById(query[0].Id);
                        userFac.NombreCompleto = NombreCompleto;
                        userFac.Email = Email;
                        userFac.Catalogo_Autorizacion_ID = Autorizacion.ToString();
                        
                        //userFac.UserName = UserName;
                        //if (Contraseña != "")
                        //{
                        //    userFac.PasswordHash = Contraseña;
                        //    var resetToken = UserManager.GeneratePasswordResetToken(Id);
                        //    IdentityResult passwordChangeResult = UserManager.ResetPassword(Id, resetToken, Contraseña);
                        //}
                        var adminresult = UserManager.Update(userFac);
                        //var IdBit3 = new FuncionesGenericas().RBitacora(10, "Actualización usuario", "AdminUsers/Index", Session["UserID"].ToString(), Session["Nombre"].ToString(), Id.ToString(), IdBit);
                        var usuarioH = (from puh in db.UsuarioxUmedica where puh.UserID == userFac.Id select puh).ToList();
                        foreach (UsuarioxUmedica item in usuarioH)
                        {
                            db.UsuarioxUmedica.Remove(item);
                            db.SaveChanges();
                        }
                        string cesas = "";
                        if (cesa.Length > 0)
                        {
                            for (var i = 0; i < cesa.Length; i++)
                            {
                                try
                                {
                                    var aux = Convert.ToInt32(cesa[i]);
                                    var hospital = (from hospT in db.UnidadesMedicas
                                                    join UxUM in db.UsuarioxUmedica on hospT.Id_UnidadMed equals UxUM.Id_UnidadMedica
                                                    where hospT.Id_UnidadMed == aux && UxUM.UserID == userFac.Id
                                                    select hospT).FirstOrDefault();
                                    if (hospital == null)
                                    {
                                        var permisosHospital = new UsuarioxUmedica
                                        {
                                            UserID = userFac.Id,
                                            Id_UnidadMedica = aux
                                        };

                                        db.UsuarioxUmedica.Add(permisosHospital);
                                        db.SaveChanges();
                                    }
                                }
                                catch (Exception e)
                                {
                                    var Error = ":(";
                                }
                            }
                        }
                        var roles = UserManager.GetRoles(query[0].Id);
                        UserManager.RemoveFromRoles(query[0].Id, roles.ToArray());
                        try { var result = UserManager.AddToRole(userFac.Id, RoleId); } catch (Exception e) { }


                    }
                    catch (Exception e)
                    {
                        return Json(new { R = 0 });
                    }

                }
                Estatus = userFac.IndAct;
                //var res = 1;
                //usID = Convert.ToInt32(userFac.Id);
                //return result2 = new { Est = Estatus, R = res, Id = usID };
                return Json(new { R = 1, Id = userFac.Id, Est = Estatus });


            }
            catch (Exception e)
            {
                return Json(new { R = 0 });
            }
        }
        public ActionResult AccionesUsuario(string Id_Usuario, bool Est)
        {
            try
            {
                var Data = db.Users.Find(Id_Usuario);
                Data.IndAct = Est;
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
    }
}
