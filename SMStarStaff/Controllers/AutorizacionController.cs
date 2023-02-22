using iTextSharp.text.pdf;
using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class AutorizacionController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private FuncionesGenericas fn = new FuncionesGenericas();
        // GET: Autorizacion
        public ActionResult Index()
        {
            ViewBag.AuthJ =  db.Configuracion.Find(1).Valor;
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();// db.UnidadesMedicas.Where(x => x.Ind_Activo).OrderBy(X => X.NombreUnidad).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            var Perfil = db.Perfiles.ToList();

            var jerarquiaDatos = (from j in db.Jerarquia
                                  where j.Activo == 1
                                  select new auxjerarquia
                                  {
                                      identificador = j.Jerarquia_ID,
                                      descripcionJera = j.Descripcion_Jerarquia,
                                      idSap = j.idSAP,
                                      valorsap = j.ValorSAP,
                                  }).ToList();


            ViewBag.JerarquiaDatos = jerarquiaDatos;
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
            ViewBag.AuthJ = db.Configuracion.Find(1).Valor;
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x=> x.Activo==1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            var Perfil = db.Perfiles.ToList();


            var jerarquiaDatos = (from j in db.Jerarquia
                                  where j.Activo==1
                                  select new auxjerarquia
                                  {
                                      identificador = j.Jerarquia_ID,
                                      descripcionJera = j.Descripcion_Jerarquia,
                                      idSap = j.idSAP,
                                      valorsap = j.ValorSAP,
                                  }).ToList();

            ViewBag.JerarquiaDatos = jerarquiaDatos;
            ViewBag.Jerarquia = jerarquia;
            ViewBag.Perfil = Perfil;
            ViewBag.TipoPersona = tipopersona;
            ViewBag.Hospitales = UniMed;
            ViewBag.Esp = Esp;
            ViewBag.Est = est;


            return PartialView("Index");
        }
        public ActionResult CambioEstatus(int Solicitud_ID, int Est, string Comentario, int Jerarquia,int bandera)
        {
            try
            {
                var OrgEst = 6;
                var auth = db.Configuracion.Find(1).Valor;
                var s = db.DatosGeneralesStarStaf.Find(Solicitud_ID);
                if (Est == 6 && auth == false)
                    Est = 8;
                else if (Est == 6 || auth == true)
                    Jerarquia = 1;
                

                s.Estatus_ID = Est;
                if (s.Estatus_ID == 8 || auth == false) {
                    //asignamos la fecha en que se otorgaron permisos de jerarquia, es cuando pasa a estatus 8
                    s.FechaPermisos = DateTime.Now;
                }
                s.Jerarquia_ID = Jerarquia;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();

                var Usuario = Session["UserID"].ToString();
                var c = new Bitcomentarios();
                c.NumRegsitro = s.NumRegistro;
                c.UserID = Usuario;
                c.Comentario = Comentario;

                c.NumRegsitro = s.NumRegistro;
                c.JerarquiaID = s.Jerarquia_ID;
                c.status = OrgEst;
                c.Fecha = DateTime.Now;
                /*db.Entry(c).State = EntityState.Added;
				db.SaveChanges();*/
                db.Bitcomentarios.Add(c);
                db.SaveChanges();

                if (OrgEst == 6 && auth == false)
                {
                    var cx = new Bitcomentarios();
                    cx.NumRegsitro = s.NumRegistro;
                    cx.UserID = Usuario;// "8162cfa5-68ed-4cec-b237-ae97e2f14b0e";
                    cx.Comentario = "Esta solicitud fue autorizada por la DGOySP sin la autorización de Jurídico";

                    cx.NumRegsitro = s.NumRegistro;
                    cx.JerarquiaID = s.Jerarquia_ID;
                    cx.status = s.Estatus_ID;
                    cx.Fecha = DateTime.Now;
                    /*db.Entry(c).State = EntityState.Added;
                    db.SaveChanges();*/
                    db.Bitcomentarios.Add(cx);
                    db.SaveChanges();
                }

                fn.Bitacora(1, s.NumRegistro, Session["UserID"].ToString(), s, db);

                var cuerpoMail = fn.GeneraCuerpoMail(Est, Solicitud_ID);
                var correos = fn.GetCorreos(Solicitud_ID);

                fn.SendMail(cuerpoMail + " <br>Comentario:<br>" + Comentario + "<br><br> GRACIAS.", correos, "", "Portal de Credencialización solicitud:" + s.folio, "");

                var g = new CredencialvirtualController();
    
                List<int> i = new List<int>();
                i.Add(s.NumRegistro);
                g.SendMail(i);
                var result = new { R = 1, bandera };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { R = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult Consulta(string nombre, string hospital, string folio, string noregistroIni, string noregistroFin, string FechaIni, string FechaFin,
            int orden, string hospitalT, int permisos)
        {

            try
            {

                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();
                var Condiciones = " d.Estatus_ID in (0)";
                var r = db.Users.Find(Usuario);
                
                if (Session["F21"].ToString() == "1")
                {
                    Condiciones = " d.Estatus_ID in (4) ";
                }
                else if (Session["F22"].ToString() == "1")
                {
                    Condiciones = " d.Estatus_ID in (6) ";
                }
                



                if (folio != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.folio  like ('%" + folio + "%') ";
                }
                if (noregistroIni != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.NumRegistro  >=  " + noregistroIni + " ";
                }
                if (noregistroFin != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.NumRegistro  <= " + noregistroFin + " ";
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

                if (hospital != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Id_UnidadMed IN (" + hospital + ")";
                }

                if (hospitalT != "0")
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
                var orderby = " order by d.NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = "order by um.Codigo, NumRegistro  ";
                    if (orden == 2) orderby = "order by NumRegistro ";
                    if (orden == 3) orderby = "order by  d.Nombre ";
                    //if (orden == 4) orderby = "order by ep.Codigo desc ";
                }


                var SelectQuery = "  select NumRegistro,folio, CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico,FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                  "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.Descripcion_Jerarquia,um.Codigo " +
                    "from DatosGeneralesStarStaf as d " +
                  "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                  "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                  "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                  "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                  "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID";


                if (Condiciones.Length > 0) { SelectQuery += " where"; }
                var Query = " ep.Codigo";
                Query = SelectQuery + Condiciones + orderby;

                var solicitudes = fn.EjectQJson(Query);

                if (solicitudes == null || solicitudes == "")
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
		public ActionResult Tabla(int id)
		{
			try
			{
				var e = (from exs in db.Bitcomentarios
						 where exs.NumRegsitro == id
						 select new
						 {
                             status= exs.status,
                             Fecha = exs.Fecha,
                            // Hora = exs.Fecha.ToString("HH : mm"),
                             Jerarquia =(from i in db.Jerarquia where i.Jerarquia_ID==exs.JerarquiaID select i.Descripcion_Jerarquia).FirstOrDefault(),
                             Usuario = (from u in db.Users where u.Id== exs.UserID select u.UserName).FirstOrDefault(),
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
        public ActionResult consultaDoc(int id, int idDoc)
        {
            try
            {

                //var sol = db.DatosGeneralesStarStaf.Find(id);
                //var perfil = sol.Perfil;
                var docto = db.Documento.Find(idDoc);
                if(!System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Union" + idDoc + ".pdf")))
                { 
                    fn.SaveMultiplesFilesDoc(idDoc, Server.MapPath("~/Documentos/" + id + "/Union" + idDoc + ".pdf"), Server.MapPath("~/Documentos/" + id + "/"));
                }
                var Query = "select [Documento_ID],[NumRegistro],[Catalogo_Documento_ID],[NumeroDocumento],isnull([NombreDocumento],'')as NombreDocumento,isnull([NombreOriginal],'')as NombreOriginal, " +
                            "format([FechaDocumento],'dd/MM/yyyy') as FechaDocumento,isnull(c.Descripcion, '') as [Consejo], " +
                            "format([InicioVigencia],'dd/MM/yyyy')as InicioVigencia,format([FinVigencia],'dd/MM/yyyy')as FinVigencia,isnull([NombreEspecialidad],'')as NombreEspecialidad,isnull([GeneroDocumento],'') as GeneroDocumento, " +
                            " format([FechaVerifica],'dd/MM/yyyy') as FechaVerifica,isnull(TipoVerifica,'') as TipoVerifica,isnull(LugarVerifica,'')as LugarVerifica,isnull(QuienVerifica,'') as QuienVerifica,isnull([NombreOriginalVerifica],'')as NombreOriginalVerifica  " +
                            "from Documento as d " +
                            "left join ConsejoEspecialidad as c on d.Consejo = c.ConsejoEspecialidad_ID " +
                            "where Documento_ID = " + idDoc;


                var doc = fn.EjectQJson(Query);

                var Query2 = "select Documento,TipoDocumento_ID,Numero,Fecha,Nombre,InstitucionEmite,cd.Consejo,cd.FechaInicioVig,cd.FechaFinVig,cd.FechaNacimiento,cd.Tipo, " +
                            " cd.FechaVerifica,cd.TipoVerifica,cd.LugarVerifica,cd.QuienVerifica " +
                            "  from Documento inner join Catalogo_Documento as cd on Documento.Catalogo_Documento_ID = cd.Catalogo_Documento_ID " +
                              "  where Documento_ID = " + idDoc;


                var docConf = fn.EjectQJson(Query2);

                var doc2 = "";
                var conf2 = "";
                if (docto.Catalogo_Documento_ID == 1)
                {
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

                var result = new { docConf = docConf, doc = doc, id, docConf2 = conf2, doc2 = doc2 };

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

        public ActionResult ConsultaAd(int id)
        {
            try
            {
                var d = db.Documento.Where(x => x.CatDocumento.TipoDocumento_ID == 3 && x.NumRegistro == id).Select(x =>
                new {
                    iddoc = x.CatDocumento.TipoDocumento_ID,
                    Documento_ID = x.Documento_ID,
                    Documento = x.CatDocumento.Documento,
                    NumRegistro = x.NumRegistro,
                    NombreDocumento = x.NombreDocumento,
                    completo = x.completo,
                    revisadodgo = x.revisadoDGO,
                    revisadojur = x.revisadoJur,
                    recahzado = x.rechazado,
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
        public ActionResult ConsultaAdm(int id)
        {
            try
            {
                var d =
                    from c in db.Catalogo_Documento.Where(c => c.TipoDocumento_ID == 2)
                    from u in db.Documento.Where(x => x.NumRegistro == id && x.Catalogo_Documento_ID == c.Catalogo_Documento_ID).DefaultIfEmpty()
                    select new
                    {
                        iddoc = c.TipoDocumento_ID,
                        Documento_ID = u != null ? u.Documento_ID : 0,
                        Documento = c.Documento,
                        NumRegistro = u != null ? u.NumRegistro : 0,
                        NombreDocumento = u != null ? u.NombreDocumento : "",
                        completo = u != null ? u.completo : 0,
                        revisadodgo = u != null ? u.revisadoDGO : 0,
                        revisadojur = u != null ? u.revisadoJur : 0,
                        recahzado = u != null ? u.rechazado : 0,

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
                      completo = x.completo,
                      revisadodgo = x.revisadoDGO,
                      revisadojur = x.revisadoJur,
                      recahzado = x.rechazado,
                      Descripcion = db.Especialidad.Where(c => c.Especialidad_ID == x.idEspecialidad).Select(c => c.Descripcion).FirstOrDefault()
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
        public ActionResult FileType(int sol, int id, int v)
        {
            try
            {
                

                Documento d = db.Documento.Find(id);

                var pestana = from pes in db.Documento
                               where pes.Documento_ID == id
                               select new
                               {
                                   conse = pes.CatDocumento.Catalogo_Documento_ID,

                               };
                var azi = pestana;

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
                //-----variables de cajon
                var datos = d.NombreOriginal;
                var extcion = Path.GetExtension(datos);


                var result = new { r = 1, ext = ext, id, sol, extcion,azi };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Solicitud(int id)
        {
            try
            {
                var Query = "select folio, NumRegistro,d.Nombre,d.ApellidoPaterno,d.ApellidoMaterno,d.rfc,d.curp,d.Sexo, " +
                "format(d.FechaRegistro, 'dd/MM/yyyy') as FechaRegistro,format(d.FechaNacimiento, 'dd/MM/yyyy') as FechaNacimiento, " +
                "um.NombreUnidad,um.Codigo,p.Descripcion_Perfil, " +
                "d.Estatus_ID,es.Descripcion as estatus,j.ValorSAP as  Descripcion_Jerarquia,d.Direccion,d.NoExt,d.NoInt, " +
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
                          where exs.NumRegistro == id
                          select new
                          {
                              EspecialidadesXSolicitud_ID = exs.EspecialidadesXSolicitud_ID,
                              NumRegistro = exs.NumRegistro,
                              Especialidad_ID = exs.Especialidad_ID,
                              Descripcion = exs.Especialidad.Descripcion
                          }).ToList();

                if (!System.IO.File.Exists(Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf")))
                {
                    fn.SaveMultiplesFiles(id, Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf"), Server.MapPath("~/Documentos/" + id + "/"), Server.MapPath("~/Images"));
                }
                 int numberOfPages = 0;
                var path = Server.MapPath("~/Documentos/" + id + "/Solicitud" + id + ".pdf");
                if (System.IO.File.Exists(path)) {
                    try
                    {
                        PdfReader pdfReader = new PdfReader(path);
                        numberOfPages = pdfReader.NumberOfPages;
                    }
                    catch (Exception ex)
                    {
                        var Error = ex.Message;
                        numberOfPages = 0;
                    }
                }

              

                var result = new { solicitud = solicitud, doc = e, doc2 = de, numberOfPages };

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
        public ActionResult AccionesDocumentos(int sol_Id,int id_doc,int dato,int pestana,int RolTipo)
        {
            try
            {
                var m = db.Documento.Find(id_doc);

                if (dato == 2){

                    switch (RolTipo)
                    {
                        case 1:
                            m.rechazado = 1;
                            m.revisadoDGO = 0;
                            break;
                        case 2:
                            m.rechazado = 1;
                            m.revisadoJur = 0;
                            break;
                    }
       //             m.rechazado = 1;
         //           m.revisadoJur = 0;
                    db.Entry(m).State = EntityState.Modified;
                    db.SaveChanges();

                    fn.Bitacora(3, m.NumRegistro, Session["UserID"].ToString(), m , db);

                    var v = 2;
                    var result = new {r =1 , sol_Id, id_doc, v, pestana };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }
                else
                {
                    switch (RolTipo)
                    {
                        case 1:
                            m.rechazado = 0;
                            m.revisadoDGO = 1;
                            break;
                        case 2:
                            m.rechazado = 0;
                            m.revisadoJur = 1;
                            break;
                    }
              //      m.revisadoJur = 1;
                //    m.rechazado = 0;
                    db.Entry(m).State = EntityState.Modified;
                    db.SaveChanges();
                    var v = 1;
                    var result = new { r = 1, sol_Id, id_doc,v, pestana };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;

                }

              

            }
            catch (Exception e)
            {
                return Json(new
                {
                    Error = e.Message
                });
            }

        }
        public ActionResult ConsultarDocumentos(int Solicitud_ID,int activo)
        {
            try
            {
                var query = (from com in db.Documento
                             where com.NumRegistro == Solicitud_ID
                             select new
                             {
                                 Nombre=com.CatDocumento.Documento,
                                 tienenombre=com.NombreDocumento,
                                 DGO=com.revisadoDGO,
                                 Juridico=com.revisadoJur,
                                 rechaza = com.rechazado,
                             }).ToList();

                var doctos = query;

                var result = new { R = 1, Documentos = doctos, activo };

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



        // GET: Autorizacion/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Autorizacion/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Autorizacion/Create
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

        // GET: Autorizacion/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Autorizacion/Edit/5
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

        // GET: Autorizacion/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Autorizacion/Delete/5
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
