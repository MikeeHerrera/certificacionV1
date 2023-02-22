using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Dynamic;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Data.Entity;
using System.Data;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using System.Globalization;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class AltaController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public FuncionesGenericas FN = new FuncionesGenericas();
        // GET: Alta
        public ActionResult Index()
        {
            var Usuario = Session["UserID"].ToString();
            var UMPU = (from PUUM in db.UsuarioxUmedica where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true select PUUM).ToList();
            ViewBag.Hospitales = UMPU;

            var InsCer = (from c in db.ConsejoEspecialidad select c).ToList();
            ViewBag.InsCer = InsCer;

            var CR = (from cr in db.Catalogo_Ramos select cr).ToList();
            ViewBag.CR = CR;

            var CIU = (from c in db.Estado select c).ToList();
            ViewBag.Estados = CIU;

            var CDC = (from cdc in db.Catalogo_Dias_Credito select cdc).ToList();
            ViewBag.CDC = CDC;

            var TP = (from t in db.TipoPersonas select t).ToList();
            ViewBag.TP = TP;

            var BN = (from b in db.Banco select b).ToList();
            ViewBag.Bancos = BN;

            var PS = (from paises in db.Paises select paises).ToList();
            ViewBag.Paises = PS;

            var PR = (from p in db.Perfiles select p).ToList();
            ViewBag.PR = PR;

            var JQ = (from j in db.Jerarquia where j.Activo==1 select j).ToList();
            ViewBag.JQ = JQ;

            var ES = (from e in db.Especialidad where e.Activo==1 select e).ToList();
            ViewBag.ES = ES;

            var CAC = (from a in db.Catalogo_Actividad_Economica select a).ToList();
            ViewBag.CatalogoActividadEconomica = CAC;

            return View();
        }

        public ActionResult IndexP()
        {
            var Usuario = Session["UserID"].ToString();
            var UMPU = (from PUUM in db.UsuarioxUmedica where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true select PUUM).ToList();
            ViewBag.Hospitales = UMPU;

            var InsCer = (from c in db.ConsejoEspecialidad select c).ToList();
            ViewBag.InsCer = InsCer;

            var CR = (from cr in db.Catalogo_Ramos select cr).ToList();
            ViewBag.CR = CR;

            var CDC = (from cdc in db.Catalogo_Dias_Credito select cdc).ToList();
            ViewBag.CDC = CDC;

            var CIU = (from c in db.Estado select c).ToList();
            ViewBag.Estados = CIU;

            var TP = (from t in db.TipoPersonas select t).ToList();
            ViewBag.TP = TP;

            var BN = (from b in db.Banco select b).ToList();
            ViewBag.Bancos = BN;

            var PS = (from paises in db.Paises select paises).ToList();
            ViewBag.Paises = PS;

            var PR = (from p in db.Perfiles select p).ToList();
            ViewBag.PR = PR;

            var JQ = (from j in db.Jerarquia where j.Activo == 1  select j).ToList();
            ViewBag.JQ = JQ;

            var ES = (from e in db.Especialidad where e.Activo == 1 select e).ToList();
            ViewBag.ES = ES;

            var CAC = (from a in db.Catalogo_Actividad_Economica select a).ToList();
            ViewBag.CatalogoActividadEconomica = CAC;

            return PartialView("Index");
        }

        public ActionResult bConv(int id)
        {
            try
            {


                var e = db.Convenio.Find(id);
                var id2 = e.NumRegistro;


                db.Convenio.Remove(e);
                db.SaveChanges();

                //como es edicion se regresa a estatus 1
                
                var d1 = db.DatosGeneralesStarStaf.Find(id2);
                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id2 + "/Solicitud" + id2 + ".pdf")))
                {
                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + id2 + "/Solicitud" + id2 + ".pdf"));
                }
                d1.Estatus_ID = 1;
                d1.EnvioDatos = 1;//tambien se manda a validacion
                d1.FechaModi = DateTime.Now;

                db.Entry(d1).State = EntityState.Modified;
                db.SaveChanges();

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);


            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DelDoc(int idDoc) {
            var m = db.Documento.Find(idDoc);
            var idaux = m.NumRegistro;
            var reg = m.NumRegistro;

            string filePath = string.Empty;
            string path = Server.MapPath("~/Documentos/" + m.NumRegistro + "/");

            filePath = path + Path.GetFileName(idDoc + ".pdf");
            System.IO.File.Delete(filePath);

            m.completo = 0;
            m.NombreOriginal = "";
            db.Entry(m).State = EntityState.Deleted;
            db.SaveChanges();
            FN.Bitacora(2, reg, Session["UserID"].ToString(), m, db);

            //como es edicion se regresa a estatus 1

            var d9 = db.DatosGeneralesStarStaf.Find(idaux);
            if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + idaux + "/Solicitud" + idaux + ".pdf")))
            {
                System.IO.File.Delete(Server.MapPath("~/Documentos/" + idaux + "/Solicitud" + idaux + ".pdf"));
            }
            d9.Estatus_ID = 1;
            d9.EnvioDatos = 1;//tambien se manda a validacion

            d9.FechaModi = DateTime.Now;

            db.Entry(d9).State = EntityState.Modified;
            db.SaveChanges();

            var result = new { r = 1 };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult eliminaArchivo(int idDoc,int v) {
            try
            {
                var m = db.Documento.Find(idDoc);
                var idaux = m.NumRegistro;
                var reg = m.NumRegistro;
                var ext = "";

                string filePath = string.Empty;
                string path = Server.MapPath("~/Documentos/" + m.NumRegistro + "/");

                if (v == 1) {
                    ext = Path.GetExtension(m.NombreOriginalVerifica);
                    filePath = path + Path.GetFileName(idDoc + "v" + ext);
                    if (System.IO.File.Exists(filePath))
                     System.IO.File.Delete(filePath);
                }
                else { 
                    
                    ext = Path.GetExtension(m.NombreOriginal);
                    filePath = path + Path.GetFileName(idDoc + ext);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }

                m.completo = 0;
                m.NombreOriginal = "";
                db.Entry(m).State = EntityState.Modified;
                db.SaveChanges();

                FN.Bitacora(2, reg, Session["UserID"].ToString(), m, db);

                //como es edicion se regresa a estatus 1

                var d9 = db.DatosGeneralesStarStaf.Find(idaux);
                 if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + idaux + "/Solicitud" + idaux + ".pdf")))
            {
                System.IO.File.Delete(Server.MapPath("~/Documentos/" + idaux + "/Solicitud" + idaux + ".pdf"));
            }
                d9.Estatus_ID = 1;
                d9.EnvioDatos = 1;//tambien se manda a validacion
                d9.FechaModi = DateTime.Now;
                db.Entry(d9).State = EntityState.Modified;
                db.SaveChanges();



                var result = new { r = 1, DOC = m,tipo=m.CatDocumento.TipoDocumento_ID };

                //Se elimina el registro de la base de datos
                db.Entry(m).State = EntityState.Deleted;

                //Se busca el registro de la tabla Actividad Economica
                //Para eliminarlo junto con el archivo
                var AEs = (from ae in db.ActividadEconomica
                          where ae.Documento_ID == idDoc
                          select ae);

                foreach (var obj in AEs) {
                    db.ActividadEconomica.Remove(obj);
                }

                db.SaveChanges();
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult getMunicipios(int id) {
            try {
                var m = (from mu in db.Municipio where mu.Estado_ID == id select mu).ToArray();
                var result = new { r = 1, DOC = m };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult validaCuRf(int id,string curp, string rfc) {
            try
            {
                var c1 = 0;
                var c3 = 0;
                if (id == 0) 
                {
                    var c = (from d in db.DatosGeneralesStarStaf where d.CURP == curp select d).FirstOrDefault();
                    
                    if (c != null)
                    {
                        c1 = 1;
                    }
                    var c2 = (from d2 in db.DatosGeneralesStarStaf where d2.RFC == rfc select d2).FirstOrDefault();
                    
                    if (c2 != null)
                    {
                        c3 = 1;
                    }
                }
                var result = new { r = 1,curp=c1,rfc=c3 };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult CosnultaRegistro(int id, int tipo) {
            try{
                
                ////PermisosHospital p = new PermisosHospital();

                //si tipo == 1 generamos un nuevo registro
                if (tipo == 1) {
                    var i = agregarRegistro(id);

                    id = i;
                }

                DatosGeneralesStarStaf d = new DatosGeneralesStarStaf();

                if (id > 0)
                {
                    d = db.DatosGeneralesStarStaf.Find(id);
                    //verificamos documentos
                    var s = (from m in db.GetMedicosCreden where m.IdMedico == d.IdMedico select m).OrderByDescending(x=>x.NumRegistro).FirstOrDefault();
                    if (s!=null) {
                       
                        var dDestino = (from d1 in db.Documento where d1.NumRegistro == id select d1).ToList();

                        foreach (Documento x in dDestino)
                        {
                            

                            //string filePath = string.Empty;
                            //string path = Server.MapPath("~/Documentos/" + x.NumRegistro + "/");
                            //if (!Directory.Exists(path))
                            //{ Directory.CreateDirectory(path); }

                            string filePath2 = string.Empty;
                            string path2 = Server.MapPath("~/Documentos/" + x.NumRegistro + "/");

                            if (Directory.Exists(path2))
                            {
                                try
                                {
                                    if (x.QuienVerifica != null) { 
                                    if (x.QuienVerifica.Trim() != "") {
                                        var dOrigen = (from d1 in db.Documento where d1.NumRegistro == s.RegistroVigente && x.Catalogo_Documento_ID==d1.Catalogo_Documento_ID && x.NombreOriginalVerifica==d1.NombreOriginalVerifica && x.TipoVerifica==d1.TipoVerifica
                                                       select d1).FirstOrDefault();
                                        string path = Server.MapPath("~/Documentos/" + s.NumRegistro + "/");

                                        if (!System.IO.File.Exists(System.IO.Path.Combine(path2, x.Documento_ID + "v.pdf")))
                                          {
                                        string sourceFile = System.IO.Path.Combine(path, dOrigen.Documento_ID + "v.pdf");
                                        string destFile = System.IO.Path.Combine( path2, x.Documento_ID + "v.pdf");
                                        System.IO.File.Copy(sourceFile, destFile, true);
                                        }
                                    }
                                    }
                                }
                                catch (Exception efile)
                                {
                                    Console.Write(efile);
                                }
                            }
                        }
                    }

                    // var d2 = (from d1 in db.Documento where d1.NumRegistro == d.NumRegistro select d1).ToList();


                    // p = db.PermisosHospital.Where(x => x.NumRegistro == d.NumRegistro).FirstOrDefault();
                }

                var sql = (from m in db.GetMedicosCreden where m.IdMedico == d.IdMedico select m).FirstOrDefault();

                string GiroEmpresa = (from GE in db.Catalogo_Ramos where GE.Descripcion == d.GiroEmpresa
                                      select GE.CodigoSAP).FirstOrDefault();

                var result = new { r = 1, DatosG=d ,PermisosH="", MC = sql, GiroEmpresa = GiroEmpresa};
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public int agregarRegistro(int id) {

            var dg = db.DatosGeneralesStarStaf.Find(id);
            
            DatosGeneralesStarStaf d = new DatosGeneralesStarStaf();

            
            DateTime localDate = DateTime.Now;
            d.FechaRegistro = localDate;
            d.Nombre = dg.Nombre;
            d.ApellidoPaterno = dg.ApellidoPaterno;
            d.ApellidoMaterno = dg.ApellidoMaterno;



            d.FechaNacimiento = dg.FechaNacimiento;
            d.Direccion = dg.Direccion;
            d.NoInt = dg.NoInt;
            d.NoExt = dg.NoExt;
            d.Colonia = dg.Colonia;
            d.Ciudad = dg.Ciudad;

            
                d.Estado_ID = dg.Estado_ID;
            
                d.Municipio_ID = dg.Municipio_ID;

            d.CodigoPostal = dg.CodigoPostal;
            d.TelCelular = dg.TelCelular;
            d.TelCasa = dg.TelCasa;
            d.Nacionalidad = dg.Nacionalidad;
            d.TelConsultorio1 = dg.TelConsultorio1;
            d.TelConsultorio2 = dg.TelConsultorio2;
            d.Email = dg.Email;
            d.Sexo = dg.Sexo;
            d.RFC = dg.RFC;
            d.CURP = dg.CURP;
            d.TipoPersona_ID = dg.TipoPersona_ID;
            d.Comentarios = dg.Comentarios;
            d.Id_UnidadMed = dg.Id_UnidadMed;
            d.Jerarquia_ID = dg.Jerarquia_ID;
            d.Perfil_ID = dg.Perfil_ID;
            d.Estatus_ID = 1;
            d.IdMedico = dg.IdMedico;
            d.EnvioDatos = 0;
            d.FechaModi = DateTime.Now;

             if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
            {
                System.IO.File.Delete(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"));
            }

            db.DatosGeneralesStarStaf.Add(d);
            db.SaveChanges();

            string variable = "";

            for (int pos = 0; pos < 9 - d.NumRegistro.ToString().Length; pos++)
            {
                variable += "0";
            }
            var aux4 = "R";
            if (d.Jerarquia_ID == 1)
                aux4 = "C";
            else if (d.Jerarquia_ID == 3)
                aux4 = "T";

            d.folio = db.UnidadesMedicas.Where(x => x.Id_UnidadMed == d.Id_UnidadMed).Select(x => x.Codigo).FirstOrDefault().ToString() + "" + variable + d.NumRegistro.ToString() + ""+aux4;
            db.Entry(d).State = EntityState.Modified;
            db.SaveChanges();

            FN.Bitacora(1, d.NumRegistro, Session["UserID"].ToString(), d, db);

            var Usuario = Session["UserID"].ToString();
            var c = new Bitcomentarios();
            c.NumRegsitro = d.NumRegistro;
            c.UserID = Usuario;
            c.Comentario = "";

            c.NumRegsitro = d.NumRegistro;
            c.JerarquiaID = d.Jerarquia_ID;
            c.status = d.Estatus_ID;


            c.Fecha = DateTime.Now;
            /*db.Entry(c).State = EntityState.Added;
            db.SaveChanges();*/
            db.Bitcomentarios.Add(c);
            db.SaveChanges();

            //clonamos especialidades
            var e = (from es in db.EspecialidadesXSolicitud where es.NumRegistro == dg.NumRegistro select es).ToList();

            foreach (EspecialidadesXSolicitud x in e)
            {
                EspecialidadesXSolicitud aux = new EspecialidadesXSolicitud();
                aux.NumRegistro = d.NumRegistro;
                aux.Especialidad_ID = x.Especialidad_ID;
                db.EspecialidadesXSolicitud.Add(aux);
                db.SaveChanges();
            }

            //clonamos los convenios que pueda tener asgnados
            var c2 = (from c1 in db.Convenio where c1.NumRegistro == dg.NumRegistro select c1).ToList();

            foreach (Convenio x in c2) {
                Convenio aux = new Convenio();
                aux.NumRegistro = d.NumRegistro;
                aux.NumAseguradora = x.NumAseguradora;
                aux.Nombre = x.Nombre;

                db.Convenio.Add(aux);
                db.SaveChanges();
            }

            //clonamos documentos
            var d2 = (from d1 in db.Documento where d1.NumRegistro == dg.NumRegistro select d1).ToList();

            foreach (Documento x in d2) {
                Documento aux = new Documento();
                aux.NumRegistro = d.NumRegistro;
                aux.Catalogo_Documento_ID = x.Catalogo_Documento_ID;
                aux.NumeroDocumento = x.NumeroDocumento;
                aux.NombreDocumento = x.NombreDocumento;
                aux.FechaDocumento = x.FechaDocumento;
                aux.Consejo = x.Consejo;
                aux.InicioVigencia = x.InicioVigencia;
                aux.FinVigencia = x.FinVigencia;
                aux.NombreEspecialidad = x.NombreEspecialidad;
                aux.GeneroDocumento = x.GeneroDocumento;
                aux.NombreOriginal = x.NombreOriginal;
                aux.FechaNacimiento = x.FechaNacimiento;
                aux.completo = x.completo;
                aux.idEspecialidad = x.idEspecialidad;
                aux.QuienVerifica = x.QuienVerifica;
                aux.LugarVerifica = x.LugarVerifica;
                aux.TipoVerifica = x.TipoVerifica;
                aux.FechaVerifica = x.FechaVerifica;
                aux.NombreOriginalVerifica = x.NombreOriginalVerifica;
                aux.revisadoDGO = x.revisadoDGO;
                aux.revisadoJur = x.revisadoJur;
                aux.rechazado = x.rechazado;
                aux.ifePass = x.ifePass;

                db.Documento.Add(aux);
                db.SaveChanges();

                /*fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                            var tipo = Path.GetExtension(fileContent.FileName);
                            string filePath = string.Empty;
                            string path = Server.MapPath("~/Documentos/" + doc2.NumRegistro + "/");
                            if (!Directory.Exists(path))
                            { 
                            Directory.CreateDirectory(path); 
                            }
                            else { 
                            System.IO.DirectoryInfo di = new DirectoryInfo(path); 
                            System.IO.File.Delete(path+ Path.GetFileName(id + tipo)); 
                            }
                            filePath = path + Path.GetFileName(id + tipo);
                            fileContent.SaveAs(filePath);
                            var d = db.Documento.Find(id);
                            d.NombreOriginal = fileContent.FileName;
                            d.completo = 1;
                            db.Entry(d).State = EntityState.Modified;
                            db.SaveChanges();*/

                string filePath = string.Empty;
                string path = Server.MapPath("~/Documentos/" + aux.NumRegistro + "/");
                if (!Directory.Exists(path))
                { Directory.CreateDirectory(path); }

                string filePath2 = string.Empty;
                string path2 = Server.MapPath("~/Documentos/" + dg.NumRegistro + "/");

                if (Directory.Exists(path2)) {
                    try {
                        string sourceFile = System.IO.Path.Combine(path2, x.Documento_ID + ".pdf");
                        string destFile = System.IO.Path.Combine(path, aux.Documento_ID + ".pdf");
                        System.IO.File.Copy(sourceFile, destFile, true);
                        if (System.IO.File.Exists(System.IO.Path.Combine(path2, x.Documento_ID + "v.pdf"))) {
                             sourceFile = System.IO.Path.Combine(path2, x.Documento_ID + "v.pdf");
                             destFile = System.IO.Path.Combine(path, aux.Documento_ID + "v.pdf");
                            System.IO.File.Copy(sourceFile, destFile, true);
                        }
                    }
                    catch (Exception efile) {
                        Console.Write(efile);
                    }
                    
                }

                


            }

            var idR = d.NumRegistro;


            return idR;
        }

        public ActionResult FileType(int id,int v)
        {
            try
            {
                Documento d = db.Documento.Find(id);

                var n = ""; 
                var ext = "";
                if (v == 1)
                {
                     n =  d.NombreOriginalVerifica;
                     ext =  Path.GetExtension(n);
                    ext = 'v' + ext;
                }
                else {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                }
                var result = new { r = 1, ext = ext ,id};
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult FileTypeContratos(int id)
        {
            try
            {
                ContratosXProveedor d = db.ContratosXProveedor.Find(id);

                var n = "";
                var ext = "";
               
                n = d.NombreOriginal;
                ext = Path.GetExtension(n);
                var result = new { r = 1, ext = ext, id };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        } 
        
        public ActionResult DeleteContrato(int id)
        {
            try
            {
                ContratosXProveedor d = db.ContratosXProveedor.Find(id);

                int numReg = d.NumRegistro;
                bool Recargar = false;
                
                //Eliminamos el documento de la carpeta
                var ext = "";
                ext = Path.GetExtension(d.NombreOriginal);
                string filePath = string.Empty;
                string path = Server.MapPath("~/Documentos/" + numReg + "/");
                filePath = path + Path.GetFileName("Contrato"+ id + ext);
                if (System.IO.File.Exists(filePath)) {
                    System.IO.File.Delete(filePath);
                }

                //Eliminamos el registro de la base
                db.ContratosXProveedor.Remove(d);
                db.SaveChanges();

                int contratos = (from c in db.ContratosXProveedor 
                                 where c.NumRegistro == numReg
                                 select c).Count();

                if (contratos == 0) {
                    Documento CXP = db.Documento.Where(x => x.NumRegistro.Equals(numReg) && x.Catalogo_Documento_ID == 55).FirstOrDefault();
                    db.Documento.Remove(CXP);
                    db.SaveChanges();
                    Recargar = true;
                }

                var result = new { r = 1, Recargar = Recargar};
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult FileTypeAnexos(int id)
        {
            try
            {
                AnexosXProveedor d = db.AnexosXProveedor.Find(id);

                var n = "";
                var ext = "";

                n = d.NombreOriginal;
                ext = Path.GetExtension(n);
                var result = new { r = 1, ext = ext, id };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult FileTypeCartas(int id)
        {
            try
            {
                CartasXProveedor d = db.CartasXProveedor.Find(id);

                var n = "";
                var ext = "";

                n = d.NombreOriginal;
                ext = Path.GetExtension(n);
                var result = new { r = 1, ext = ext, id };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DeleteAnexo(int id)
        {
            try
            {
                AnexosXProveedor d = db.AnexosXProveedor.Find(id);

                int numReg = d.NumRegistro;
                bool Recargar = false;

                //Eliminamos el documento de la carpeta
                var ext = "";
                ext = Path.GetExtension(d.NombreOriginal);
                string filePath = string.Empty;
                string path = Server.MapPath("~/Documentos/" + numReg + "/");
                filePath = path + Path.GetFileName("Anexo" + id + ext);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                //Eliminamos el registro de la base
                db.AnexosXProveedor.Remove(d);
                db.SaveChanges();

                int anexos = (from c in db.AnexosXProveedor
                                 where c.NumRegistro == numReg
                                 select c).Count();

                if (anexos == 0)
                {
                    Documento AXP = db.Documento.Where(x => x.NumRegistro.Equals(numReg) && x.Catalogo_Documento_ID == 63).FirstOrDefault();
                    db.Documento.Remove(AXP);
                    db.SaveChanges();
                    Recargar = true;
                }

                var result = new { r = 1, Recargar = Recargar };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteCarta(int id)
        {
            try
            {
                CartasXProveedor d = db.CartasXProveedor.Find(id);

                int numReg = d.NumRegistro;
                bool Recargar = false;

                //Eliminamos el documento de la carpeta
                var ext = "";
                ext = Path.GetExtension(d.NombreOriginal);
                string filePath = string.Empty;
                string path = Server.MapPath("~/Documentos/" + numReg + "/");
                filePath = path + Path.GetFileName("Carta" + id + ext);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                //Eliminamos el registro de la base
                db.CartasXProveedor.Remove(d);
                db.SaveChanges();

                int carta = (from c in db.CartasXProveedor
                             where c.NumRegistro == numReg
                              select c).Count();

                if (carta == 0)
                {
                    Documento AXP = db.Documento.Where(x => x.NumRegistro.Equals(numReg) && x.Catalogo_Documento_ID == 60).FirstOrDefault();
                    db.Documento.Remove(AXP);
                    db.SaveChanges();
                    Recargar = true;
                }

                var result = new { r = 1, Recargar = Recargar };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaSOAPMontoAnual(string RFC, string Ejercicio)
       {
           try
           {
                WSMontoAnualSAP.ZWS_IMPORTE_COMPA_RFC Cliente = new WSMontoAnualSAP.ZWS_IMPORTE_COMPA_RFC();

                WSMontoAnualSAP.ZmfWsImporteCompaRfc Proveedor = new WSMontoAnualSAP.ZmfWsImporteCompaRfc();

                Proveedor.Rfc = RFC;

                Proveedor.Ejercicio = Ejercicio;

                var x = Cliente.ZmfWsImporteCompaRfc(Proveedor);

                var result = new { r = 1, MontoAnual = x.Importe };

                return Json(result, JsonRequestBehavior.AllowGet);
           }
           catch (Exception e)
           {
               var result = new { r = 0, error = e };
               return Json(result, JsonRequestBehavior.AllowGet);
           }
       }

       
       public ActionResult ConsultaSOAPListaNegra(string RFC) {
           try {
                //Pruduccion
                //WSListaNegra.ZWS_VALIDACION_RFC_69B Cliente = new WSListaNegra.ZWS_VALIDACION_RFC_69B();

                //QA
                WSListaNegra.Z_WS_VALIDACION_RFC_69B Cliente = new WSListaNegra.Z_WS_VALIDACION_RFC_69B();

                WSListaNegra.ZmfWsValidaRfc69b PRoveedor = new WSListaNegra.ZmfWsValidaRfc69b();

                PRoveedor.Rfc = RFC;

                var x = Cliente.ZmfWsValidaRfc69b(PRoveedor);

                var result = new { r = 1, stsListaNegra = x.Status};
                return Json(result, JsonRequestBehavior.AllowGet);
           }
           catch (Exception e)
           {
               var result = new { r = 0, error = e };
               return Json(result, JsonRequestBehavior.AllowGet);
           }
       }

        public ActionResult AValidacion(int Numreg) {
            try
            {
                var usuario = db.DatosGeneralesStarStaf.Find(Numreg);

                List<Catalogo_Documento> catalogoDocumentos = (from CA in db.Catalogo_Documento select CA).ToList();

                //var CopiaDocumento = catalogoDocumentos;
                List<Catalogo_Documento> CopiaDocumento = (from CA in db.Catalogo_Documento select CA).ToList();

                string MontoAnual = usuario.MontoAnual;

                string MontoEsperado = usuario.MontoEsperado;

                string substring = "";

                if (MontoAnual != "$0" && MontoAnual != null && MontoAnual != "") {
                    substring = MontoAnual.Substring(1, MontoAnual.Length - 1);
                }

                else {
                    substring = MontoEsperado.Substring(1, MontoEsperado.Length - 1);
                }

                Decimal CantidadMontoAnual = System.Convert.ToDecimal(substring);

                //REpse
                Catalogo_Documento REPSE = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(59)).FirstOrDefault();

                CopiaDocumento.Remove(REPSE);

                //Anexos
                Catalogo_Documento Anexos = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(63)).FirstOrDefault();

                CopiaDocumento.Remove(Anexos);

                //Fisica
                if (usuario.TipoPersona_ID == 1)
                {
                    Catalogo_Documento Acta = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(47)).FirstOrDefault();
                    CopiaDocumento.Remove(Acta);
                }

                var espe = (from es in db.EspecialidadesXSolicitud
                            join desc in db.Especialidad on es.Especialidad_ID equals desc.Especialidad_ID
                            where es.NumRegistro == Numreg
                            select desc.Descripcion).ToList();

                //Se remueve contratos y se verifica ContratoXProveedor
                Catalogo_Documento Contratos = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(55)).FirstOrDefault();
                CopiaDocumento.Remove(Contratos);

                //Se remueve carta y se verifica CartaXProveedor
                Catalogo_Documento Carta = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(60)).FirstOrDefault();
                CopiaDocumento.Remove(Carta);

                //Si no encuentra en las especialidades MAterial y Medicamentos
                //remueve el aviso y la licencia

                if (!espe.Any(x => x.Equals("MATERIALES Y MEDICAMENTOS")))
                {
                    Catalogo_Documento Aviso = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(61)).FirstOrDefault();
                    Catalogo_Documento Licencia = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(62)).FirstOrDefault();

                    CopiaDocumento.Remove(Aviso);
                    CopiaDocumento.Remove(Licencia);
                }

                //Remueve carta distribuidor autorizado
                if (usuario.Tipo_Distribuidor == 1) { 
                    Catalogo_Documento Carta_Distribuidor = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(60)).FirstOrDefault();
                    CopiaDocumento.Remove(Carta_Distribuidor);
                }

                //Remueve Documentos de Certificacion
                //Si el MontoAnual es menor a $100,000.00
                Decimal MontoAnualMinimo = 100000;

                List<Documento> documentos;

                List<ContratosXProveedor> CXP = (from CP in db.ContratosXProveedor 
                                                       where CP.NumRegistro == Numreg
                                                       select CP).ToList();

                List<CartasXProveedor> CaXP = (from CP in db.CartasXProveedor
                                                 where CP.NumRegistro == Numreg
                                                 select CP).ToList();

                if (CantidadMontoAnual <= MontoAnualMinimo) {
                    foreach (var Documento in catalogoDocumentos)
                    {
                        if (Documento.TipoDocumento_ID == 3) {
                            CopiaDocumento.Remove(Documento);
                        }
                    }
                    documentos = (from d in db.Documento
                                  join cd in db.Catalogo_Documento on d.Catalogo_Documento_ID equals cd.Catalogo_Documento_ID
                                  where d.NumRegistro == Numreg && cd.TipoDocumento_ID == 2 && d.Catalogo_Documento_ID != 55 
                                        && d.Catalogo_Documento_ID != 63 && d.Catalogo_Documento_ID != 60
                                  select d).ToList();
                }

                else { 
                    documentos = (from d in db.Documento
                                    where d.NumRegistro == Numreg && d.Catalogo_Documento_ID != 55 && d.Catalogo_Documento_ID != 63
                                      && d.Catalogo_Documento_ID != 60
                                    select d).ToList();
                }

                //Remueve carta distribuidor autorizado en caso de haberlo subido en el otro portal
                if (usuario.Tipo_Distribuidor == 1)
                {
                    Documento Carta_Distribuidor = documentos.Where(x => x.Catalogo_Documento_ID.Equals(60)).FirstOrDefault();
                    documentos.Remove(Carta_Distribuidor);
                }


                bool validacion = true;
                bool verificacion = true;

                

                //Todos los documentos correspondientes
                foreach (var documento in CopiaDocumento) {
                    if (documentos.Any(x => x.Catalogo_Documento_ID.Equals(documento.Catalogo_Documento_ID))) 
                    {
                        continue;
                    }
                    else
                    {
                        validacion = false;
                        break;
                    }
                }

                //Todos los documentos correspondientes verificados
                if (documentos.Any(x => x.Validacion.Equals(false) && x.NombreDocumento != "NO")) {
                    verificacion = false;
                }

                if (CantidadMontoAnual >= MontoAnualMinimo)
                {
                    //Todos los contratos de la tabla ContratosXProveedor verificados
                    if (CXP.Any(x => x.Validacion.Equals(false)))
                    {
                        verificacion = false;
                    }

                    if (CaXP.Any(x => x.Validacion.Equals(false))) 
                    {
                        verificacion = false;
                    }
                }


                catalogoDocumentos = (from CA in db.Catalogo_Documento select CA).ToList();

                CopiaDocumento = (from CA in db.Catalogo_Documento select CA).ToList();

                if (validacion && usuario.Estatus_ID.Equals(1) && verificacion)
                {
                    if (CantidadMontoAnual < MontoAnualMinimo) {
                        usuario.Estatus_ID = 17;
                    }
                    else
                    {
                        usuario.Estatus_ID = 12;
                    }

                    db.SaveChanges();
                }

                var result = new { r = validacion, estatus = usuario.Estatus_ID };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult BCoin(string nombre, string apa, string ama, string fNac) {
            try
            {
                var nomc = nombre + ' ' + apa + ' ' + ama;
                var repetido = FN.EjectQJson("SELECT d.Nombre,d.ApellidoPaterno,d.ApellidoMaterno,d.NumRegistro,um.NombreUnidad,d.IdMedico,d.folio,d.FechaNacimiento,Sexo FROM DatosGeneralesStarStaf as d " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed  WHERE   d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno LIKE '%" + nomc + "%' COLLATE Latin1_General_CI_AI");

                if (repetido.Length >2)
                {
                    var RJs = Json(new { r = 1, repetido = repetido }, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }

                var result = new { r = 2 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GData(int? id, string fecha, string nombre, string apa, string ama, string fNac, string Nac, string calle, string col,
                                    string ciudad, int est, int mun, string cp, string celu, string casa, string con1, string con2, 
                                    string email, string sexo, string rfc, int tp, int ph, string comen, int unimed, int jerar,
                                    int perfil, string reg, string curp, string inte, string exte,int unimedt, int tipo_persona,
                                    int pais_id, string nombreComercial, string razonSocial, string monto_anual, string giro_empre,
                                    string dias, string cumple, string antiguedad, int tipo_dist, bool lista_negra,string monto_esperado,
                                    string ejercicio) {

            try
            {
                string pathCombine = Path.Combine(Server.MapPath("~/Documento/"),"4070.pdf");
                //FN.btnGeneratePDFFileForProviders(4070, pathCombine);

                if (id == 0) {//nuevo registro
                    DateTime oDateFn = Convert.ToDateTime(fNac);
                    var tempf = Convert.ToDateTime(fNac);
                    var repetido = (from u in db.DatosGeneralesStarStaf
                                    where u.Nombre == nombre && u.ApellidoPaterno == apa && u.ApellidoMaterno == ama  
                                    && u.FechaNacimiento== tempf && u.NombreComercial == nombreComercial 
                                    && u.RazonSocial == razonSocial
                                    select u).FirstOrDefault();

                    if (repetido!=null) {
                        return Json(new { r = 3, id = 0, repetido }, JsonRequestBehavior.AllowGet);
                    }
                    DatosGeneralesStarStaf d = new DatosGeneralesStarStaf();

                    DateTime oDate = Convert.ToDateTime(fecha);
                    d.FechaRegistro = oDate;
                    tipo_persona = System.Convert.ToInt32(tipo_persona);

                    //Persona fisica
                    if (tipo_persona == 1)
                    {
                        d.Nombre = nombre.ToUpper();
                        d.ApellidoPaterno = apa.ToUpper();
                        d.ApellidoMaterno = ama.ToUpper();
                        d.NombreComercial = "";
                        d.RazonSocial = "";
                        d.Antiguedad = DateTime.Today;
                    }

                    //Persona Moral
                    else if (tipo_persona == 2) {
                        d.Nombre = "";
                        d.ApellidoPaterno = "";
                        d.ApellidoMaterno = "";
                        d.NombreComercial = nombreComercial.ToUpper();
                        d.RazonSocial = razonSocial.ToUpper();
                        DateTime antig = Convert.ToDateTime(antiguedad);
                        d.Antiguedad = antig;
                    }

                    d.ProveedorGUID = GenerateRandomNumber(); //Numero aleatorio
                    d.FechaNacimiento = oDateFn;
                    d.Direccion = calle;
                    d.NoInt = inte;
                    d.NoExt = exte;
                    d.Colonia = col;
                    d.Ciudad = ciudad;
                    if (est != 0)
                    {
                        d.Estado_ID = est;
                    }
                    if (mun != 0)
                    {
                        d.Municipio_ID = mun;
                    }

                    d.CodigoPostal = cp;
                    d.TelCelular = celu;
                    d.TelCasa = casa;
                    d.Nacionalidad = Nac;
                    d.TelConsultorio1 = con1;
                    d.TelConsultorio2 = con2;
                    d.Email = email;
                    d.Sexo = sexo;
                    d.RFC = rfc;
                    d.CURP = curp;
                    d.TipoPersona_ID = tipo_persona;
                    d.Pais_ID = pais_id;
                    d.Comentarios = comen;
                    d.MontoAnual = monto_anual;
                    d.MontoEsperado = monto_esperado;
                    d.AnioEjercicio = ejercicio;
                    d.GiroEmpresa = giro_empre;
                    d.DiasCredito = dias;
                    
                    d.Tipo_Distribuidor = tipo_dist;
                    d.DiasCheck = System.Convert.ToBoolean((System.Convert.ToInt32(cumple)));

                    d.Id_UnidadMed = unimed;
                    d.UnidadTerminoRegistro = (unimedt == 0 ? unimed:unimedt);
                    d.Jerarquia_ID = 1;//por default al inicio del registro
                    d.Perfil_ID = perfil;
                    d.Estatus_ID = 1;
                    d.EnvioDatos = 1;//por default se inicia en 1
                    d.FechaModi = DateTime.Now;
                    d.ListaNegra = lista_negra;


                    db.DatosGeneralesStarStaf.Add(d);
                    db.SaveChanges();

                    
                    string variable = "";

                    for (int pos = 0; pos < 9-d.NumRegistro.ToString().Length; pos++)
                    {
                        variable += "0";
                    }
                    d.folio=db.UnidadesMedicas.Where(x=> x.Id_UnidadMed==d.Id_UnidadMed).Select(x=> x.Codigo).FirstOrDefault().ToString()+ ""+ variable+ d.NumRegistro.ToString() + "R";
                    

                    DataTable idTurno=FN.EjectQDt("SELECT min ( distinct number) as id FROM master..spt_values WHERE number BETWEEN 1 and(SELECT max(SUBSTRING(IdMedico,4,20)) FROM DatosGeneralesStarStaf  where IdMedico is not null) AND number NOT IN(SELECT SUBSTRING(IdMedico,4,20) FROM DatosGeneralesStarStaf  where IdMedico is not null) ");
                    var idToca = idTurno.Rows[0][0].ToString();
                    string idm = "";
                    if (String.IsNullOrEmpty(idToca))
                    {
                        idToca = d.NumRegistro.ToString();
                    }
                    
                        
                        for (int pos = 0; pos < 5 - idToca.Length; pos++)
                        {
                            idm += "0";
                        }

                    

                    var idmedt = "1100" + idm+ idToca;
                    d.IdMedico = idmedt.Trim();
                    db.Entry(d).State = EntityState.Modified;
                    db.SaveChanges();


                    FN.Bitacora(1, d.NumRegistro, Session["UserID"].ToString(),d,db);

                    var Usuario = Session["UserID"].ToString();
                    var c = new Bitcomentarios();
                    c.NumRegsitro = d.NumRegistro;
                    c.UserID = Usuario;
                    c.Comentario = "";

                    c.NumRegsitro = d.NumRegistro;
                    c.JerarquiaID = d.Jerarquia_ID;
                    c.status = d.Estatus_ID;


                    c.Fecha = DateTime.Now;
                    /*db.Entry(c).State = EntityState.Added;
                    db.SaveChanges();*/
                    db.Bitcomentarios.Add(c);
                    db.SaveChanges();

                    var idR = d.NumRegistro;
                    string GiroEmpresa = "";

                    try
                    {
                        GiroEmpresa = (from ge in db.Catalogo_Ramos
                                       where ge.Descripcion.Equals(d.GiroEmpresa)
                                       select ge.CodigoSAP).FirstOrDefault();
                    }
                    catch (Exception)
                    {
                        GiroEmpresa = "Error";
                    }

                    var result = new { r = 1, id=d.NumRegistro, dg =d, GiroEmpresa = GiroEmpresa };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else{//Se actualiza el registro
                    DatosGeneralesStarStaf d = db.DatosGeneralesStarStaf.Find(id);

                    bool ActualizacionSAPRequerida = false;

                    CamposActualizacionSAP CAS = new CamposActualizacionSAP() {
                        NombreComercial = nombreComercial,
                        RazonSocial = razonSocial,
                        CP = cp,
                        Distrito = col,
                        Email = email,
                        Calle = calle,
                        Numero = exte,
                        Pais = pais_id,
                        Poblacion = mun,
                        RFC = rfc,
                        Telefono = celu
                    };

                    ActualizacionSAPRequerida = ActualizacionSAP(d, CAS);

                    DateTime oDate = Convert.ToDateTime(fecha);
                    tipo_persona = System.Convert.ToInt32(tipo_persona);

                    //Cuando una persona viene de preregistro no tiene folio
                    //pero si tiene numero de registro por lo tanto
                    //debe de entrar a este if para poder generarle un folio
                    //un nuevo registro se le asigna folio y numero de registro
                    //al se creado

                    if(d.folio == null){
                        string variable = "";

                        for (int pos = 0; pos < 9 - d.NumRegistro.ToString().Length; pos++)
                        {
                            variable += "0";
                        }
                        d.folio = db.UnidadesMedicas.Where(x => x.Id_UnidadMed == d.Id_UnidadMed).Select(x => x.Codigo).FirstOrDefault().ToString() + "" + variable + d.NumRegistro.ToString() + "R";
                        d.Estatus_ID = 1;
                    }

                    //Persona fisica
                    if (tipo_persona == 1)
                    {
                        d.Nombre = nombre.ToUpper();
                        d.ApellidoPaterno = apa.ToUpper();
                        d.ApellidoMaterno = ama.ToUpper();
                        d.NombreComercial = "";
                        d.RazonSocial = "";
                        d.Antiguedad = DateTime.Today;
                    }

                    //Persona Moral
                    else if (tipo_persona == 2)
                    {
                        d.Nombre = "";
                        d.ApellidoPaterno = "";
                        d.ApellidoMaterno = "";
                        d.NombreComercial = nombreComercial.ToUpper();
                        d.RazonSocial = razonSocial.ToUpper();
                        DateTime antig = Convert.ToDateTime(antiguedad);
                        d.Antiguedad = antig;
                    }

                    d.FechaRegistro = oDate;

                    DateTime oDateFn = Convert.ToDateTime(fNac);
                    d.FechaNacimiento = oDateFn;
                    d.Direccion = calle;
                    d.NoInt = inte;
                    d.NoExt = exte;
                    d.Colonia = col;
                    d.Ciudad = ciudad;
                    if (est != 0)
                    {
                        d.Estado_ID = est;
                    }
                    if (mun != 0) { 
                    d.Municipio_ID = mun;
                    }
                    d.CodigoPostal = cp;
                    d.TelCelular = celu;
                    d.TelCasa = casa;
                    d.TelConsultorio1 = con1;
                    d.TelConsultorio2 = con2;
                    d.Email = email;
                    d.Sexo = sexo;
                    d.Nacionalidad = Nac;
                    d.RFC = rfc;
                    d.CURP = curp;
                    d.TipoPersona_ID = tp;
                    d.Pais_ID = pais_id;
                    d.Comentarios = comen;
                    d.Id_UnidadMed = unimed;
                    d.TipoPersona_ID = tipo_persona;
                    d.MontoAnual = monto_anual;
                    d.MontoEsperado = monto_esperado;
                    d.AnioEjercicio = ejercicio;
                    d.GiroEmpresa = giro_empre;
                    d.DiasCredito = dias;
                    d.ListaNegra = lista_negra;
                    
                    d.Tipo_Distribuidor = tipo_dist;
                    d.DiasCheck = System.Convert.ToBoolean((System.Convert.ToInt32(cumple)));
                    d.UnidadTerminoRegistro = (unimedt == 0 ? unimed : unimedt);
                    d.FechaModi = DateTime.Now;
                    d.Perfil_ID = perfil;

                    if (d.Estatus_ID == 16 || d.Estatus_ID == 15)
                    {
                        d.Estatus_ID = 1;
                        if (d.Estatus_ID == 16)
                        {
                            LimpiarValidaciones(d.NumRegistro);
                        }
                    }

                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"));
                    }
                    db.Entry(d).State = EntityState.Modified;
                    db.SaveChanges();

                    FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    string GiroEmpresa = "";

                    try {
                        GiroEmpresa = (from ge in db.Catalogo_Ramos
                                       where ge.Descripcion.Equals(d.GiroEmpresa)
                                       select ge.CodigoSAP).FirstOrDefault();
                    }
                    catch (Exception) {
                        GiroEmpresa = "Error";
                    }

                    string Error = "";

                    if (ActualizacionSAPRequerida)
                    {
                        WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = FN.CrearProveedorSAP(d.NumRegistro, 12);

                        Error = Response.V_MENSAJE;

                    }
                    

                    //FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), p ="", db);
                    var result = new { r = 2, id = d.NumRegistro, dg = d, GiroEmpresa = GiroEmpresa, Error = Error, ActualizacionSAP = ActualizacionSAPRequerida};
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult gEsp(string inf) {
            try {
                var filas = JsonConvert.DeserializeObject<List<ExpandoObject>>(inf);
                var a = "";
                foreach (dynamic x in filas)
                {
                    if (x.idReg == 0) {//SecurityAuthorize registra como nuevo
                        /*
                         "id": data[i][0],
                    "idReg": data[i][1],
                    "idEsp": data[i][2],
                    "idDatos": id,*/
                        EspecialidadesXSolicitud e = new EspecialidadesXSolicitud();
                        e.Especialidad_ID = Convert.ToInt32(x.idEsp);
                        e.NumRegistro = Convert.ToInt32(x.idDatos);
                        db.EspecialidadesXSolicitud.Add(e);
                        db.SaveChanges();
                        FN.Bitacora(1, e.NumRegistro, Session["UserID"].ToString(), e, db);


                    }

                    //Console.WriteLine("Código: " + prod.codigo + " - Cantidad: " + prod.cantidad);

                }
                /*EspecialidadesXSolicitud e = new EspecialidadesXSolicitud();
                e.Especialidad_ID = idEsp;
                e.NumRegistro = idDatos;
                db.EspecialidadesXSolicitud.Add(e);
                db.SaveChanges();*/

                var result = new { r = 1};
                return Json(result, JsonRequestBehavior.AllowGet);

                
            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public bool ActualizacionSAP(DatosGeneralesStarStaf Proveedor, CamposActualizacionSAP Modificacion)
        {

            if (Proveedor.RazonSocial != Modificacion.RazonSocial) { 
                return true;
            }

            if (Proveedor.NombreComercial != Modificacion.NombreComercial) {
                return true;
            }

            if (Proveedor.RFC != Modificacion.RFC) {
                return true;
            }

            if (Proveedor.Pais_ID != Modificacion.Pais) {
                return true;
            }

            if (Proveedor.Municipio_ID != Modificacion.Poblacion){
                return true;
            }

            if (Proveedor.Colonia != Modificacion.Distrito) {
                return true;
            }

            if (Proveedor.CodigoPostal != Modificacion.CP) {
                return true;
            }

            if (Proveedor.Direccion != Modificacion.Calle) {
                return true;
            }

            if (Proveedor.NoExt != Modificacion.Numero) {
                return true;
            }

            if (Proveedor.TelCelular != Modificacion.Telefono) {
                return true;
            }

            if (Proveedor.Email != Modificacion.Email) {
                return true;
            }

            return false;
        }

        public bool ActualizacionSAPDocumento(int NumReg, CamposBancoActualizacionSAP Modificacion) {

            Documento documento = (from d in db.Documento
                                   where d.NumRegistro == NumReg && d.Catalogo_Documento_ID == 45
                                   select d).FirstOrDefault(); 

            if (documento.NombreDocumento != Modificacion.NombreTitular) {
                return true;
            }

            if (documento.NumeroDocumento != Modificacion.NumeroCuenta) {
                return true;
            }

            if (documento.GeneroDocumento != Modificacion.Banco) {
                return true;
            }

            return false;
        }

        public ActionResult bEsp(int id)
        {
            try
            {
                var e = db.EspecialidadesXSolicitud.Find(id);
                var id2 = e.NumRegistro;

                var doctos = (from d in db.Documento where d.NumRegistro == e.NumRegistro && d.idEspecialidad == e.Especialidad_ID select d).ToList();

                foreach (Documento d in doctos) {
                    db.Documento.Remove(d);
                    db.SaveChanges();
                }

                db.EspecialidadesXSolicitud.Remove(e);
                db.SaveChanges();

                //como es edicion se regresa a estatus 1

                var d1 = db.DatosGeneralesStarStaf.Find(id2);
                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id2 + "/Solicitud" + id2 + ".pdf")))
                {
                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + id2 + "/Solicitud" + id2 + ".pdf"));
                }
                d1.EnvioDatos = 1;

                d1.FechaModi = DateTime.Now;

                db.Entry(d1).State = EntityState.Modified;
                db.SaveChanges();

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);


            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult getEsp(int id) {
            try {
                var e = (from exs in db.EspecialidadesXSolicitud
                         where exs.NumRegistro == id
                         select new {
                             EspecialidadesXSolicitud_ID= exs.EspecialidadesXSolicitud_ID,
                             NumRegistro=exs.NumRegistro,
                             Especialidad_ID=exs.Especialidad_ID,
                             Descripcion=exs.Especialidad.Descripcion,
                             ProveedorSAP_ID = exs.ProveedorSAP_ID,
                             MontoEsperado = exs.MontoEsperado,
                             MontoAnual = exs.MontoAnual,
                         }).ToList();

                var result = new { r = 1, doc = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public string GenerateRandomNumber()
        {
            int number = 0;
            bool repetido = false;
            Random random = new Random();
            number = random.Next(1, 2147483640);
            var ids = (from guid in db.DatosGeneralesStarStaf select guid.ProveedorGUID).ToList();
            foreach (var id in ids)
            {
                if (id != null)
                {
                    if (id.Equals(number.ToString()))
                    {
                        repetido = true;
                        break;
                    }
                }
            }
            if (repetido)
            {
                return GenerateRandomNumber();
            }
            else
            {
                return number.ToString();
            }
        }


        public ActionResult getConv(int id)
        {
            try
            {
                var e = (from exs in db.Convenio
                         where exs.NumRegistro == id
                         select new
                         {
                             IdConvenio = exs.IdConvenio,
                             NumAseguradora = exs.NumAseguradora,
                             Nombre = exs.Nombre
                             
                         }).ToList();

                var result = new { r = 1, doc = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GuardaConvenio(int id, string numero, string nombre)
        {
            try
            {
                var find = db.Convenio.Where(x => x.NumAseguradora == numero && x.NumRegistro == id).ToList();

                if (find.Count() == 0)
                {
                    var conv = new Convenio();
                    conv.NumAseguradora = numero;
                    conv.Nombre = nombre;
                    conv.NumRegistro = id;
                    db.Convenio.Add(conv);
                    db.SaveChanges();
                    FN.Bitacora(1, id, Session["UserID"].ToString(), conv, db);

                    //como es edicion se regresa a estatus 1
                    
                    var d1 = db.DatosGeneralesStarStaf.Find(id);
                     if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"));
                    }
                    d1.Estatus_ID = 1;
                    d1.EnvioDatos = 1;

                    d1.FechaModi = DateTime.Now;

                    db.Entry(d1).State = EntityState.Modified;
                    db.SaveChanges();


                    var result = new { r = 1, conv };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else {
                    var result = new { r = 2 };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult CosnultaConvenios()
        {
            try
            {
                //var m = FN.EjectQJsonFactura("select Id_Aseguradora,NumAseguradora,Nombre from Aseguradora");
                var m = FN.EjectQJsonFactura("Select t1.Id_Aseguradora as Id,t1.Rfc as Rfc, t1.Nombre as Nombre from ( select Id_Aseguradora, Rfc, translate(Nombre,'ÁÉÍÓÚ','AEIOU') as Nombre, ROW_NUMBER() OVER(PARTITION BY Rfc ORDER BY Rfc) AS NumeroFila from Aseguradora ) t1 where t1.NumeroFila = 1");
                //var m = FN.EjectQJson("select Id,Rfc,Nombre from Aseguradoras");

                var result = new { r = 1, conv = m };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult llenaDocAdm(int id ) {
            FuncionesGenericas fn = new FuncionesGenericas();
            try
            {
                var sol = db.DatosGeneralesStarStaf.Find(id);
                var perfil = sol.Perfil;
                //var Query = "select df.Catalogo_Documento_ID as iddoc,Documento,d.Documento_ID,d.NumRegistro from DocumentosXPerfil as df " +
                //    "inner join Catalogo_Documento as cd on df.Catalogo_Documento_ID = cd.Catalogo_Documento_ID " +
                //    "left join Documento as d on d.Catalogo_Documento_ID=cd.Catalogo_Documento_ID and d.NumRegistro=" + id + " " +
                //    " where Perfil_ID in (" + perfil.configuracion + ")";
                var Query = "select cd.Catalogo_Documento_ID as iddoc,Documento ,d.Documento_ID,d.NumRegistro,d.completo " +
                           "from Catalogo_Documento as cd " +
                           "left join Documento as d on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID and d.NumRegistro = " + id + " " +
                           "where TipoDocumento_ID = 2";
                var doctos = fn.EjectQJson(Query);
                var result = new {r=1, doctos = doctos, id, nPerfil=perfil.Descripcion_Perfil, gen=sol };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new
                {
                  r=0,  Error = e.Message
                });
            }
        }


        public ActionResult ConsultaAd(int id)
        {
            FuncionesGenericas fn = new FuncionesGenericas();
            try
            {
                var espe = (from es in db.EspecialidadesXSolicitud
                            join desc in db.Especialidad on es.Especialidad_ID equals desc.Especialidad_ID
                            where es.NumRegistro == id select desc.Descripcion).ToList();

                var sol = db.DatosGeneralesStarStaf.Find(id);
                var perfil = sol.Perfil;
                //var Query = "select df.Catalogo_Documento_ID as iddoc,Documento,d.Documento_ID,d.NumRegistro from DocumentosXPerfil as df " +
                //    "inner join Catalogo_Documento as cd on df.Catalogo_Documento_ID = cd.Catalogo_Documento_ID " +
                //    "left join Documento as d on d.Catalogo_Documento_ID=cd.Catalogo_Documento_ID and d.NumRegistro=" + id + " " +
                //    " where Perfil_ID in (" + perfil.configuracion + ")";
                var Query = "select cd.Catalogo_Documento_ID as iddoc,Documento ,d.Documento_ID,d.NumRegistro,d.completo " +
                           "from Catalogo_Documento as cd " +
                           "left join Documento as d on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID and d.NumRegistro = " + id + " " +
                           "where TipoDocumento_ID = 3";
                var doctos = fn.EjectQJson(Query);
                var result = new { r = 1, doctos = doctos, id, nPerfil = perfil.Descripcion_Perfil, gen = sol, tipo_prov = espe };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new
                {
                    r = 0,
                    Error = e.Message
                });
            }
        }

        public ActionResult gDocAdm(int idDocumento, int Reg, int idDocCat, string fecha, string nombre, string genero,
                                    string fechaNa,string numero,string AnioVig ,int inePass, string Banco, string Consejo,
                                    string Observaciones, string titulares, string capital, bool validado, string clientes,
                                    string monto_clientes, string FinVig, string carta)
        {
            try
            {
                if (idDocCat == 55)
                {

                    var documento = (from dc in db.Documento 
                                     where dc.Catalogo_Documento_ID == 55 && dc.NumRegistro == Reg
                                     select dc).Count();

                    if (documento == 0) {
                        Documento Contratos = new Documento()
                        {
                            NumRegistro = Reg,
                            Validacion = false,
                            Catalogo_Documento_ID = idDocCat,
                            FechaDocumento = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900")),
                            NombreDocumento = nombre,
                            GeneroDocumento = genero,
                            NumeroDocumento = numero,
                            rechazado = 0,
                            revisadoDGO = 0,
                            revisadoJur = 0,
                            Observaciones = "SIN OBSERVACIONES",
                            InicioVigencia = (AnioVig != "" ? Convert.ToDateTime(AnioVig) : Convert.ToDateTime("01-01-1900")),
                            FinVigencia = (FinVig != "" ? Convert.ToDateTime(FinVig) : Convert.ToDateTime("01-01-1900")),
                            completo = 1
                        };

                        db.Documento.Add(Contratos);
                        db.SaveChanges();
                    }

                    if (idDocumento == 0)
                    { //Nuevo contrato
                        ContratosXProveedor CXP = new ContratosXProveedor()
                        {
                            InicioVigencia = Convert.ToDateTime(AnioVig),
                            FinVigencia = Convert.ToDateTime(FinVig),
                            Concepto = nombre,
                            FechaDeRegistro = DateTime.Now,
                            NumRegistro = Reg,
                            Observaciones = Observaciones,
                            Validacion = false

                        };

                        db.ContratosXProveedor.Add(CXP);
                        db.SaveChanges();

                        var result = new { r = 1, id = "Contrato" + CXP.ContratosXProveedor_ID };
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }

                else if (idDocCat == 63)
                {

                    var documento = (from dc in db.Documento
                                     where dc.Catalogo_Documento_ID == 63 && dc.NumRegistro == Reg
                                     select dc).Count();

                    if (documento == 0)
                    {
                        Documento Contratos = new Documento()
                        {
                            NumRegistro = Reg,
                            Validacion = false,
                            Catalogo_Documento_ID = idDocCat,
                            FechaDocumento = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900")),
                            NombreDocumento = nombre,
                            GeneroDocumento = genero,
                            NumeroDocumento = numero,
                            Consejo = "",
                            rechazado = 0,
                            revisadoDGO = 0,
                            revisadoJur = 0,
                            Observaciones = "SIN OBSERVACIONES",
                            InicioVigencia = (AnioVig != "" ? Convert.ToDateTime(AnioVig) : Convert.ToDateTime("01-01-1900")),
                            FinVigencia = (FinVig != "" ? Convert.ToDateTime(FinVig) : Convert.ToDateTime("01-01-1900")),
                            completo = 1
                        };

                        db.Documento.Add(Contratos);
                        db.SaveChanges();
                    }

                    if (idDocumento == 0)
                    { //Nuevo Anexo
                        AnexosXProveedor AXP = new AnexosXProveedor()
                        {
                            NombreDocumento = nombre,
                            FechaDeRegistro = DateTime.Now,
                            NumRegistro = Reg,
                            Observaciones = Observaciones,
                            Validacion = false

                        };

                        db.AnexosXProveedor.Add(AXP);
                        db.SaveChanges();

                        var result = new { r = 1, id = "Anexo" + AXP.AnexoXProveedor_ID };
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }

                else if (idDocCat == 60)
                {

                    var documento = (from dc in db.Documento
                                     where dc.Catalogo_Documento_ID == 60 && dc.NumRegistro == Reg
                                     select dc).Count();

                    if (documento == 0)
                    {
                        Documento Contratos = new Documento()
                        {
                            NumRegistro = Reg,
                            Validacion = false,
                            Catalogo_Documento_ID = idDocCat,
                            FechaDocumento = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900")),
                            NombreDocumento = nombre,
                            GeneroDocumento = genero,
                            NumeroDocumento = numero,
                            Consejo = "",
                            rechazado = 0,
                            revisadoDGO = 0,
                            revisadoJur = 0,
                            Observaciones = "SIN OBSERVACIONES",
                            InicioVigencia = (AnioVig != "" ? Convert.ToDateTime(AnioVig) : Convert.ToDateTime("01-01-1900")),
                            FinVigencia = (FinVig != "" ? Convert.ToDateTime(FinVig) : Convert.ToDateTime("01-01-1900")),
                            completo = 1
                        };

                        db.Documento.Add(Contratos);
                        db.SaveChanges();
                    }
                    else {
                        var Carta = (from dc in db.Documento
                                    where dc.Catalogo_Documento_ID == 60 && dc.NumRegistro == Reg
                                    select dc).FirstOrDefault();

                        Carta.NombreDocumento = nombre;
                        db.SaveChanges();
                    }

                    if (nombre != "NO")
                    { //Nueva Carta
                        CartasXProveedor CXP = new CartasXProveedor()
                        {
                            NombreDocumento = carta,
                            FechaDeRegistro = DateTime.Now,
                            NumRegistro = Reg,
                            Observaciones = Observaciones,
                            Validacion = false
                        };

                        db.CartasXProveedor.Add(CXP);
                        db.SaveChanges();

                        var result = new { r = 1, id = "Carta" + CXP.CartaXProveedor_ID };
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }

                if (idDocumento == 0)//nuevo registro
                {
                    //if (AnioVig == "")
                    //    AnioVig = "01-01-1900";

                    //if (FinVig == "")
                    //    FinVig = "01-01-1900";

                    Documento d = new Documento();
                    d.NumRegistro = Reg;
                    d.Validacion = false;
                    d.Catalogo_Documento_ID = idDocCat;
                    DateTime oDate = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900")); 
                    d.FechaDocumento = oDate;
                    d.NombreDocumento = nombre;
                    d.GeneroDocumento = genero;
                    d.NumeroDocumento = numero;
                    d.rechazado = 0;
                    d.revisadoDGO = 0;
                    d.revisadoJur = 0;

                    try
                    {
                        DateTime FVDate = Convert.ToDateTime(FinVig);
                        DateTime localDate = Convert.ToDateTime(AnioVig);
                        d.InicioVigencia = localDate;
                        d.FinVigencia = FVDate;
                    }
                    catch (Exception)
                    {
                        d.InicioVigencia = Convert.ToDateTime("01-01-1900");
                        d.FinVigencia = Convert.ToDateTime("01-01-1900");
                    }

                    if (idDocCat == 42)
                    {
                        d.NombreDocumento = "";
                    }

                    else {
                        d.NombreDocumento = nombre;
                    }

                    DateTime oDate2 = Convert.ToDateTime("12-12-2099");
                    if (FinVig == "") { 
                        d.FinVigencia = oDate2;
                    }
                    d.FechaNacimiento = (fechaNa != "" ? Convert.ToDateTime(fechaNa) : Convert.ToDateTime("01-01-1900"));
                    d.ifePass = inePass;
                    d.QuienVerifica = Banco;
                    d.Consejo = Consejo;
                    //d.Validacion = validado;
                    d.Observaciones = (Observaciones.Length == 0) ? "SIN OBSERVACIONES" : Observaciones;

                    using (var context = new ApplicationDbContext())
                    {
                        context.Documento.Add(d);
                        context.SaveChanges();

                        int Documento_ID = d.Documento_ID;
                        
                        //Constancia de situación fiscal
                        if (idDocCat == 42)
                        {
                            List<string> actividadesIDS = nombre.Split(',').ToList();
                            foreach (string Id in actividadesIDS)
                            {
                                int ID = System.Convert.ToInt32(Id);
                                var CAE = (from CA in db.Catalogo_Actividad_Economica
                                           where CA.Catalogo_Actividad_ID == ID
                                           select CA).FirstOrDefault();

                                //Construccion del objeto
                                ActividadEconomica AE = new ActividadEconomica();
                                AE.Descripcion = CAE.Descripcion;
                                AE.Documento_ID = Documento_ID;
                                AE.Catalogo_Actividad_ID = ID;
                                AE.Estatus = "1";
                                //ID del documento insertado
                                AE.Actividad_ID = CAE.Catalogo_Actividad_ID;

                                //Guardado del objeto
                                db.ActividadEconomica.Add(AE);
                                db.SaveChanges();
                            }
                        }

                        //Acta constitutiva
                        if (idDocCat == 47) {
                            //Estructura accionaria
                            if (titulares != null && titulares != "")
                            {
                                List<string> nombretitulares = titulares.Split('¬').ToList();
                                List<string> capitalsocial = capital.Split('¬').ToList();


                                for (int i = 0; i < nombretitulares.Count; i++)
                                {
                                    EstructuraAccionaria EA = new EstructuraAccionaria();
                                    EA.Capital = capitalsocial[i];
                                    EA.Estructura = nombretitulares[i];
                                    EA.Usuario_ID = Reg;

                                    db.EstructuraAccionaria.Add(EA);
                                    db.SaveChanges();
                                }
                            }
                        }

                        //Clientes
                        if (idDocCat == 49)
                        {
                            //Clientes Proveedor
                            if (clientes != null && clientes != "")
                            {
                                List<string> nombreClientes = clientes.Split('¬').ToList();
                                List<string> montoOperacion = monto_clientes.Split('¬').ToList();


                                for (int i = 0; i < nombreClientes.Count; i++)
                                {
                                    ClientesProveedor CP = new ClientesProveedor();
                                    CP.Cliente = nombreClientes[i];
                                    CP.Monto = montoOperacion[i];
                                    CP.Usuario_ID = Reg;

                                    db.ClientesProveedor.Add(CP);
                                    db.SaveChanges();
                                }
                            }
                        }

                    }

                    //VAlidacion para el flujo

                    var proveedor = db.DatosGeneralesStarStaf.Find(Reg);

                    //Rechazado
                    if (proveedor.Estatus_ID == 16)
                    {
                        proveedor.Estatus_ID = 1;
                        db.Entry(proveedor).State = EntityState.Modified;
                        db.SaveChanges();

                    }

                    //db.Documento.Add(d);
                    //db.SaveChanges();
                    FN.Bitacora(1, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    //como es edicion se regresa a estatus 1

                    var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }
                    d9.Estatus_ID = 1;
                    d9.EnvioDatos = 1;

                    d9.FechaModi = DateTime.Now;

                    db.Entry(d9).State = EntityState.Modified;
                    db.SaveChanges();


                    var result = new { r = 1, id = d.Documento_ID };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {//Se actualiza el documento
                    var d = db.Documento.Find(idDocumento);

                    bool ActualizacionSAPRequerida = false;

                    if (idDocCat == 45) { 
                        CamposBancoActualizacionSAP CBAS = new CamposBancoActualizacionSAP() {
                            Banco = genero,
                            NombreTitular = nombre,
                            NumeroCuenta = numero
                        };

                        ActualizacionSAPRequerida = ActualizacionSAPDocumento(d.NumRegistro, CBAS);
                    }

                    if (fecha != "") { 
                        DateTime oDate = Convert.ToDateTime(fecha);
                        d.FechaDocumento = oDate;
                    }
                    if (idDocCat == 42) {
                        d.NombreDocumento = "";
                    }
                    else {
                        d.NombreDocumento = nombre;
                    }
                    d.GeneroDocumento = genero;
                    d.QuienVerifica = Banco;
                    d.Consejo = Consejo;
                    //d.Validacion = validado;
                    d.Observaciones = (Observaciones.Length == 0) ? "SIN OBSERVACIONES" : Observaciones;
                    d.NumeroDocumento = numero;
                    d.FechaNacimiento = (fechaNa!=""? Convert.ToDateTime(fechaNa) : Convert.ToDateTime("01-01-1900"));
                    try
                    {
                        DateTime FVDate = Convert.ToDateTime(FinVig);
                        DateTime localDate = Convert.ToDateTime(AnioVig);
                        d.InicioVigencia = localDate;
                        d.FinVigencia = FVDate;
                    }
                    catch (Exception)
                    {
                        d.InicioVigencia = Convert.ToDateTime("01-01-1900");
                        d.FinVigencia = Convert.ToDateTime("01-01-1900");
                    }
                    d.ifePass = inePass;
                    db.Entry(d).State = EntityState.Modified;
                    db.SaveChanges();
                    FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    //como es edicion se regresa a estatus 1

                    var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }

                    if (d9.Estatus_ID == 16 || d9.Estatus_ID == 15) { 
                        d9.Estatus_ID = 1;
                        if (d9.Estatus_ID == 16) { 
                            LimpiarValidaciones(d9.NumRegistro);
                        }
                    }

                    d9.EnvioDatos = 1;

                    d9.FechaModi = DateTime.Now;

                    db.Entry(d9).State = EntityState.Modified;
                    
                    db.SaveChanges();

                    string Error = "";

                    if (ActualizacionSAPRequerida) {
                        WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = FN.CrearProveedorSAP(d.NumRegistro, 12);

                        Error = Response.V_MENSAJE;

                    }

                    if (idDocCat == 42) 
                    {
                        var AEs = (from ae in db.ActividadEconomica
                                   where ae.Documento_ID == idDocumento
                                   select ae);

                        foreach (var obj in AEs)
                        {
                            db.ActividadEconomica.Remove(obj);
                        }

                        db.SaveChanges();

                        List<string> actividadesIDS = nombre.Split(',').ToList();

                        foreach (string Id in actividadesIDS)
                        {
                            int ID = System.Convert.ToInt32(Id);
                            var CAE = (from CA in db.Catalogo_Actividad_Economica
                                       where CA.Catalogo_Actividad_ID == ID
                                       select CA).FirstOrDefault();

                            //Construccion del objeto
                            ActividadEconomica AE = new ActividadEconomica();
                            AE.Descripcion = CAE.Descripcion;
                            AE.Documento_ID = idDocumento;
                            AE.Catalogo_Actividad_ID = ID;
                            AE.Estatus = "1";
                            //ID del documento insertado
                            AE.Actividad_ID = CAE.Catalogo_Actividad_ID;

                            //Guardado del objeto
                            db.ActividadEconomica.Add(AE);
                            db.SaveChanges();
                        }
                    
                    }
                    //Acta constitutiva
                    if (idDocCat == 47)
                    {
                        var EAs = (from ea in db.EstructuraAccionaria
                                   where ea.Usuario_ID == Reg
                                   select ea).ToList<EstructuraAccionaria>();

                        foreach (var obj in EAs)
                        {
                            db.EstructuraAccionaria.Remove(obj);
                        }
                        db.SaveChanges();

                        //Estructura accionaria
                        if (titulares != null && titulares != "")
                        {
                            List<string> nombretitulares = titulares.Split('¬').ToList();
                            List<string> capitalsocial = capital.Split('¬').ToList();


                            for (int i = 0; i < nombretitulares.Count; i++)
                            {
                                EstructuraAccionaria EA = new EstructuraAccionaria();
                                EA.Capital = capitalsocial[i];
                                EA.Estructura = nombretitulares[i];
                                EA.Usuario_ID = Reg;

                                db.EstructuraAccionaria.Add(EA);
                                db.SaveChanges();
                            }
                        }
                    }

                    //Clientes
                    if (idDocCat == 49)
                    {

                        //Clientes Proveedor
                        var CPs = (from cp in db.ClientesProveedor
                                   where cp.Usuario_ID == Reg
                                   select cp).ToList<ClientesProveedor>();

                        foreach (var obj in CPs)
                        {
                            db.ClientesProveedor.Remove(obj);
                        }
                        db.SaveChanges();

                        if (clientes != null && clientes != "")
                        {
                            List<string> nombreClientes = clientes.Split('¬').ToList();
                            List<string> montoOperacion = monto_clientes.Split('¬').ToList();


                            for (int i = 0; i < nombreClientes.Count; i++)
                            {
                                ClientesProveedor CP = new ClientesProveedor();
                                CP.Cliente = nombreClientes[i];
                                CP.Monto = montoOperacion[i];
                                CP.Usuario_ID = Reg;

                                db.ClientesProveedor.Add(CP);
                                db.SaveChanges();
                            }
                        }
                    }

                    var result = new { r = 1, id = d.Documento_ID, ActualizacionSAP = ActualizacionSAPRequerida, Error = Error};
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public bool LimpiarValidaciones(int NumReg) {
            try
            {
                List<Documento> documentos = (from d in db.Documento where d.NumRegistro == NumReg select d).ToList();

                foreach (var documento in documentos) {
                    documento.Validacion = false;
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception e) {
                return false;
            }
        }

        public ActionResult getActividades(int idDocumento) {
            try
            {
                List<ActividadEconomica> AE = new List<ActividadEconomica>();
                if (idDocumento > 0)
                {
                    AE = (from ae in db.ActividadEconomica
                          where ae.Documento_ID == idDocumento 
                          select ae).ToList<ActividadEconomica>();
                }


                var result = new { r = 1, Acti = AE };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaEstructura(int User_ID)
        {
            try
            {
                List<EstructuraAccionaria> EA = new List<EstructuraAccionaria>();
                if (User_ID > 0)
                {
                    EA = (from ea in db.EstructuraAccionaria 
                          where ea.Usuario_ID == User_ID 
                          select ea).ToList<EstructuraAccionaria>();
                }


                var result = new { r = 1, Estr = EA };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaContratosProveedor(int User_ID)
        {
            try
            {
                List<ContratosXProveedor> CP = new List<ContratosXProveedor>();

                if (User_ID > 0)
                {
                    CP = (from cp in db.ContratosXProveedor
                          where cp.NumRegistro == User_ID
                          select cp).ToList();
                }


                var result = new { r = 1, Contratos = CP };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaAnexosProveedor(int User_ID)
        {
            try
            {
                List<AnexosXProveedor> AP = new List<AnexosXProveedor>();

                if (User_ID > 0)
                {
                    AP = (from ap in db.AnexosXProveedor
                          where ap.NumRegistro == User_ID
                          select ap).ToList();
                }

                var result = new { r = 1, Anexos = AP };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaCartasProveedor(int User_ID)
        {
            try
            {
                List<CartasXProveedor> CP = new List<CartasXProveedor>();

                if (User_ID > 0)
                {
                    CP = (from ap in db.CartasXProveedor
                          where ap.NumRegistro == User_ID
                          select ap).ToList();
                }

                var result = new { r = 1, Cartas = CP };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaClienteProveedor(int User_ID)
        {
            try
            {
                List<ClientesProveedor> CP = new List<ClientesProveedor>();
                if (User_ID > 0)
                {
                    CP = (from cp in db.ClientesProveedor
                          where cp.Usuario_ID == User_ID
                          select cp).ToList<ClientesProveedor>();
                }


                var result = new { r = 1, Clie = CP};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult gDocAdi(int idDocumento,int Reg,int idDocCat,string fecha, string nombre, string genero) {
            /*"idDocumento": $("#idDoc").val(),
            "Reg": 23,
            "idDocCat": 20,
            "fecha": $("#fdocadi").val(),
            "nombre": $("#ndocuadi").val(),
            "genero":$("#generaadi").val(),*/
            try
            {
                if (idDocumento == 0)//nuevo registro
                {
                    Documento d = new Documento();
                    d.NumRegistro = Reg;
                    d.Catalogo_Documento_ID = idDocCat;
                    DateTime oDate = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900"));
                    d.FechaDocumento = oDate;
                    d.NombreDocumento = nombre;
                    d.GeneroDocumento = genero;
                    DateTime localDate = Convert.ToDateTime("01-01-1900");
                    d.InicioVigencia = localDate;
                    DateTime oDate2 = Convert.ToDateTime("12-12-2099");
                    d.FinVigencia = oDate2;
                    d.rechazado = 0;
                    d.revisadoDGO = 0;
                    d.revisadoJur = 0;
                    d.FechaNacimiento = Convert.ToDateTime("12-12-2099");
                    db.Documento.Add(d);
                    db.SaveChanges();
                    FN.Bitacora(1, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    //como es edicion se regresa a estatus 1

                    var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }
                    d9.Estatus_ID = 1;
                    d9.EnvioDatos = 1;

                    d9.FechaModi = DateTime.Now;

                    db.Entry(d9).State = EntityState.Modified;
                    db.SaveChanges();


                    var result = new { r = 1, id=d.Documento_ID };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else {//Se actualiza
                    var d = db.Documento.Find(idDocumento);
                    DateTime oDate = Convert.ToDateTime(fecha);
                    d.FechaDocumento = oDate;
                    d.NombreDocumento = nombre;
                    d.GeneroDocumento = genero;
                    db.Entry(d).State = EntityState.Modified;
                    db.SaveChanges();
                    FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    //como es edicion se regresa a estatus 1

                    var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }
                    d9.Estatus_ID = 1;
                    d9.EnvioDatos = 1;

                    d9.FechaModi = DateTime.Now;

                    db.Entry(d9).State = EntityState.Modified;
                    db.SaveChanges();

                    var result = new { r = 1, id = d.Documento_ID };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> GDocAdi2(string id)
        {
            try
            {
                if (id.Contains("Contrato")) //Contratos X proveedor
                {

                    id = id.Replace("Contrato", "");

                    var doc2c = db.ContratosXProveedor.Find(Convert.ToInt32(id));

                    foreach (string file in Request.Files)
                    {
                        var fileContent = Request.Files[file];
                        if (fileContent != null && fileContent.ContentLength > 0)
                        {
                            // get a stream
                            var stream = fileContent.InputStream;
                            byte[] fileData = null;
                            using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                            {
                                fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                                var tipo = Path.GetExtension(fileContent.FileName);
                                string filePath = string.Empty;
                                string path = Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/");
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                else
                                {
                                    System.IO.DirectoryInfo di = new DirectoryInfo(path);
                                    System.IO.File.Delete(path + Path.GetFileName("Contrato" + id + tipo));
                                }

                                filePath = path + Path.GetFileName("Contrato" + id + tipo);
                                fileContent.SaveAs(filePath);

                                //var d = db.Documento.Find(id);
                                doc2c.NombreOriginal = fileContent.FileName;
                                doc2c.completo = 1;
                                db.Entry(doc2c).State = EntityState.Modified;
                                db.SaveChanges();

                                //como es edicion se regresa a estatus 1

                                var d9 = db.DatosGeneralesStarStaf.Find(doc2c.NumRegistro);
                                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf")))
                                {
                                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf"));
                                }
                                d9.Estatus_ID = 1;
                                d9.EnvioDatos = 1;

                                d9.FechaModi = DateTime.Now;

                                db.Entry(d9).State = EntityState.Modified;
                                db.SaveChanges();


                                var result2 = new { R = "1", };
                                return Json(result2, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }

                else if (id.Contains("Anexo")) {  // Anexos X proveedor
                    id = id.Replace("Anexo", "");

                    var doc2c = db.AnexosXProveedor.Find(Convert.ToInt32(id));

                    foreach (string file in Request.Files)
                    {
                        var fileContent = Request.Files[file];
                        if (fileContent != null && fileContent.ContentLength > 0)
                        {
                            // get a stream
                            var stream = fileContent.InputStream;
                            byte[] fileData = null;
                            using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                            {
                                fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                                var tipo = Path.GetExtension(fileContent.FileName);
                                string filePath = string.Empty;
                                string path = Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/");
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                else
                                {
                                    System.IO.DirectoryInfo di = new DirectoryInfo(path);
                                    System.IO.File.Delete(path + Path.GetFileName("Anexo" + id + tipo));
                                }

                                filePath = path + Path.GetFileName("Anexo" + id + tipo);
                                fileContent.SaveAs(filePath);

                                //var d = db.Documento.Find(id);
                                doc2c.NombreOriginal = fileContent.FileName;
                                doc2c.completo = 1;
                                db.Entry(doc2c).State = EntityState.Modified;
                                db.SaveChanges();

                                //como es edicion se regresa a estatus 1

                                var d9 = db.DatosGeneralesStarStaf.Find(doc2c.NumRegistro);
                                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf")))
                                {
                                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf"));
                                }
                                d9.Estatus_ID = 1;
                                d9.EnvioDatos = 1;

                                d9.FechaModi = DateTime.Now;

                                db.Entry(d9).State = EntityState.Modified;
                                db.SaveChanges();


                                var result2 = new { R = "1", };
                                return Json(result2, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }

                else if (id.Contains("Carta"))
                {  // Anexos X proveedor
                    id = id.Replace("Carta", "");

                    var doc2c = db.CartasXProveedor.Find(Convert.ToInt32(id));

                    foreach (string file in Request.Files)
                    {
                        var fileContent = Request.Files[file];
                        if (fileContent != null && fileContent.ContentLength > 0)
                        {
                            // get a stream
                            var stream = fileContent.InputStream;
                            byte[] fileData = null;
                            using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                            {
                                fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                                var tipo = Path.GetExtension(fileContent.FileName);
                                string filePath = string.Empty;
                                string path = Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/");
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                else
                                {
                                    System.IO.DirectoryInfo di = new DirectoryInfo(path);
                                    System.IO.File.Delete(path + Path.GetFileName("Carta" + id + tipo));
                                }

                                filePath = path + Path.GetFileName("Carta" + id + tipo);
                                fileContent.SaveAs(filePath);

                                //var d = db.Documento.Find(id);
                                doc2c.NombreOriginal = fileContent.FileName;
                                doc2c.completo = 1;
                                db.Entry(doc2c).State = EntityState.Modified;
                                db.SaveChanges();

                                //como es edicion se regresa a estatus 1

                                var d9 = db.DatosGeneralesStarStaf.Find(doc2c.NumRegistro);
                                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf")))
                                {
                                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + doc2c.NumRegistro + "/Solicitud" + doc2c.NumRegistro + ".pdf"));
                                }
                                d9.Estatus_ID = 1;
                                d9.EnvioDatos = 1;

                                d9.FechaModi = DateTime.Now;

                                db.Entry(d9).State = EntityState.Modified;
                                db.SaveChanges();


                                var result2 = new { R = "1", };
                                return Json(result2, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }


                else
                {
                    var doc2 = (from dg in db.Documento where dg.Documento_ID.ToString() == id select dg).FirstOrDefault();

                    //Lista de documentos que pueden o no subir archivos
                    //REPSE
                    //Carta Distribuidor
                    //Responsable sanitario
                    //Licencia sanitaria
                    List<int> ExcepcionesDocumentos = new List<int>()
                    {
                        52,59,60,61,62
                    };

                    if (ExcepcionesDocumentos.Any((x => doc2.Catalogo_Documento_ID.Equals(x)))
                        && doc2.NombreDocumento.Equals("NO"))
                    {

                        int DummysIndex = 0;
                        var Dummys = Directory.GetFiles(Server.MapPath("~/Documento")).ToList();
                        var FilePath = Server.MapPath("~/Documentos/" + doc2.NumRegistro + "/");

                        //Extencion solo del dummy
                        var Tipo = Path.GetExtension(Dummys[DummysIndex]);

                        var PathCombine = Path.Combine(FilePath, string.Concat(id.ToString(), Tipo));

                        if (!Directory.Exists(FilePath))
                        {
                            Directory.CreateDirectory(FilePath);
                        }

                        if (System.IO.File.Exists(PathCombine))
                        {
                            System.IO.File.Delete(PathCombine);
                        }

                        //Dummy de tipo PDF para cuando no aplique el registro
                        System.IO.File.Copy(Dummys[DummysIndex], PathCombine, true);

                        var d = db.Documento.Find(Convert.ToInt32(id));
                        d.NombreOriginal = Path.GetFileName(Dummys[DummysIndex]);
                        d.completo = 1;
                        db.Entry(d).State = EntityState.Modified;
                        db.SaveChanges();

                        //como es edicion se regresa a estatus 1

                        var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                        if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                        {
                            System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                        }
                        d9.Estatus_ID = 1;
                        d9.EnvioDatos = 1;

                        d9.FechaModi = DateTime.Now;

                        db.Entry(d9).State = EntityState.Modified;
                        db.SaveChanges();

                        var result2 = new { R = "1", };
                        return Json(result2, JsonRequestBehavior.AllowGet);
                    }

                    else
                    {
                        foreach (string file in Request.Files)
                        {
                            var fileContent = Request.Files[file];
                            if (fileContent != null && fileContent.ContentLength > 0)
                            {
                                // get a stream
                                var stream = fileContent.InputStream;
                                byte[] fileData = null;
                                using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                                {
                                    fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                                    var tipo = Path.GetExtension(fileContent.FileName);
                                    string filePath = string.Empty;
                                    string path = Server.MapPath("~/Documentos/" + doc2.NumRegistro + "/");
                                    if (!Directory.Exists(path))
                                    {
                                        Directory.CreateDirectory(path);
                                    }
                                    else
                                    {
                                        System.IO.DirectoryInfo di = new DirectoryInfo(path);
                                        System.IO.File.Delete(path + Path.GetFileName(id + tipo));
                                    }

                                    filePath = path + Path.GetFileName(id + tipo);
                                    fileContent.SaveAs(filePath);

                                    var d = db.Documento.Find(Convert.ToInt32(id));
                                    d.NombreOriginal = fileContent.FileName;
                                    d.completo = 1;
                                    db.Entry(d).State = EntityState.Modified;
                                    db.SaveChanges();



                                    //como es edicion se regresa a estatus 1

                                    var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                                    {
                                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                                    }
                                    d9.Estatus_ID = 1;
                                    d9.EnvioDatos = 1;

                                    d9.FechaModi = DateTime.Now;

                                    db.Entry(d9).State = EntityState.Modified;
                                    db.SaveChanges();


                                    var result2 = new { R = "1", };
                                    return Json(result2, JsonRequestBehavior.AllowGet);
                                }

                            }

                        }
                    }
                }
            }
            catch (Exception e)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Upload failed");
            }
            return Json("File uploaded successfully");
        }

        public ActionResult consultaDoc(int idDocUser, int tipo, int idDoc) {
            try
            {
                var d = new Documento();
                if (idDocUser > 0) { 
                 d = (from d1 in db.Documento where d1.Documento_ID == idDocUser select d1).FirstOrDefault();
                }

                var confDoc = db.Catalogo_Documento.Find(idDoc);


                var result = new { r = 1, doc=d, tipo= tipo,confDoc=confDoc };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult SetVerificado(int idDoc, bool verificado)
        {
            try
            {
                var d = new Documento();
                if (idDoc > 0)
                {
                    d = (from d1 in db.Documento where d1.Documento_ID == idDoc select d1).FirstOrDefault();
                }

                d.Validacion = verificado;
                db.SaveChanges();

                FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult SetVerificadoCartas(int idDoc, bool verificado)
        {
            try
            {
                var d = new CartasXProveedor();
                if (idDoc > 0)
                {
                    d = (from d1 in db.CartasXProveedor where d1.CartaXProveedor_ID == idDoc select d1).FirstOrDefault();
                }

                d.Validacion = verificado;
                db.SaveChanges();

                FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult SetVerificadoContratos(int idDoc, bool verificado)
        {
            try
            {
                var d = new ContratosXProveedor();
                if (idDoc > 0)
                {
                    d = (from d1 in db.ContratosXProveedor where d1.ContratosXProveedor_ID == idDoc select d1).FirstOrDefault();
                }

                d.Validacion = verificado;
                db.SaveChanges();

                FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                var result = new { r = 1 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult agregarEspecialidad(int reg, int idEsp) {
            try {

                //revisamos cuantas especialidades tiene ya asignadas este registro
                var d = (from d1 in db.EspecialidadesXSolicitud where d1.NumRegistro == reg select d1).ToList();
                var total = d.Count();

                var d2 = (from dg in db.DatosGeneralesStarStaf where dg.NumRegistro == reg select dg).FirstOrDefault();

                var montoEspecialidad = (from e in db.Especialidad
                                         where e.Especialidad_ID == idEsp
                                         select e.MontoEsperado).FirstOrDefault();

                if (total < d2.Perfil.NumEpecialidades) {
                    EspecialidadesXSolicitud e = new EspecialidadesXSolicitud();
                    e.NumRegistro = reg;
                    e.Especialidad_ID = idEsp;
                    e.MontoEsperado = montoEspecialidad.ToString();
                    e.MontoAnual = "";
                    db.EspecialidadesXSolicitud.Add(e);
                    db.SaveChanges();

                    //como es edicion se regresa a estatus 1
                    var d1 = db.DatosGeneralesStarStaf.Find(d2.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d2.NumRegistro + "/Solicitud" + d2.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d2.NumRegistro + "/Solicitud" + d2.NumRegistro + ".pdf"));
                    }
                    
                    d1.EnvioDatos = 1;
                    d1.FechaModi = DateTime.Now;

                    if (d1.Estatus_ID == 16 || d1.Estatus_ID == 15)
                    {
                        d1.Estatus_ID = 1;
                        if (d1.Estatus_ID == 16) { 
                            LimpiarValidaciones(d1.NumRegistro);
                        }
                    }

                    db.Entry(d1).State = EntityState.Modified;
                    db.SaveChanges();

                    var result = new { r = 1 };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else{
                    var result = new { r = 2 };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                
            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult llenaDocLegales(int id)
        {
            FuncionesGenericas fn = new FuncionesGenericas();
            try
            {
                var sol = db.DatosGeneralesStarStaf.Find(id);
                var perfil = sol.Perfil;
                //var Query = "select df.Catalogo_Documento_ID as iddoc,Documento,d.Documento_ID,d.NumRegistro, d.completo  from DocumentosXPerfil as df " +
                //    "inner join Catalogo_Documento as cd on df.Catalogo_Documento_ID = cd.Catalogo_Documento_ID " +
                //    "left join Documento as d on d.Catalogo_Documento_ID=cd.Catalogo_Documento_ID and d.NumRegistro=" + id + " " +
                //    " where Perfil_ID =" + sol.Perfil_ID + " and df.Catalogo_Documento_ID not in (2,5,8)";
                //var Query = "select cd.Catalogo_Documento_ID as iddoc,cd.Documento ,d.Documento_ID,d.NumRegistro, d.completo, esp.Descripcion, d.NombreDocumento  " +
                //            "from  Documento as d " +
                //            "inner join Catalogo_Documento as cd on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID and d.NumRegistro = " + id + " " +
                //            " left join Especialidad esp on d.idEspecialidad=esp.Especialidad_ID " +
                //            "where TipoDocumento_ID = 1 and cd.Catalogo_Documento_ID not in (2)";



                //var doctos = fn.EjectQJson(Query);
                /*var doctos = (from d in db.Documento
                              join c in db.Catalogo_Documento on d.Catalogo_Documento_ID equals c.Catalogo_Documento_ID
                              where d.NumRegistro == id && c.TipoDocumento_ID == 1 && c.Catalogo_Documento_ID != 2
                              select new  { 
                                  iddoc=d.Catalogo_Documento_ID,
                                  Documento=c.Documento,
                                  Documento_ID=d.Documento_ID,
                                  NumRegistro=d.NumRegistro,
                                  completo=d.completo,
                                  Descripcion=((from e in db.Especialidad where e.Especialidad_ID== d.idEspecialidad select e.Descripcion).FirstOrDefault()),
                                  NombreDocumento=d.NombreDocumento
                              }).ToList();*/

                var sql = " select  " +
                        " d.catalogo_documento_id as iddoc,cd.Documento as Documento,d.Documento_id as Documento_ID ,d.NumRegistro,d.completo,d.idEspecialidad,d.NombreDocumento,es.Descripcion " +
                        "    from  Documento d " +
                        "inner join catalogo_Documento cd " +
                        "on d.catalogo_documento_id = cd.Catalogo_Documento_ID " +
                        "left join especialidad es " +
                        "on es.Especialidad_ID = d.idEspecialidad " +
                        "where d.numregistro = " + id+
                        "and cd.TipoDocumento_ID = 1 " +
                        "and cd.Catalogo_Documento_ID != 2";
                var r = fn.EjectQJson(sql);
                


                var result = new { r = 1, doctos = r, id, nPerfil = perfil.Descripcion_Perfil, gen = sol };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new
                {
                    r = 0,
                    Error = e.Message
                });
            }

        }

        public ActionResult consultaDocLega(int idDocUser, int tipo, int idDoc)
        {
            try
            {
                var d = new Documento();
                if (idDocUser > 0)
                {
                    d = (from d1 in db.Documento where d1.Documento_ID == idDocUser select d1).FirstOrDefault();
                }
                var dCedula = new Documento();
                var Esp =new Especialidad();
                if (idDoc == 1) {
                    dCedula = (from d2 in db.Documento where d2.Catalogo_Documento_ID == 2 && d2.idEspecialidad==d.idEspecialidad && d2.NumRegistro==d.NumRegistro select d2).FirstOrDefault();
                    Esp = db.Especialidad.Find(dCedula.idEspecialidad);
                }
                var confDoc = db.Catalogo_Documento.Find(idDoc);
                var confDoc2 = db.Catalogo_Documento.Find(2);
                var result = new { r = 1, doc = d, tipo = tipo, confDoc = confDoc,CE = dCedula, C2=confDoc2, ES = Esp};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public static void CallWebService()
        {
            var _url = "http://xxxxxxxxx/Service1.asmx";
            var _action = "http://xxxxxxxx/Service1.asmx?op=HelloWorld";

            XmlDocument soapEnvelopeXml = CreateSoapEnvelope();
            HttpWebRequest webRequest = CreateWebRequest(_url, _action);
            InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

            // begin async call to web request.
            IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);

            // suspend this thread until call is complete. You might want to
            // do something usefull here like update your UI.
            asyncResult.AsyncWaitHandle.WaitOne();

            // get the response from the completed web request.
            string soapResult;
            using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
            {
                using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
                {
                    soapResult = rd.ReadToEnd();
                }
                Console.Write(soapResult);
            }
        }

        private static HttpWebRequest CreateWebRequest(string url, string action)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Headers.Add("SOAPAction", action);
            webRequest.ContentType = "text/xml;charset=\"utf-8\"";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";
            return webRequest;
        }

        private static XmlDocument CreateSoapEnvelope()
        {
            XmlDocument soapEnvelopeDocument = new XmlDocument();
            soapEnvelopeDocument.LoadXml(
            @"<SOAP-ENV:Envelope xmlns:SOAP-ENV=""http://schemas.xmlsoap.org/soap/envelope/"" 
               xmlns:xsi=""http://www.w3.org/1999/XMLSchema-instance"" 
               xmlns:xsd=""http://www.w3.org/1999/XMLSchema"">
        <SOAP-ENV:Body>
            <HelloWorld xmlns=""http://tempuri.org/"" 
                SOAP-ENV:encodingStyle=""http://schemas.xmlsoap.org/soap/encoding/"">
                <int1 xsi:type=""xsd:integer"">12</int1>
                <int2 xsi:type=""xsd:integer"">32</int2>
            </HelloWorld>
        </SOAP-ENV:Body>
    </SOAP-ENV:Envelope>");

            XmlDocument LineaNegraSAP = new XmlDocument();
            LineaNegraSAP.LoadXml("");

            return soapEnvelopeDocument;
        }

        private static void InsertSoapEnvelopeIntoWebRequest(XmlDocument soapEnvelopeXml, HttpWebRequest webRequest)
        {
            using (Stream stream = webRequest.GetRequestStream())
            {
                soapEnvelopeXml.Save(stream);
            }

        }



        public ActionResult GdocLegalInfo(int tipo, string Num, string Fecha, String Nom, String Ins, int id, int reg, string fi, string ff,
            string QuienV,string FechaV,string LugarV,string TipoV ) {
            /*
             "tipo": 1,
                "Num": $("#leNum").val(),
                "Fecha": $("#leFecha").val(),
                "Nom": $("#leNom").val(),
                "Ins":$("#leIns").val()*/
            try {
                if (id == 0){
                    
                    Documento d = new Documento();
                    d.NumRegistro = reg;


                    if (tipo > 4)
                    {
                        switch (tipo){ 
                            case 5:
                                d.Catalogo_Documento_ID = 2;
                                break;
                            case 6:
                                d.Catalogo_Documento_ID = (from a in db.Catalogo_Documento where a.Catalogo_Documento_ID==3 select a.Catalogo_Documento_ID).FirstOrDefault();
                                break;
                            case 7:
                                d.Catalogo_Documento_ID = (from a in db.Catalogo_Documento where a.Catalogo_Documento_ID == 4 select a.Catalogo_Documento_ID).FirstOrDefault();
                                break;
                        }

                    }
                    else
                    {
                        d.Catalogo_Documento_ID = tipo;
                    }
                    if (tipo < 5) { 
                      d.NumeroDocumento = Num;
                        d.NombreDocumento = Nom;
                        DateTime oDate2 = Convert.ToDateTime(Fecha);
                        d.FechaDocumento = oDate2;
                        if (tipo > 2)
                        {
                            if (tipo == 3)
                            {
                                d.GeneroDocumento = Ins;
                            }
                            else
                            {
                                d.Consejo = Ins;
                            }
                        }
                        else {
                            d.GeneroDocumento = Ins;
                        }
                        if (fi != "") {
                         d.InicioVigencia = Convert.ToDateTime(fi);
                        }
                         if (ff != "") {
                            d.FinVigencia = Convert.ToDateTime(ff);
                         }
                    }
                    else
                    {
                        d.NumeroDocumento = "";
                        d.NombreDocumento = "";

                        d.QuienVerifica = QuienV;
                        d.FechaVerifica = Convert.ToDateTime(FechaV);
                        d.LugarVerifica = LugarV;
                        d.TipoVerifica = TipoV;
                    }
                    db.Documento.Add(d);
                    db.SaveChanges();

                    //como es edicion se regresa a estatus 1

                    var d1 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }
                    d1.Estatus_ID = 1;
                    d1.EnvioDatos = 1;

                    d1.FechaModi = DateTime.Now;

                    db.Entry(d1).State = EntityState.Modified;
                    db.SaveChanges();


                    FN.Bitacora(1, d.NumRegistro, Session["UserID"].ToString(), d, db);

                    var result = new { r = 1, t = tipo, id = d.Documento_ID };
                    return Json(result, JsonRequestBehavior.AllowGet);
                    
                }else {
                        var d = db.Documento.Find(id);

                    if (tipo < 5)
                    {
                        DateTime oDate2 = Convert.ToDateTime(Fecha);
                        d.FechaDocumento = oDate2;
                        d.NombreDocumento = Nom;
                        d.NumeroDocumento = Num;

                    if (tipo > 2)
                    {
                        //d.Consejo = Ins;
                        if (tipo == 3)
                        {
                            d.GeneroDocumento = Ins;
                        }
                        else
                        {
                            d.Consejo = Ins;
                        }
                    }
                    else
                    {
                        d.GeneroDocumento = Ins;
                    }
                    if (fi != "")

                        {
                            d.InicioVigencia = Convert.ToDateTime(fi);
                        }
                        if (ff != "")
                        {
                            d.FinVigencia = Convert.ToDateTime(ff);
                        }
                    }
                    else {
                        d.QuienVerifica = QuienV;
                        d.FechaVerifica = Convert.ToDateTime(FechaV);
                        d.LugarVerifica = LugarV;
                        d.TipoVerifica = TipoV;
                    }

                        db.Entry(d).State = EntityState.Modified;
                        db.SaveChanges();

                    //como es edicion se regresa a estatus 1
                

                    var d1 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                     if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                    }
                    d1.Estatus_ID = 1;
                    d1.EnvioDatos = 1;

                    d1.FechaModi = DateTime.Now;

                    db.Entry(d1).State = EntityState.Modified;
                    db.SaveChanges();


                    FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);
                        var result = new { r = 1, t = tipo, id=d.Documento_ID };
                        return Json(result, JsonRequestBehavior.AllowGet);
                    
                }

            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> gdocLegal2(int id,int tp)
        {
            try
            {
                var doc2 = (from dg in db.Documento where dg.Documento_ID == id select dg).FirstOrDefault();

                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        // get a stream
                        var stream = fileContent.InputStream;
                        byte[] fileData = null;
                        using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                        {
                            fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                            var tipo = Path.GetExtension(fileContent.FileName);
                            string filePath = string.Empty;
                            string path = Server.MapPath("~/Documentos/" + doc2.NumRegistro + "/");
                            if (tp > 4)
                            {
                                filePath = path + Path.GetFileName(id.ToString() + 'v' + tipo);
                            }
                            else
                            {
                                filePath = path + Path.GetFileName(id + tipo);
                            }
                            if (!Directory.Exists(path))
                            { Directory.CreateDirectory(path); }
                            else {
                                System.IO.DirectoryInfo di = new DirectoryInfo(path);
                                System.IO.File.Delete(path + Path.GetFileName(filePath));
                            }
                           
                            fileContent.SaveAs(filePath);
                            var d = db.Documento.Find(id);
                            if (tp > 4) {
                                d.NombreOriginalVerifica = fileContent.FileName;
                                
                            }
                            else { 
                               d.NombreOriginal = fileContent.FileName;
                               d.completo = 1;
                            }
                            //d.completo = 1;

                            if (d.CatDocumento.QuienVerifica) {
                                if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d.NumRegistro.ToString() + "/Union" + d.Documento_ID.ToString() + ".pdf")))
                                {
                                    System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro.ToString() + "/Union" + d.Documento_ID.ToString() + ".pdf"));
                                }
                            }

                             if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                            {
                                System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro.ToString() + "/Solicitud" + d.Documento_ID.ToString() + ".pdf"));
                            }

                            db.Entry(d).State = EntityState.Modified;
                            db.SaveChanges();

                            //como es edicion se regresa a estatus 1

                            var d9 = db.DatosGeneralesStarStaf.Find(d.NumRegistro);
                              if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                            {
                                System.IO.File.Delete(Server.MapPath("~/Documentos/" + d.NumRegistro + "/Solicitud" + d.NumRegistro + ".pdf"));
                            }
                            d9.Estatus_ID = 1;
                            d9.EnvioDatos = 1;

                            d9.FechaModi = DateTime.Now;

                            db.Entry(d9).State = EntityState.Modified;
                            db.SaveChanges();



                            var cuantos = (db.Documento.Where(x => x.idEspecialidad == d.idEspecialidad && x.NumRegistro == d.NumRegistro && (x.Catalogo_Documento_ID == 1 || x.Catalogo_Documento_ID == 2)).Count(x => x.NombreOriginal != null));

                            if (d.completo == 1) {
                                var docs = db.Documento.Where(x => x.idEspecialidad == d.idEspecialidad && x.NumRegistro == d.NumRegistro && (x.Catalogo_Documento_ID == 1 || x.Catalogo_Documento_ID == 2)).ToList();
                                var c1 = true;
                                foreach (var doc in docs) {
                                    if (doc.NombreOriginal == null || doc.NombreOriginal == "") {
                                        c1 = false;
                                    }
                                }
                                foreach (var doc in docs) {
                                    //if (cuantos < 2)
                                    //{
                                    //    //doc.completo = 0;
                                    //}
                                    //else {
                                    if (c1)
                                        doc.completo = 1;
                                    else
                                        doc.completo = 0;
                                    //}
                                    db.Entry(doc).State = EntityState.Modified;
                                    db.SaveChanges();
                                }
                            }

                            var result2 = new { R = "1", };
                            return Json(result2, JsonRequestBehavior.AllowGet);
                        }

                    }

                }
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Upload failed");
            }
            return Json("File uploaded successfully");
        }

        public ActionResult cambiaPerfil(int id, int num, int perfil) {
            try {
                var d = (from d1 in db.EspecialidadesXSolicitud where d1.NumRegistro == id select d1).ToList();
                var dg = (from da in db.DatosGeneralesStarStaf where da.NumRegistro == id select da).FirstOrDefault();
                if (num >= d.Count())
                {
                    var d1 = db.DatosGeneralesStarStaf.Find(id);
                    d1.Perfil_ID = perfil;
                    db.Entry(d1).State = EntityState.Modified;
                    db.SaveChanges();

                    //como es edicion se regresa a estatus 1

                    var d9 = db.DatosGeneralesStarStaf.Find(id);
                     if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"));
                    }
                    d9.Estatus_ID = 1;
                    d9.EnvioDatos = 1;

                    d9.FechaModi = DateTime.Now;

                    db.Entry(d9).State = EntityState.Modified;
                    db.SaveChanges();

                    //FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);
                    var result = new { r = 1, p=dg.Perfil_ID };//si se puede cambiar
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else {
                    var result = new { r = 2, p = dg.Perfil_ID };//no se puede cambiar hasta eliminar las especialidades
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Tabla(int id)
        {
            try
            {
                var e = (from exs in db.Bitcomentarios
                         where exs.NumRegsitro == id
                         select new
                         {
                             status = exs.status,
                             Fecha = exs.Fecha,
                             // Hora = exs.Fecha.ToString("HH : mm"),
                             Jerarquia = (from i in db.Jerarquia where i.Jerarquia_ID == exs.JerarquiaID select i.Descripcion_Jerarquia).FirstOrDefault(),
                             Usuario = (from u in db.Users where u.Id == exs.UserID select u.UserName).FirstOrDefault(),
                             Comentario = exs.Comentario,


                         }).ToList();

                var result = new { r = 1, doc = e};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ConsultaBit(int id)
        {
            FuncionesGenericas fn = new FuncionesGenericas();
            try
            {

                var Query = "select bf.Bitacora_ID,bf.Descripcion,format( bf.FechaAlta,'dd/MM/yyyy HH:mm') as FechaAlta,usr.NombreCompleto,bf.Registro " +
                        "from Bitacora bf inner join AspNetUsers usr on bf.UserID = usr.Id where bf.Registro =" + id + " order by bf.FechaAlta desc";

                var doctos = fn.EjectQJson(Query);

                var result = new { r = 1, res = doctos, id };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new
                {
                    Error = e.Message
                });
            }
        }
    }
}
