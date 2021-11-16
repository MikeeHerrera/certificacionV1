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

            var CIU = (from c in db.Estado select c).ToList();
            ViewBag.Estados = CIU;

            var TP = (from t in db.TipoPersonas select t).ToList();
            ViewBag.TP = TP;

            var PR = (from p in db.Perfiles select p).ToList();
            ViewBag.PR = PR;

            var JQ = (from j in db.Jerarquia where j.Activo==1 select j).ToList();
            ViewBag.JQ = JQ;

            var ES = (from e in db.Especialidad where e.Activo==1 select e).ToList();
            ViewBag.ES = ES;

            return View();
        }

        public ActionResult IndexP()
        {
            var Usuario = Session["UserID"].ToString();
            var UMPU = (from PUUM in db.UsuarioxUmedica where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true select PUUM).ToList();
            ViewBag.Hospitales = UMPU;

            var InsCer = (from c in db.ConsejoEspecialidad select c).ToList();
            ViewBag.InsCer = InsCer;

            var CIU = (from c in db.Estado select c).ToList();
            ViewBag.Estados = CIU;

            var TP = (from t in db.TipoPersonas select t).ToList();
            ViewBag.TP = TP;

            var PR = (from p in db.Perfiles select p).ToList();
            ViewBag.PR = PR;

            var JQ = (from j in db.Jerarquia where j.Activo == 1  select j).ToList();
            ViewBag.JQ = JQ;

            var ES = (from e in db.Especialidad where e.Activo == 1 select e).ToList();
            ViewBag.ES = ES;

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

                var result = new { r = 1, DatosG=d ,PermisosH="", MC = sql};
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

        public ActionResult GData(int id, string fecha, string nombre, string apa, string ama, string fNac, string Nac, string calle, string col,
                                    string ciudad, int est, int mun, string cp, string celu, string casa, string con1, string con2, 
                                    string email, string sexo, string rfc, int tp, int ph, string comen, int unimed, int jerar,
                                    int perfil, string reg, string curp, string inte, string exte,int unimedt) {
            try
            {
                if (id == 0) {//nuevo registro
                    DateTime oDateFn = Convert.ToDateTime(fNac);
                    var tempf = Convert.ToDateTime(fNac);
                    var repetido = (from u in db.DatosGeneralesStarStaf
                                    where u.Nombre == nombre && u.ApellidoPaterno == apa && u.ApellidoMaterno == ama  && u.FechaNacimiento== tempf
                                    select u).FirstOrDefault();
                    if (repetido!=null) {
                        
                        return Json(new { r = 3, id = 0, repetido }, JsonRequestBehavior.AllowGet);
                    }
                    DatosGeneralesStarStaf d = new DatosGeneralesStarStaf();

                    DateTime oDate = Convert.ToDateTime(fecha);
                    d.FechaRegistro = oDate;
                    d.Nombre = nombre.ToUpper();
                    d.ApellidoPaterno = apa.ToUpper();
                    d.ApellidoMaterno = ama.ToUpper();

                   
                    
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
                    d.TipoPersona_ID = tp;
                    d.Comentarios = comen;
                    d.Id_UnidadMed = unimed;

                    d.UnidadTerminoRegistro = (unimedt == 0 ? unimed:unimedt);
                    d.Jerarquia_ID = 1;//por default al inicio del registro
                    d.Perfil_ID = perfil;
                    d.Estatus_ID = 1;
                    d.EnvioDatos = 1;//por default se inicia en 1
                    d.FechaModi = DateTime.Now;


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
                  

                    var result = new { r = 1, id=d.NumRegistro, dg =d };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else{//Se actualiza el registro
                    DatosGeneralesStarStaf d = db.DatosGeneralesStarStaf.Find(id);

                    DateTime oDate = Convert.ToDateTime(fecha);
                    d.FechaRegistro = oDate;
                    d.Nombre = nombre.ToUpper();
                    d.ApellidoPaterno = apa.ToUpper();
                    d.ApellidoMaterno = ama.ToUpper();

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
                    d.Comentarios = comen;
                    d.Id_UnidadMed = unimed;
                    //d.UnidadTerminoRegistro = unimedt;
                    d.UnidadTerminoRegistro = (unimedt == 0 ? unimed : unimedt);
                    d.FechaModi = DateTime.Now;

                    //d.Jerarquia_ID = 3;//por default al inicio del registro
                    d.Perfil_ID = perfil;
                    if (d.Estatus_ID == 1 || d.Estatus_ID == 4 || d.Estatus_ID == 5 || d.Estatus_ID == 6 || d.Estatus_ID == 7)
                        d.Estatus_ID = 1;
                    //d.Estatus_ID = 1;
                     if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"));
                    }
                    db.Entry(d).State = EntityState.Modified;
                    db.SaveChanges();

                    FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);

                  

                    //FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), p ="", db);
                    var result = new { r = 2, id = d.NumRegistro, dg = d };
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
                d1.Estatus_ID = 1;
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
                             Descripcion=exs.Especialidad.Descripcion
                         }).ToList();

                var result = new { r = 1, doc = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e) {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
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
                var sol = db.DatosGeneralesStarStaf.Find(id);
                var perfil = sol.Perfil;

                var Query = "select cd.Catalogo_Documento_ID as iddoc,NombreDocumento ,d.Documento_ID,d.NumRegistro,d.completo " +
                            "from Catalogo_Documento as cd " +
                            "inner join Documento as d on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID and d.NumRegistro = " + id + " " +
                            "where TipoDocumento_ID = 3";

                var doctos = fn.EjectQJson(Query);

                var result = new { doctos = doctos, id };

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

        public ActionResult gDocAdm(int idDocumento, int Reg, int idDocCat, string fecha, string nombre, string genero,string fechaNa,string numero,string AnioVig ,int inePass)
        {
           
            try
            {
                if (idDocumento == 0)//nuevo registro
                {
                    if (AnioVig == "")
                        AnioVig = "0";
                    Documento d = new Documento();
                    d.NumRegistro = Reg;
                    d.Catalogo_Documento_ID = idDocCat;
                    DateTime oDate = (fecha != "" ? Convert.ToDateTime(fecha) : Convert.ToDateTime("01-01-1900")); 
                    d.FechaDocumento = oDate;
                    d.NombreDocumento = nombre;
                    d.GeneroDocumento = genero;
                    d.NumeroDocumento = numero;
                    d.rechazado = 0;
                    d.revisadoDGO = 0;
                    d.revisadoJur = 0;
                    DateTime localDate = Convert.ToDateTime("01-01-"+ AnioVig);//esto aplica con la identificación oficial
                    d.InicioVigencia = localDate;
                    DateTime oDate2 = Convert.ToDateTime("12-12-2099");
                    d.FinVigencia = oDate2;
                    d.FechaNacimiento = (fechaNa != "" ? Convert.ToDateTime(fechaNa) : Convert.ToDateTime("01-01-1900"));
                    d.ifePass = inePass;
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


                    var result = new { r = 1, id = d.Documento_ID };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {//Se actualiza
                    var d = db.Documento.Find(idDocumento);
                    DateTime oDate = Convert.ToDateTime(fecha);
                    d.FechaDocumento = oDate;
                    d.NombreDocumento = nombre;
                    d.GeneroDocumento = genero;
                    d.NumeroDocumento = numero;
                    d.FechaNacimiento = (fechaNa!=""? Convert.ToDateTime(fechaNa) : Convert.ToDateTime("01-01-1900"));
                    DateTime localDate = Convert.ToDateTime("01-01-" + AnioVig);//esto aplica con la identificación oficial
                    d.InicioVigencia = localDate;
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
        public async Task<JsonResult> GDocAdi2(int id)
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
                            if (!Directory.Exists(path))
                            { Directory.CreateDirectory(path); }
                            else { System.IO.DirectoryInfo di = new DirectoryInfo(path); System.IO.File.Delete(path+ Path.GetFileName(id + tipo)); }
                            filePath = path + Path.GetFileName(id + tipo);
                            fileContent.SaveAs(filePath);
                            var d = db.Documento.Find(id);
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
            catch (Exception)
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

        public ActionResult agregarEspecialidad(int reg, int idEsp) {
            try {
                //revisamos cuantas especialidades tiene ya asignadas este registro
                var d = (from d1 in db.EspecialidadesXSolicitud where d1.NumRegistro == reg select d1).ToList();
                var total = d.Count();

                var d2 = (from dg in db.DatosGeneralesStarStaf where dg.NumRegistro == reg select dg).FirstOrDefault();
                if (total < d2.Perfil.NumEpecialidades) {
                    EspecialidadesXSolicitud e = new EspecialidadesXSolicitud();
                    e.NumRegistro = reg;
                    e.Especialidad_ID = idEsp;
                    db.EspecialidadesXSolicitud.Add(e);
                    db.SaveChanges();

                    //agregamos el registro del documento de la especialidad agregada, titulo y cedula.
                    var esp = db.Especialidad.Find(idEsp);

                    Documento dc = new Documento();
                    dc.Catalogo_Documento_ID = 1;
                    dc.NumRegistro = reg;
                    dc.completo = 0;
                    dc.idEspecialidad = idEsp;                    
                    db.Documento.Add(dc);
                    db.SaveChanges();

                    dc = new Documento();
                    dc.Catalogo_Documento_ID = 2;
                    dc.NumRegistro = reg;
                    dc.completo = 0;
                    dc.idEspecialidad = idEsp;
                    db.Documento.Add(dc);
                    db.SaveChanges();

                    //como es edicion se regresa a estatus 1
                    var d1 = db.DatosGeneralesStarStaf.Find(d2.NumRegistro);
                    if (System.IO.File.Exists(Server.MapPath("~/Documentos/" + d2.NumRegistro + "/Solicitud" + d2.NumRegistro + ".pdf")))
                    {
                        System.IO.File.Delete(Server.MapPath("~/Documentos/" + d2.NumRegistro + "/Solicitud" + d2.NumRegistro + ".pdf"));
                    }
                    d1.Estatus_ID = 1;
                    d1.EnvioDatos = 1;

                    d1.FechaModi = DateTime.Now;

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

                var result = new { r = 1, doc = e };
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
