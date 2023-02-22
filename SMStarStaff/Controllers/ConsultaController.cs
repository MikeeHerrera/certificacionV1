using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class ConsultaController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private FuncionesGenericas fn = new FuncionesGenericas();
        // GET: Consulta
        public ActionResult Index()
        {
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in  db.UnidadesMedicas on  PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true select um).ToList();// db.UnidadesMedicas.Where(x => x.Ind_Activo).OrderBy(X => X.NombreUnidad).ToList();
            //var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = (from estatus in db.Estatus where estatus.Estatus_ID != 15 select  estatus ).ToList();
            //var est = db.Estatus.ToList();
            
            //var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x=>x.Activo==1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            //var Perfil = db.Perfiles.ToList();

            ViewBag.Jerarquia = jerarquia;
            //ViewBag.Perfil = Perfil;
            //ViewBag.TipoPersona = tipopersona;
            ViewBag.Hospitales = UniMed;
            //ViewBag.Esp = Esp;
            ViewBag.Est = est;

            
            return View();
        }

        public ActionResult IndexP()
        {
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var est = (from estatus in db.Estatus where estatus.Estatus_ID != 15 select  estatus ).ToList();
            //var est = db.Estatus.ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            ViewBag.Jerarquia = jerarquia;
            ViewBag.Hospitales = UniMed;
            ViewBag.Est = est;

            return PartialView("Index");
        }

        public ActionResult btnGeneratePDFFileForProviders(int IdSol, string p)
        {
            string pathCombin = Path.Combine(Server.MapPath("~/Documento/"), IdSol + ".pdf");
            string pathCombinImage = Path.Combine(Server.MapPath("~/Images/"), "logo-small.png");
            return fn.btnGeneratePDFFileForProviders(IdSol, pathCombin,pathCombinImage);
        }
            public ActionResult Consulta(string nombre,string hospital,string folio, string idmedico, string titulos, string FechaIni, string FechaFin,
            int orden, string le, string hospitalT, int permisos, int Estatus)
        {

            try
            {

                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();
                var Condiciones = "";
                var Condiciones2 = "";
                if (le == "E")
                {
                    Condiciones = " d.Estatus_ID in (1) ";
                }
                else {
                    Condiciones = " d.Estatus_ID in (1,4,5,6,7,8,9,10,11,12,13,14,16,17) ";
                }
                

                if (folio != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.folio  like ('%" + folio + "%') ";
                }
                //if (noregistroIni != "")
                //{
                //    if (Condiciones.Length > 0) { Condiciones += " and "; }
                //    Condiciones += " d.NumRegistro  >=  " + noregistroIni + " ";
                //}
                //if (noregistroFin != "")
                //{
                //    if (Condiciones.Length > 0) { Condiciones += " and "; }
                //    Condiciones += " d.NumRegistro  <= " + noregistroFin + " ";
                //}

                if (idmedico != "" && idmedico.Length > 1)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.IdMedico  like  ('%" + idmedico + "%') ";
                }
                if (titulos != "" && titulos.Length > 1)
                {

                    Condiciones2 += " where a.tit  like  ('%" + titulos + "%') ";
                }

                if (FechaIni != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, d.FechaRegistro ,23)  >= '" + FechaIni + "'";
                }

                if (FechaFin != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, d.FechaRegistro ,23) <= '" + FechaFin + "'";
                }

                if (hospital !="0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Id_UnidadMed IN (" + hospital + ")";
                }
                if (hospitalT != "0" )
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.UnidadTerminoRegistro IN (" + hospitalT + ")";
                }
                if (permisos > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.jerarquia_id=" + permisos + " ";
                }
                if (nombre != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
                    Condiciones += " or d.NombreComercial+' '+d.RazonSocial LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
                }
                if (Estatus > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Estatus_ID = " + Estatus ;
                }
                var orderby = " order by a.NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = " order by a.NombreUnidad  ";
                    if (orden == 2) orderby = " order by a.NumRegistro ";
                    if (orden == 3) orderby = " order by  a.Medico ";                    
                    if (orden == 4) orderby = " order by convert(datetime, a.FechaRegistro, 103) DESC";
                    if (orden == 5) orderby = " order by a.tit ";
                    //if (orden == 4) orderby = "order by ep.Codigo desc ";
                }

                var SelectQuery = "";
                                                                                                                                                    /*Se quito d.Nombre Comercial*/

                SelectQuery = " select * from (  select Tipo_Distribuidor, NumRegistro,folio,  CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno,  ' ', d.RazonSocial) as Medico, TipoPersona_id, FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                    "p.Descripcion_Perfil, d.Estatus_ID, d.MontoAnual, d.MontoEsperado, es.Descripcion as estatus,j.Descripcion_Jerarquia,um.Codigo," +
                    " isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit," +//NOTA: regresa el total de documentos legales \|/, y le sumamos 9 que son los administrativos en el calculo de porcentaje
                    "(select count(cd.Catalogo_Documento_ID) as total from Catalogo_Documento cd where cd.Catalogo_Documento_ID != 53 AND cd.Catalogo_Documento_ID != 63) as total, " +
                    
                    "(select count(cd.Catalogo_Documento_ID) as totalAdm from Catalogo_Documento cd where cd.TipoDocumento_ID = 2 AND cd.Catalogo_Documento_ID != 53 AND cd.Catalogo_Documento_ID != 63) as totalAdm, " +
                    "(select count(d1.Documento_ID) as completos from Documento d1 where d1.NumRegistro = d.NumRegistro AND (d1.Catalogo_Documento_ID != 53) AND (d1.Catalogo_Documento_ID != 63))  as completos, " +
                    "(select count(d1.Documento_ID) as completosAdm from Documento d1 join Catalogo_Documento as CDs on d1.Catalogo_Documento_ID = CDs.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro AND (d1.Catalogo_Documento_ID != 59) AND (d1.Catalogo_Documento_ID != 63) AND CDs.TipoDocumento_ID = 2) as completosAdm, " +
                    "isnull( STUFF( " +
                        "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                        " inner join EspecialidadesXSolicitud as espes on e.Especialidad_ID = espes.Especialidad_ID " +
                    "  where espes.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp " +
                    "from DatosGeneralesStarStaf as d " +
                    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                    "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                    "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                    "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID";
                

                if (Condiciones.Length > 0) { SelectQuery += " where"; }
                var Query = " ep.Codigo";
                //Query = SelectQuery + Condiciones + orderby;
                Query = SelectQuery + Condiciones + " )a " + Condiciones2 + " " + orderby;

                var solicitudes = fn.EjectQJson(Query);

                if (solicitudes == null || solicitudes=="")
                {
                    var result = new { solicitudes = "" };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }
                else
                {
                    var result = new { solicitudes = solicitudes };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }

                

               // 
                
            }
            catch (Exception e)
            {
                return Json(new { Error = e.Message });
            }
        }

        public ActionResult ConsultaWS() {
            try {
                ValidacionProveedores VP = new ValidacionProveedores();
                //string Respuesta =  VP.ConsultaREPSE("NAD901023GRA");
                //string Respuesta = VP.ConsultaDocumento("NAD901023GRA", "59");
                string Respuesta = VP.ConsultaListaNegra("NAD901023G");
                var result = new { r = 1, Respuesta = Respuesta };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaBit(int id) {
            try
            {
                
                var Query = "select bf.Bitacora_ID,bf.Descripcion,format( bf.FechaAlta,'dd/MM/yyyy HH:mm') as FechaAlta,usr.NombreCompleto,bf.Registro "+
                        "from Bitacora bf inner join AspNetUsers usr on bf.UserID = usr.Id where bf.Registro ="+id+" order by bf.FechaAlta desc";

                var doctos = fn.EjectQJson(Query);

                var result = new {r=1, res = doctos, id };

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


            public ActionResult consultaDoc(int id,int idDoc)
        {
            try
            {
                
                //var sol = db.DatosGeneralesStarStaf.Find(id);
                //var perfil = sol.Perfil;
                var docto = db.Documento.Find(idDoc);

                var Query = "select [Documento_ID],[NumRegistro],[Catalogo_Documento_ID],[NumeroDocumento],isnull([NombreDocumento],'')as NombreDocumento,isnull([NombreOriginal],'')as NombreOriginal, " +
                            "format([FechaDocumento],'dd/MM/yyyy') as FechaDocumento, Consejo, Validacion, "+
                            "format([InicioVigencia],'dd/MM/yyyy')as InicioVigencia,format([FinVigencia],'dd/MM/yyyy')as FinVigencia,isnull([NombreEspecialidad],'')as NombreEspecialidad,isnull([GeneroDocumento],'') as GeneroDocumento, ifePass, Observaciones, " +
                            " format([FechaVerifica],'dd/MM/yyyy') as FechaVerifica,isnull(TipoVerifica,'') as TipoVerifica,isnull(LugarVerifica,'')as LugarVerifica,isnull(QuienVerifica,'') as QuienVerifica,isnull([NombreOriginalVerifica],'')as NombreOriginalVerifica  " +
                            "from Documento as d " +
                            "left join ConsejoEspecialidad as c on d.Consejo = c.ConsejoEspecialidad_ID " +
                            "where Documento_ID = " + idDoc;


                var doc = fn.EjectQJson(Query);

                var Query2 = "select Documento,TipoDocumento_ID,Numero,Fecha,Nombre,InstitucionEmite,cd.Consejo,cd.FechaInicioVig,cd.FechaFinVig,cd.FechaNacimiento,cd.Tipo, cd.Observaciones, " +
                            " cd.FechaVerifica,cd.TipoVerifica,cd.LugarVerifica,cd.QuienVerifica " +  
                            "  from Documento inner join Catalogo_Documento as cd on Documento.Catalogo_Documento_ID = cd.Catalogo_Documento_ID "+
                              "  where Documento_ID = " + idDoc;


                var docConf = fn.EjectQJson(Query2);

                var doc2 = "";
                var conf2 = "";
                if (docto.Catalogo_Documento_ID == 1) {
                    Query = "select [Documento_ID],[NumRegistro],[Catalogo_Documento_ID],[NumeroDocumento],isnull([NombreDocumento],'')as NombreDocumento, isnull([NombreOriginal],'')as NombreOriginal," +
                            "format([FechaDocumento],'dd/MM/yyyy') as FechaDocumento,isnull(c.Descripcion, '') as [Consejo], " +
                            "format([InicioVigencia],'dd/MM/yyyy')as InicioVigencia,format([FinVigencia],'dd/MM/yyyy')as FinVigencia,isnull([NombreEspecialidad],'')as NombreEspecialidad,isnull([GeneroDocumento],'') as GeneroDocumento " +
                            "from Documento as d " +
                            "left join ConsejoEspecialidad as c on d.Consejo = c.ConsejoEspecialidad_ID " +
                            "where Catalogo_Documento_ID=2 and idEspecialidad = " + docto.idEspecialidad;


                     doc2 = fn.EjectQJson(Query);
                     Query2 = "select Documento,TipoDocumento_ID,Numero,Fecha,Nombre,InstitucionEmite,cd.Consejo,cd.FechaFinVig,cd.FechaInicioVig,cd.FechaNacimiento,cd.Tipo " +
                             "  from Documento inner join Catalogo_Documento as cd on Documento.Catalogo_Documento_ID = cd.Catalogo_Documento_ID " +
                            "where Documento.Catalogo_Documento_ID=2 and Documento.idEspecialidad = " + docto.idEspecialidad;


                    conf2 = fn.EjectQJson(Query2);
                }

                var result = new { docConf = docConf, doc = doc, id, docConf2= conf2 , doc2 = doc2 };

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

        public ActionResult FileType(int sol,int id,int v)
        {
            try
            {


                Documento d = db.Documento.Find(id);

                var n = "";
                var ext = "";
                if (v == 1)
                {
                    n = d.NombreOriginalVerifica;
                    ext = Path.GetExtension(n);
                    ext = 'v' + ext;
                }
                else
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                }

                var result = new { r = 1, ext = ext, id,sol };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult FileTypecontratos(int sol, int id, int v)
        {
            try
            {


                ContratosXProveedor d = db.ContratosXProveedor.Find(id);

                var n = "";
                var ext = "";
                if (v == 1)
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                    ext = 'v' + ext;
                }
                else
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                }

                var result = new { r = 1, ext = ext, id, sol };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult FileTypeanexos(int sol, int id, int v)
        {
            try
            {


                AnexosXProveedor d = db.AnexosXProveedor.Find(id);

                var n = "";
                var ext = "";
                if (v == 1)
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                    ext = 'v' + ext;
                }
                else
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                }

                var result = new { r = 1, ext = ext, id, sol };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult FileTypecartas(int sol, int id, int v)
        {
            try
            {
                CartasXProveedor d = db.CartasXProveedor.Find(id);

                var n = "";
                var ext = "";
                if (v == 1)
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                    ext = 'v' + ext;
                }
                else
                {
                    n = d.NombreOriginal;
                    ext = Path.GetExtension(n);
                }

                var result = new { r = 1, ext = ext, id, sol };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ConsultaAd(int id)
        {
            try
            {
                var d = db.Documento.Where(x => x.CatDocumento.TipoDocumento_ID == 3 && x.NumRegistro == id).Select(x => 
                new { iddoc = x.CatDocumento.TipoDocumento_ID,
                    Documento_ID=x.Documento_ID,
                    Documento = x.CatDocumento.Documento,
                    NumRegistro =x.NumRegistro,
                    NombreDocumento=x.NombreDocumento,
                    completo = x.completo
                }).ToList();

                
                var doctos = d;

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

        public ActionResult MostrarNotificacion(int NumRegistro) {
            try {
                bool MostrarNotificacion = false;

                List<Catalogo_Autorizacion> Autorizaciones = (from maxC in db.Catalogo_Autorizacion 
                                                               select maxC).ToList();

                int AutorizacionActual = (from d in db.DatosGeneralesStarStaf
                                          where d.NumRegistro == NumRegistro
                                          select d.Autorizacion).FirstOrDefault();

                int index = Autorizaciones.FindIndex(x => x.Prioridad == AutorizacionActual);

                if (AutorizacionActual == 0 && Autorizaciones.Count == 1) { 
                    MostrarNotificacion = true;
                }

                else if (index == -1) {
                    MostrarNotificacion = false;
                }

                else if (Autorizaciones[Autorizaciones.Count - 1].Prioridad == Autorizaciones[index + 1].Prioridad) {
                    MostrarNotificacion = true;
                }

                return Json(new { R = 1, MostraNotificacion = MostrarNotificacion});
            }
            catch (Exception e) {
                return Json(new
                {
                    R = 0,
                    Error = e.Message
                });
            }
        }

        public ActionResult ConsultarDocumentos(int Solicitud_ID)
        {
            try
            {
                var query = (from com in db.Documento
                             where com.NumRegistro == Solicitud_ID
                             select new
                             {
                                
                                 Completo=com.completo,
                             }).ToList();

                var doctos = query;

                var result = new { R=1,completos = doctos};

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
        public ActionResult ConsultaAdm(int id)
        {
            try
            {
                var d =
                    from c in db.Catalogo_Documento.Where(c => c.TipoDocumento_ID == 2)
                    from u in db.Documento.Where(x => x.NumRegistro == id && x.Catalogo_Documento_ID == c.Catalogo_Documento_ID).DefaultIfEmpty()
                    select new {
                        iddoc = c.TipoDocumento_ID,
                        Documento_ID = u != null ? u.Documento_ID : 0,
                        Documento = c.Documento,
                        NumRegistro = u != null ? u.NumRegistro : 0,
                        NombreDocumento = u != null ? u.NombreDocumento : "",
                        completo = u != null ? u.completo : 0,
                        Validacion = u != null ? u.Validacion : false
                  };
               
                var doctos = d;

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
        public ActionResult ConsultaCer(int id)
        {
            try
            {
                var d =
                    from c in db.Catalogo_Documento.Where(c => c.TipoDocumento_ID == 3)
                    from u in db.Documento.Where(x => x.NumRegistro == id && x.Catalogo_Documento_ID == c.Catalogo_Documento_ID).DefaultIfEmpty()
                    select new {
                        iddoc = c.TipoDocumento_ID,
                        Documento_ID = u != null ? u.Documento_ID : 0,
                        Documento = c.Documento,
                        NumRegistro = u != null ? u.NumRegistro : 0,
                        NombreDocumento = u != null ? u.NombreDocumento : "",
                        completo = u != null ? u.completo : 0,
                        Validacion = u != null ? u.Validacion : false
                    };
               
                var doctos = d;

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
        public ActionResult ConsultaLegales(int id)
        {
            try
            {

                var d = db.Documento.Where(x => x.CatDocumento.TipoDocumento_ID == 1 && x.NumRegistro == id).Select(x =>
                  new {
                      iddoc = x.CatDocumento.TipoDocumento_ID,
                      Documento_ID = x.Documento_ID,
                      Documento = x.CatDocumento.Documento,
                      NumRegistro = x.NumRegistro,
                      NombreDocumento = x.NombreDocumento,
                      completo=x.completo,
                      Descripcion=db.Especialidad.Where(c=>c.Especialidad_ID==x.idEspecialidad).Select(c=> c.Descripcion).FirstOrDefault()
                  }).ToList();

               

                var doctos = d;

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


		public ActionResult CambioEstatus(int Solicitud_ID, int Est, string Comentario, int Jerarquia)
		{
			try
			{
				var s = db.DatosGeneralesStarStaf.Find(Solicitud_ID);
                if (s.EnvioDatos == 1)
                    s.Estatus_ID = Est;
                else if (s.EnvioDatos == 0)
                    s.Estatus_ID = 8;
				s.Jerarquia_ID = Jerarquia;
                s.folio = s.folio.Substring(0, s.folio.Length - 1) + 'T';
				db.Entry(s).State = EntityState.Modified;
				db.SaveChanges();

				var Usuario = Session["UserID"].ToString();
				var c =new Bitcomentarios();
				c.NumRegsitro = s.NumRegistro;
				c.UserID = Usuario;		
				c.Comentario = Comentario;
				
				c.NumRegsitro = s.NumRegistro;
				c.JerarquiaID = s.Jerarquia_ID;
                c.status = s.Estatus_ID;


                c.Fecha = DateTime.Now;
				/*db.Entry(c).State = EntityState.Added;
				db.SaveChanges();*/
				db.Bitcomentarios.Add(c);
				db.SaveChanges();

                var cuerpoMail = fn.GeneraCuerpoMail(Est, Solicitud_ID);
                var correos = fn.GetCorreos(Solicitud_ID);
                fn.SendMail(cuerpoMail + " <br>Comentario:<br>" + Comentario+ "<br><br> GRACIAS.", correos,"", "Portal de Credencialización solicitud:" + s.folio, "");

                fn.SaveMultiplesFiles(Solicitud_ID, Server.MapPath("~/Documentos/" + Solicitud_ID + "/Solicitud" + Solicitud_ID + ".pdf"), Server.MapPath("~/Documentos/" + Solicitud_ID + "/"), Server.MapPath("~/Images"));


                var result = new { R = 1 };
				return Json(result, JsonRequestBehavior.AllowGet);
			}
			catch (Exception e)
			{
				var result = new { R = 0 };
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
                             Hora = exs.Fecha.ToString("HH : mm"),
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

        public ActionResult ConsultaCertificaciones(int NumRegistro) {
            try
            {

                bool PuedeAutorizar = false;
                var autorizacion = db.DatosGeneralesStarStaf.Find(NumRegistro);

                var max = (from ma in db.Catalogo_Autorizacion 
                           select ma.Prioridad).Max();

                var user = db.Users.Find(Session["UserID"]);

                if (user.Catalogo_Autorizacion_ID != "" && user.Catalogo_Autorizacion_ID != null) { 
                    var ca = db.Catalogo_Autorizacion.Find(Convert.ToInt32(user.Catalogo_Autorizacion_ID));

                    if (autorizacion.Autorizacion < Convert.ToInt32(ca.Prioridad)) {
                        PuedeAutorizar = true;
                    }
                }


                var result = new { r = 1, Auto = autorizacion.Autorizacion, Total = max, PuedeAutorizar = PuedeAutorizar};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e, Auto = "", Total = "", PuedeAutorizar = "" };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        
        public ActionResult ConsultaAlta(int NumRegistro) {
            try
            {

                int AutorizacionesCount = (from ac in db.AutorizacionesXProveedor 
                                           where ac.NumRegistro == NumRegistro
                                           select ac).Count();

                var result = new { r = 1, Count = AutorizacionesCount};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Alta(int NumRegistro, bool Autorizado, string Comentario, string Tipo, bool Enviar, bool UsarProveedor, string CorreoPersonalizado)
        {
            try
            {
                RespuestaCorreos RC = new RespuestaCorreos()
                {
                    Error = false,
                    Log = new List<MensajeCambioEstatus>()
                };

                DatosGeneralesStarStaf prov = db.DatosGeneralesStarStaf.Find(NumRegistro);

                string user_ID = Session["UserID"].ToString();

                var autorizacion = (from a in db.Users
                                    join ca in db.Catalogo_Autorizacion on a.Catalogo_Autorizacion_ID equals ca.Catalogo_Autorizacion_ID.ToString()
                                    where a.Id == user_ID
                                    select ca.Prioridad).FirstOrDefault();

                int Autorizacion = Convert.ToInt32(autorizacion);

                AutorizacionesXProveedor AXE = new AutorizacionesXProveedor()
                {
                    Aceptado = Autorizado,
                    NumRegistro = NumRegistro,
                    Comentario = Comentario.ToUpper(),
                    Fecha = DateTime.Now,
                    Autorizacion = Autorizacion,
                    User_ID = Session["UserID"].ToString(),
                    Tipo = Tipo,
                };

                int Fallos = 0;
                string Error = "";

                if (Autorizado)
                {
                    WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = fn.CrearProveedorSAP(NumRegistro, prov.Estatus_ID);
                    prov.ProveedorSAP = Response.V_NUM_PROV;
                    Error = Response.V_MENSAJE;
                    db.SaveChanges();

                    Fallos = (from t in db.EspecialidadesXSolicitud
                              where t.NumRegistro == prov.NumRegistro && (t.ProveedorSAP_ID == null || t.ProveedorSAP_ID == "")
                              select t).Count();

                    if (Fallos == 0)
                    {
                        if (Enviar)
                        {
                            string correoAutorizador = Session["Email"].ToString();
                            string correoTemporal = (UsarProveedor) ? "" : CorreoPersonalizado;
                            string path = Server.MapPath("~/Images/logo.jpg");
                            string path2 = Server.MapPath("~/Images/Footer.jpg");
                            RC = fn.CorreoCambioEstatus(prov.NumRegistro, "dado de alta", correoAutorizador, correoTemporal, path, path2);
                        }

                        db.AutorizacionesXProveedor.Add(AXE);
                        db.SaveChanges();
                    }
                }

                else {
                    prov.Estatus_ID = 16;
                    db.Entry(prov).State = EntityState.Modified;
                    db.SaveChanges();
                }

                var result = new { r = 1 , Fallos = Fallos, Error = Error, Correos = RC, Autorizado = Autorizado };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult Certificacion(int NumRegistro, bool Autorizado, string Comentario, string Tipo, bool Enviar, bool UsarProveedor, string CorreoPersonalizado) {
            try 
            {
                DatosGeneralesStarStaf prov = db.DatosGeneralesStarStaf.Find(NumRegistro);

                RespuestaCorreos RC = new RespuestaCorreos() {
                    Error = false,
                    Log = new List<MensajeCambioEstatus>()
                };

                string user_ID = Session["UserID"].ToString();

                var autorizacion = (from a in db.Users
                                    join ca in db.Catalogo_Autorizacion on a.Catalogo_Autorizacion_ID equals ca.Catalogo_Autorizacion_ID.ToString()
                                    where a.Id == user_ID
                                    select ca.Prioridad).FirstOrDefault();

                int Autorizacion = Convert.ToInt32(autorizacion);

                int Fallos = 0;

                string especialidades = "";

                if (Autorizado)
                {
                    int MaximaAutorizacion = (from ca in db.Catalogo_Autorizacion select ca.Prioridad).Max();

                    prov.Autorizacion = Autorizacion;

                    if (MaximaAutorizacion == Autorizacion)
                    {
                        // El ID de Certificacion es 13
                        prov.Estatus_ID = 13;
                        WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = fn.CrearProveedorSAP(NumRegistro, prov.Estatus_ID);
                        prov.ProveedorSAP = Response.V_NUM_PROV;

                        Fallos = (from t in db.EspecialidadesXSolicitud
                                  where t.NumRegistro == prov.NumRegistro && (t.ProveedorSAP_ID == null || t.ProveedorSAP_ID == "")
                                  select t).Count();

                        List<string> EspecialidadesSinCertificacion = (from exs in db.EspecialidadesXSolicitud
                                                      join e in db.Especialidad on exs.Especialidad_ID equals e.Especialidad_ID
                                                      where exs.NumRegistro == prov.NumRegistro && 
                                                      (exs.ProveedorSAP_ID == null || exs.ProveedorSAP_ID == "")
                                                      select e.Descripcion).ToList();

                        especialidades = string.Join("\n", EspecialidadesSinCertificacion.ToArray());

                    }

                    if (Fallos == 0) {
                        if (Enviar) { 
                            string correoAutorizador = Session["Email"].ToString();
                            string correoTemporal = (UsarProveedor) ? "" : CorreoPersonalizado;
                            string path = Server.MapPath("~/Images/logo.jpg");
                            string path2 = Server.MapPath("~/Images/Footer.jpg");
                            RC = fn.CorreoCambioEstatus(prov.NumRegistro, "certificado", correoAutorizador, correoTemporal, path, path2);
                        }
                        db.Entry(prov).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                }

                else //Rechazado
                {
                    prov.Autorizacion = 0;

                    //Estatus de rechazado es 16
                    prov.Estatus_ID = 16;
                    db.Entry(prov).State = EntityState.Modified;
                    db.SaveChanges();
                }

                if (Fallos == 0) { 
                    AutorizacionesXProveedor AXE = new AutorizacionesXProveedor()
                    {
                        Aceptado = Autorizado,
                        NumRegistro = NumRegistro,
                        Comentario = Comentario,
                        Fecha = DateTime.Now,
                        Autorizacion = Autorizacion,
                        User_ID = Session["UserID"].ToString(),
                        Tipo = Tipo,
                    };

                    db.AutorizacionesXProveedor.Add(AXE);
                    db.SaveChanges();
                }

                var result = new { r = 1, Fallos = Fallos, Especialidades = especialidades, Correos = RC};
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Solicitud(int id){
            try {
                var Query= "";



                Query = "select format(Antiguedad, 'dd/MM/yyyy') as Antiguedad, AnioEjercicio,ListaNegra,Tipo_Distribuidor,folio, pa.Descripcion as PaisDescripcion, CR.CodigoSAP, cdc.Descripcion_Corta as DiasCredito, GiroEmpresa, MontoAnual, MontoEsperado,DiasCheck, d.IdMedico as IdProveedor, TipoPersona_id, NumRegistro,d.Nombre,d.ApellidoPaterno,d.ApellidoMaterno,d.rfc,d.curp,d.Sexo, d.NoExt, d.NombreComercial, d.RazonSocial, " +
                "format(d.FechaModi, 'dd/MM/yyyy') as FechaRegistro,format(d.FechaNacimiento, 'dd/MM/yyyy') as FechaNacimiento, " +
                "um.NombreUnidad,um.Codigo,p.Descripcion_Perfil, " +
                "d.Estatus_ID,es.Descripcion as estatus, j.ValorSAP as Descripcion_Jerarquia,d.Direccion,d.NoExt,d.NoInt, " +
                "d.Ciudad,d.Colonia,e.Descripcion as Estado, m.Descripcion as Municipio,d.CodigoPostal,e.Region, " +
                "d.Email,d.TelCelular,d.TelCasa,d.TelConsultorio1,d.TelConsultorio2,d.Comentarios,d.Nacionalidad, " +

                "(select COALESCE(STRING_AGG((NULLIF(cp.Observaciones, '')), ', '),'')  from ContratosXProveedor as cp where d.NumRegistro = cp.NumRegistro) as ComentariosContratos, " +
                " (select COALESCE(STRING_AGG((NULLIF(ap.Observaciones, '')), ', '),'') from AnexosXProveedor as ap where d.NumRegistro = ap.NumRegistro) as ComentariosAnexos, " +
                " (select COALESCE(STRING_AGG((NULLIF(doc.Observaciones, '')), ', '),'')  from Documento as doc where d.NumRegistro = doc.NumRegistro) as ComentariosDocumentos, " +
                " (select COALESCE(STRING_AGG((NULLIF(ca.Observaciones, '')), ', '), '') from CartasXProveedor as ca where d.NumRegistro = ca.NumRegistro) as ComentariosCartas, "+
                " COALESCE((NULLIF(d.Comentarios, '')), ' ') as ComentariosProveedor, " +

                 "isnull( STUFF( " +
                     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp, " +
                    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, " +
                   " umf.NombreUnidad as NombreUnidadT " +
                    "from DatosGeneralesStarStaf as d " +
                "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                "inner join Paises as pa on pa.Pais_ID = d.Pais_ID " +
                "left join Catalogo_Ramos as CR on CR.Descripcion = GiroEmpresa " +
                "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                "left join Catalogo_Dias_Credito as cdc on cdc.CodigoSAP = d.DiasCredito " +
                "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                "inner join Estatus as es on es.Estatus_ID = d.Estatus_ID " +
                "inner join Jerarquia as j on j.Jerarquia_ID = d.Jerarquia_ID " +
                "left join Estado as e on e.Estado_ID = d.Estado_id " +
                "left join Municipio as m on m.Municipio_ID = d.Municipio_id " +
                "where NumRegistro =" + id;


                var solicitud = fn.EjectQJson(Query);

                var e = (from exs in db.Convenio
                         where exs.NumRegistro == id
                         select new
                         {
                           IdConvenio = exs.IdConvenio,
                             NumAseguradora = exs.NumAseguradora,
                             Nombre = exs.Nombre

                         }).ToList();
                
                var de = (from exs in db.EspecialidadesXSolicitud
                          join esp in db.Especialidad on exs.Especialidad_ID equals esp.Especialidad_ID
                          where exs.NumRegistro == id
                          select new
                          {
                             EspecialidadesXSolicitud_ID = exs.EspecialidadesXSolicitud_ID,
                             NumRegistro = exs.NumRegistro,
                             Especialidad_ID = exs.Especialidad_ID,
                             Descripcion = exs.Especialidad.Descripcion,
                             ProveedorSAP_ID = exs.ProveedorSAP_ID,
                             MontoEsperado = esp.MontoEsperado,
                             MontoAnual = exs.MontoAnual,
                         }).ToList();

                var result = new { solicitud = solicitud,doc=e,doc2=de};

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e)
            {
                return Json(new { Error = e.Message
            });
            }
        }

        public ActionResult SolicitudActividades(int id)
        {
            try
            {
                var Query = "select Descripcion, Estatus from ActividadEconomica WHERE Documento_ID =" + id;
                var solicitud = fn.EjectQJson(Query);
                var RJs = Json(solicitud, JsonRequestBehavior.AllowGet);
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

        public ActionResult SolicitudEstructura(int id)
        {
            try
            {
                var Query = "select Estructura, Capital from EstructuraAccionaria WHERE Usuario_ID =" + id;
                var solicitud = fn.EjectQJson(Query);
                var RJs = Json(solicitud, JsonRequestBehavior.AllowGet);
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
        public ActionResult SolicitudClientes(int id)
        {
            try
            {
                var Query = "select Monto, Cliente, URL from ClientesProveedor WHERE Usuario_ID =" + id;
                var solicitud = fn.EjectQJson(Query);
                var RJs = Json(solicitud, JsonRequestBehavior.AllowGet);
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

        public ActionResult SolicitudContratos(int id)
        {
            try
            {
                var Contratos = (from contratos in db.ContratosXProveedor
                                 where contratos.NumRegistro == id
                                 select new
                                 {
                                     Concepto = contratos.Concepto,
                                     Fecha = contratos.InicioVigencia,
                                     Validacion = contratos.Validacion,
                                     Id = "contrato"+ contratos.ContratosXProveedor_ID,
                                     IdProveedor = id,
                                     idDocumento = contratos.ContratosXProveedor_ID,
                                     nombreOriginal = contratos.NombreOriginal
                                 }).ToList();
                
                var RJs = Json(Contratos, JsonRequestBehavior.AllowGet);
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

        public ActionResult SolicitudAnexos(int id)
        {
            try
            {
                var Anexo = (from anexo in db.AnexosXProveedor
                                 where anexo.NumRegistro == id
                                 select new
                                 {
                                     Nombre = anexo.NombreDocumento,
                                     Validacion = anexo.Validacion,
                                     Id = "contrato" + anexo.AnexoXProveedor_ID,
                                     IdProveedor = id,
                                     idDocumento = anexo.AnexoXProveedor_ID,
                                     nombreOriginal = anexo.NombreOriginal
                                 }).ToList();

                var RJs = Json(Anexo, JsonRequestBehavior.AllowGet);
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

        public ActionResult SolicitudCartas(int id)
        {
            try
            {
                var Anexo = (from carta in db.CartasXProveedor
                             where carta.NumRegistro == id
                             select new
                             {
                                 Nombre = carta.NombreDocumento,
                                 Validacion = carta.Validacion,
                                 Id = "carta" + carta.CartaXProveedor_ID,
                                 IdProveedor = id,
                                 idDocumento = carta.CartaXProveedor_ID,
                                 nombreOriginal = carta.NombreOriginal
                             }).ToList();

                var RJs = Json(Anexo, JsonRequestBehavior.AllowGet);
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

    [Serializable]
    public class ConsultaClass {
        public string Codigo { get; set; }
        public string Descripcion_Jerarquia { get; set; }
        public string Descripcion_Perfil { get; set; }
        public int Estatus_ID { get; set; }
        public string FechaRegistro { get; set; }
        public string Medico { get; set; }
        public string MontoAnual { get; set; }
        public string NombreUnidad { get; set; }
        public int NumRegistro { get; set; }
        public int TipoPersona_id { get; set; }
        public int Tipo_Distribuidor { get; set; }
        public int completos { get; set; }
        public string esp { get; set; }
        public string estatus { get; set; }
        public string folio { get; set; }
        public string tit { get; set; }
        public int total { get; set; }
        public int totalAdmin { get; set; }
    }


    [Serializable]
    public class Registros {
        public List<ConsultaClass> Registro;
    }
}