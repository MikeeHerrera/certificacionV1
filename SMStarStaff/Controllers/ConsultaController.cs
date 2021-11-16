using SMStarStaff.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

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
            var est = db.Estatus.ToList();
            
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
            var est = db.Estatus.ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            ViewBag.Jerarquia = jerarquia;
            ViewBag.Hospitales = UniMed;
            ViewBag.Est = est;

            return PartialView("Index");
        }


        public ActionResult Consulta(string nombre,string hospital,string folio, string idmedico, string titulos, string FechaIni, string FechaFin,
            int orden, string le, string hospitalT, int permisos)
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
                    Condiciones = " d.Estatus_ID in (1,4,5,6,7,8) ";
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
                }
                var orderby = " order by a.NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = " order by a.NombreUnidad  ";
                    if (orden == 2) orderby = " order by a.NumRegistro ";
                    if (orden == 3) orderby = " order by  a.Medico ";                    
                    if (orden == 4) orderby = " order by convert(datetime, a.FechaRegistro, 103) ";
                    if (orden == 5) orderby = " order by a.tit ";
                    //if (orden == 4) orderby = "order by ep.Codigo desc ";
                }


                var SelectQuery = " select * from (  select NumRegistro,folio, CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico,FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                  "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.Descripcion_Jerarquia,um.Codigo," +
                  " isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit," +//NOTA: regresa el total de documentos legales \|/, y le sumamos 9 que son los administrativos en el calculo de porcentaje
                  " (select count(d1.Documento_ID)as total from documento d1 inner join Catalogo_Documento cd on cd.Catalogo_Documento_ID = d1.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro and cd.TipoDocumento_ID in (1)) as total, " +
                  " (select count(d1.Documento_ID)as total from documento d1 inner join Catalogo_Documento cd on cd.Catalogo_Documento_ID = d1.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro and cd.TipoDocumento_ID in (1,2) and d1.completo = 1) as completos " +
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

                var   solicitudes = fn.EjectQJson(Query);

                if (solicitudes == null || solicitudes=="")
                {
                    var result = new { solicitudes = "" };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }
                else {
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
                            "format([FechaDocumento],'dd/MM/yyyy') as FechaDocumento,isnull(c.Descripcion, '') as [Consejo], "+
                            "format([InicioVigencia],'dd/MM/yyyy')as InicioVigencia,format([FinVigencia],'dd/MM/yyyy')as FinVigencia,isnull([NombreEspecialidad],'')as NombreEspecialidad,isnull([GeneroDocumento],'') as GeneroDocumento, " +
                            " format([FechaVerifica],'dd/MM/yyyy') as FechaVerifica,isnull(TipoVerifica,'') as TipoVerifica,isnull(LugarVerifica,'')as LugarVerifica,isnull(QuienVerifica,'') as QuienVerifica,isnull([NombreOriginalVerifica],'')as NombreOriginalVerifica  " +
                            "from Documento as d " +
                            "left join ConsejoEspecialidad as c on d.Consejo = c.ConsejoEspecialidad_ID " +
                            "where Documento_ID = " + idDoc;


                var doc = fn.EjectQJson(Query);

                var Query2 = "select Documento,TipoDocumento_ID,Numero,Fecha,Nombre,InstitucionEmite,cd.Consejo,cd.FechaInicioVig,cd.FechaFinVig,cd.FechaNacimiento,cd.Tipo, " +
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



        public ActionResult Solicitud(int id){
            try {
                var Query = "select folio,d.IdMedico, NumRegistro,d.Nombre,d.ApellidoPaterno,d.ApellidoMaterno,d.rfc,d.curp,d.Sexo, "+
                "format(d.FechaModi, 'dd/MM/yyyy') as FechaRegistro,format(d.FechaNacimiento, 'dd/MM/yyyy') as FechaNacimiento, "+
                "um.NombreUnidad,um.Codigo,p.Descripcion_Perfil, " +
                "d.Estatus_ID,es.Descripcion as estatus,j.ValorSAP as Descripcion_Jerarquia,d.Direccion,d.NoExt,d.NoInt, " +
                "d.Ciudad,d.Colonia,e.Descripcion as Estado, m.Descripcion as Municipio,d.CodigoPostal,e.Region, " +
                "d.Email,d.TelCelular,d.TelCasa,d.TelConsultorio1,d.TelConsultorio2,d.Comentarios,d.Nacionalidad, " +
                 "isnull( STUFF( " +
                     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp, " +
                    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, " +
                   " umf.NombreUnidad as NombreUnidadT " +
                    "from DatosGeneralesStarStaf as d " +
                "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
               
                "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                "inner join Estatus as es on es.Estatus_ID = d.Estatus_ID " +
                "inner join Jerarquia as j on j.Jerarquia_ID = d.Jerarquia_ID " +
                "left join Estado as e on e.Estado_ID = d.Estado_id " +
                "left join Municipio as m on m.Municipio_ID = d.Municipio_id " +
                "where NumRegistro =" + id;


                var solicitud= fn.EjectQJson(Query);

                var e = (from exs in db.Convenio
                         where exs.NumRegistro == id
                         select new
                         {
                           IdConvenio = exs.IdConvenio,
                             NumAseguradora = exs.NumAseguradora,
                             Nombre = exs.Nombre

                         }).ToList();
                
                var de = (from exs in db.EspecialidadesXSolicitud
                         where exs.NumRegistro == id
                         select new
                         {
                             EspecialidadesXSolicitud_ID = exs.EspecialidadesXSolicitud_ID,
                             NumRegistro = exs.NumRegistro,
                             Especialidad_ID = exs.Especialidad_ID,
                             Descripcion = exs.Especialidad.Descripcion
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

    }
}