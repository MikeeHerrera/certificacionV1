using OfficeOpenXml;
using OfficeOpenXml.Style;
using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class ListGeneralController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private FuncionesGenericas fn = new FuncionesGenericas();
        // GET: ListGeneral
        public ActionResult Index()
        {
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            ViewBag.Jerarquia = jerarquia;
            ViewBag.UniMed = UniMed;
            ViewBag.Est = est;
            return View();
        }
        public ActionResult IndexP()
        {
            Session["Fnombre"] = "";
            Session["Fhospital"] = "";
            Session["folio"] = "";
            Session["FnoIni"] = "";
            Session["FnoFin"] = "";
            Session["FfIni"] = "";
            Session["FfFni"] = "";
            Session["Forden"] = "";
            Session["status"] = "";
            Session["conv"] = "";
            Session["FhospitalT"] = "";
            Session["Fpermisos"] = "";
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var est = db.Estatus.ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            ViewBag.Jerarquia = jerarquia;
            ViewBag.UniMed = UniMed;
            ViewBag.Est = est;

            return PartialView("Index");
        }

        public class c1 {
            string rfc { set; get; }
            string nombre { set; get; }
        }

        public ActionResult ConsultaRegistro(int id) {
            try
            {
                Session["ConsultaRegistro"] = id;


                var result = new { r = 1 };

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




        public ActionResult Elimina(int id)
        {
            try
            {

                string path = Server.MapPath("~/Documentos/" +id+"/" );
                if (Directory.Exists(path)) {
                    System.IO.DirectoryInfo di = new DirectoryInfo(path);
                    foreach (FileInfo itm in di.GetFiles()) { try { itm.Delete(); } catch (Exception e) { } }
                    Directory.Delete(path);
                }

                var query = "delete from Documento where NumRegistro=" + id + " ;" +
                          "delete from EspecialidadesXSolicitud where NumRegistro = " + id + " ;" +
                          "delete from Bitacora where Registro= " + id + " ;" +
                          "delete from DatosGeneralesStarStaf where NumRegistro = " + id + " ;";

                var solicitudes = fn.EjectQJson(query);

                var result = new { r = 1 };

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


        public ActionResult Consulta(string nombre, string hospital,string folio, string idmedico, string titulos, string FechaIni, string FechaFin,
           int orden, int status, string conv, string c1, string hospitalT, int permisos)
        {

            try
            {
                Session["Fnombre"] = nombre;
                Session["folio"] = folio;
                Session["Fhospital"] = hospital;
                Session["FnoIni"] = idmedico;
                Session["FnoFin"] = titulos;
                Session["FfIni"] = FechaIni;
                Session["FfFni"] = FechaFin;
                Session["Forden"] = orden;
                Session["status"] = status;
                Session["conv"] = c1;

                Session["FhospitalT"] = hospitalT;
                Session["Fpermisos"] = permisos;

                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();

                var Condiciones = "";//" d.Estatus_ID in (1,4,5,6,7) ";// d.Estatus_ID in (1,4,5,6,7)  ";
                var Condiciones2 = "";
                if (folio != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.folio  like ('%" + folio + "%') ";
                }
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

                if (hospital != "0" )
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Id_UnidadMed IN (" + hospital + ") ";
                }

                if (hospitalT != "0" )
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.UnidadTerminoRegistro IN (" + hospitalT + ") ";
                }

                if (nombre != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
                }
                if (status>0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Estatus_ID="+ status+" ";
                }
                if (permisos > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.jerarquia_id=" + permisos + " ";
                }

                if (c1 != "")
                {
                    //if (Condiciones.Length > 0) { Condiciones += " and "; }
                    //Condiciones += "d.NumRegistro in (select c.NumRegistro from convenio c where c.NumAseguradora in (" + conv + ")) ";
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.NumRegistro in (select c.NumRegistro from convenio c where c.NumAseguradora in(" + c1 + "))";
                }

                var orderby = " order by NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = " order by a.Codigo,a.NumRegistro   ";
                    if (orden == 2) orderby = " order by a.NumRegistro ";
                    if (orden == 3) orderby = " order by  a.IdMedico ";
                    if (orden == 4) orderby = " order by a.NumRegistro ";
                    if (orden == 5) orderby = " order by a.tit ";
                    if (orden == 6) orderby = " order by a.Estatus_ID ";
                    //if (orden == 4) orderby = "order by d.FechaRegistro";
                }




                var SelectQuery = " select * from ( select d.NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico," +
                    "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                    "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP,um.Codigo, " +
                    "isnull( STUFF( " +
                     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp, " +
                    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, d.IdMedico, " +
                    " d.Nombre, FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaModi ,FORMAT( d.FechaModi,'yyyyMMddHHmm')as FechaOrd, umf.NombreUnidad as NombreUnidadT " +
                    "from DatosGeneralesStarStaf as d " +
                    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                    //"inner join TipoPersona as tp on tp.TipoPersona_ID = d.TipoPersona_id " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                    "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                    "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                    "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID " +
                          "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                    " ";




                if (Condiciones.Length > 0) { SelectQuery += " where"; }
                var Query = " ep.Codigo";
                Query = SelectQuery + Condiciones + " )a " +Condiciones2+" "+ orderby;
                var solicitudes = fn.EjectQJson(Query);
                var result = new { solicitudes };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                //var solicitudes = fn.EjectQDt(Query);

                //if (solicitudes == null || solicitudes == "")
                //if (solicitudes.Rows.Count <= 0)
                //{
                //    var result = new { solicitudes = "" };
                //    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                //    RJs.MaxJsonLength = 2147483644;
                //    return RJs;
                //}
                //else
                //{
                //    List<med> Solicitudes = new List<med>();
                //    for (int x = 0; x < solicitudes.Rows.Count; x++) {
                //        med aux = new med();
                //        aux.NumRegistro = solicitudes.Rows[x].ItemArray[0].ToString();
                //        aux.folio = solicitudes.Rows[x].ItemArray[1].ToString();
                //        aux.Medico = solicitudes.Rows[x].ItemArray[2].ToString();
                //        aux.FechaRegistro = solicitudes.Rows[x].ItemArray[3].ToString();
                //        aux.NombreUnidad = solicitudes.Rows[x].ItemArray[4].ToString();
                //        aux.Descripcion_Perfil = solicitudes.Rows[x].ItemArray[5].ToString();
                //        aux.Estatus_ID = solicitudes.Rows[x].ItemArray[6].ToString();
                //        aux.estatus = solicitudes.Rows[x].ItemArray[7].ToString();
                //        aux.Descripcion_Jerarquia = solicitudes.Rows[x].ItemArray[8].ToString();
                //        aux.Codigo = solicitudes.Rows[x].ItemArray[9].ToString();
                //        aux.esp = solicitudes.Rows[x].ItemArray[10].ToString();
                //        aux.tit = solicitudes.Rows[x].ItemArray[11].ToString();
                //        aux.IdMedico = solicitudes.Rows[x].ItemArray[12].ToString();
                //        aux.FechaModi = solicitudes.Rows[x].ItemArray[14].ToString();
                //        aux.FechaOrd= solicitudes.Rows[x].ItemArray[15].ToString();


                //        Solicitudes.Add(aux);
                //        //doc administrativos faltantes
                //        /* int numRegistro = Convert.ToInt32(solicitudes.Rows[x].ItemArray[0].ToString());
                //         var ad1 = (from ad in db.Documento
                //                    join dc in db.Catalogo_Documento
                //                    on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                //                    where ad.NumRegistro == numRegistro
                //                    && dc.TipoDocumento_ID == 2
                //                    && ad.completo == 1
                //                    select ad.NombreDocumento).ToList();

                //         //sacamos el numero de documentos legales faltantes
                //         var ad2 = (from ad in db.Documento
                //                    join dc in db.Catalogo_Documento
                //                    on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                //                    where ad.NumRegistro == numRegistro
                //                    && dc.TipoDocumento_ID == 1
                //                    && ad.completo == 0
                //                    select ad).ToList();

                //         var totadm= 8 - ad1.Count();
                //         aux.DocAdm = totadm.ToString();

                //         aux.DocLegales= ad2.Count().ToString();*/
                //    }
                //    var result = new { solicitudes = jsonSerialiser.Serialize(Solicitudes) };

                //    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                //    RJs.MaxJsonLength = 2147483644;
                //    return RJs;
                //}
                //var result = new { solicitudes = solicitudes };

                //var RJs = Json(result, JsonRequestBehavior.AllowGet);
                //RJs.MaxJsonLength = 2147483644;
                //return RJs;
            }
            catch (Exception e)
            {
                return Json(new { Error = e.Message + "--ERROR JAi--" });
            }
        }

        public ActionResult ListDocFaltantes(int id) {
            try {
                //doc administrativos faltantes
                
                /*var ad1 = (from ad in db.Documento
                           join dc in db.Catalogo_Documento
                           on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                           where ad.NumRegistro == id
                           && dc.TipoDocumento_ID == 2                           
                           select ad).ToList();*/
                var sql = "select c.Documento, d.completo from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro ="+id+" where c.TipoDocumento_ID = 2";

                var ad1 = fn.EjectQJson(sql);

                //sacamos el numero de documentos legales faltantes
                var ad2 = (from ad in db.Documento
                           join dc in db.Catalogo_Documento
                           on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                           where ad.NumRegistro == id
                           && dc.TipoDocumento_ID == 1
                           select new {
                               NombreDocumento = dc.Documento +" "+ ad.NombreDocumento,
                               ad.completo
                           }).ToList();

                //return Json(new { Adm = ad1, Leg = ad2});
                var result = new { Adm = ad1, Leg = ad2, R=1};

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e) {
                return Json(new {R=0, Error = e.Message + "--ERROR JAi--" });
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

        public ActionResult llenaTlbC(string idMed, string n) {
            try {
                var idm = 0;
                var condiciones = "";
                var condiciones2 = "";
                if (idMed != "") {
                    if (idm > 0) { condiciones += " and "; }
                    idm++;
                    condiciones += "where m.IdMedico like '%" + idMed + "%'";
                }
                if (n != "")
                {
                    //n = n.Replace(" ", "");
                    //if (idm > 0) { condiciones += " and "; }
                    //idm++;
                    //condiciones += " CONCAT_WS('',Nombre,ApellidoPaterno,ApellidoMaterno) like '%" + n + "%'";
                    condiciones2 += " where a.nombre like '%" + n + "%' COLLATE Latin1_General_CI_AI ";
                }
                var sql = "select * from (select m.IdMedico, concat(m.Nombre,' ',m.ApellidoPaterno,' ',m.ApellidoMaterno)as nombre, m.RegistroVigente," +
                    " isnull((select sum(1)as c from DatosGeneralesStarStaf d where d.Estatus_ID in (1,4,5,6,7,8) and d.IdMedico = m.IdMedico),'0')as med " +
                    " from medicosCreden m  " + condiciones + ")a "+ condiciones2;
                var re = fn.EjectQJson(sql);
                var result = new { r = 1, DOC = re };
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

        public ActionResult CosnultaConvenios()
        {
            try
            {
                FuncionesGenericas FN = new FuncionesGenericas();
                var m = FN.EjectQJsonFactura("Select t1.Id_Aseguradora as Id,t1.Rfc as Rfc, t1.Nombre as Nombre from ( select Id_Aseguradora, Rfc, translate(Nombre,'ÁÉÍÓÚ','AEIOU') as Nombre, ROW_NUMBER() OVER(PARTITION BY Rfc ORDER BY Rfc) AS NumeroFila from Aseguradora ) t1 where t1.NumeroFila = 1");
                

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

        public ActionResult generaXcel(string nombre, string hospital, string folio, string idmedico, string titulos, string FechaIni, string FechaFin,
           int orden, int status, string conv, string c1, string hospitalT, int permisos)
        {
            try
            {
                var subPath = "~/Archivos/Reporte/";
                var fname = "ReporteABCdeSolicitudes" + ".xlsx";
                try
                {
                    string filePath = string.Empty;
                    string path = Server.MapPath("~/Archivos/Reporte/");

                    filePath = path + Path.GetFileName("ReporteABCdeSolicitudes" + ".xlsx");
                    System.IO.File.Delete(filePath);
                }
                catch (Exception er)
                {
                    Console.WriteLine("No existe el archivo");
                }
                System.IO.Directory.CreateDirectory(Server.MapPath(subPath));
                var RFisica = Path.Combine(Server.MapPath(subPath), fname);

                var returl = subPath.Replace("~", "..") + fname;




                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();

                var Condiciones = "";//" d.Estatus_ID in (1,4,5,6,7) ";// d.Estatus_ID in (1,4,5,6,7)  ";
                var Condiciones2 = "";
                if (folio != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.folio  like ('%" + folio + "%') ";
                }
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

                if (hospital != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Id_UnidadMed IN (" + hospital + ") ";
                }

                if (hospitalT != "0" )
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.UnidadTerminoRegistro IN (" + hospitalT + ") ";
                }

                if (nombre != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
                }
                if (status > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Estatus_ID=" + status + " ";
                }
                if (permisos > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.jerarquia_id=" + permisos + " ";
                }

                if (c1 != "")
                {
                    //if (Condiciones.Length > 0) { Condiciones += " and "; }
                    //Condiciones += "d.NumRegistro in (select c.NumRegistro from convenio c where c.NumAseguradora in (" + conv + ")) ";
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.NumRegistro in (select c.NumRegistro from convenio c where c.NumAseguradora in(" + c1 + "))";
                }

                var orderby = " order by NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = " order by a.Codigo,a.NumRegistro   ";
                    if (orden == 2) orderby = " order by a.NumRegistro ";
                    if (orden == 3) orderby = " order by  a.IdMedico ";
                    if (orden == 4) orderby = " order by a.NumRegistro ";
                    if (orden == 5) orderby = " order by a.tit ";
                    if (orden == 6) orderby = " order by a.Estatus_ID ";
                    //if (orden == 4) orderby = "order by d.FechaRegistro";
                }




                //var SelectQuery = " select * from ( select d.NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico," +
                //    "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                //    "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.Descripcion_Jerarquia,um.Codigo, " +
                //    "isnull( STUFF( " +
                //     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                //     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                //    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                //    "1,2, ''),'') as esp, " +
                //    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, d.IdMedico, " +
                //    " d.Nombre, FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaModi ,FORMAT( d.FechaModi,'yyyyMMddHHmm')as FechaOrd " +
                //    "from DatosGeneralesStarStaf as d " +
                //    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                //    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                //    "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                //    "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                //    "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID " +
                //    " ";

                var SelectQuery = " select * from ( select d.NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico," +
                  "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                  "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP,um.Codigo, " +
                  "isnull( STUFF( " +
                   "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                   " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                  "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                  "1,2, ''),'') as esp, " +
                  "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, d.IdMedico, " +
                  " d.Nombre, FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaModi ,FORMAT( d.FechaModi,'yyyyMMddHHmm')as FechaOrd, umf.NombreUnidad as NombreUnidadT " +
                    "from DatosGeneralesStarStaf as d " +
                    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                    //"inner join TipoPersona as tp on tp.TipoPersona_ID = d.TipoPersona_id " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                    "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                    "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                    "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID " +
                          "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                    " ";

                if (Condiciones.Length > 0) { SelectQuery += " where"; }
                var Query = " ep.Codigo";
                Query = SelectQuery + Condiciones + " )a " + Condiciones2 + " " + orderby;

                var items = fn.EjectQDt(Query);

                using (var target = new ExcelPackage(new System.IO.FileInfo(RFisica)))
                {
                    var ws = target.Workbook.Worksheets.Add("Hoja 1");
                    var rw = 2;
                    ExcelRange cols = ws.Cells["A:XFD"];
                    var res2 = items.Rows.Count + 1;

                    foreach (DataRow itm in items.Rows)
                    {
                        ws.SetValue(rw, 2, itm["NombreUnidad"]);
                        ws.SetValue(rw, 3, itm["NombreUnidadT"]);
                        ws.SetValue(rw, 4, itm["ValorSAP"]);
                        ws.SetValue(rw, 5, itm["estatus"]);
                        ws.SetValue(rw, 6, itm["IdMedico"]);
                        ws.SetValue(rw, 7, itm["folio"]);
                        ws.SetValue(rw, 8, itm["Medico"]);
                        ws.SetValue(rw, 9, itm["tit"]);
                        ws.SetValue(rw, 10, itm["esp"]);
                        ws.SetValue(rw, 11, itm["FechaModi"]);
           
                        rw++;
                    }


                    ws.InsertRow(rw, 1);

                    Color azulStar2 = System.Drawing.ColorTranslator.FromHtml("#C2BBBB");
                    using (var rng = ws.Cells["B" + 1 + ":L" + 1])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        rng.Style.WrapText = true;
                        rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }
                    using (var rng = ws.Cells["A" + rw + ":L" + rw])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }


                    //Write the headers and style them
                    ws.Cells["B1"].Value = "Hospital dónde se hace registro";
                    ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
                    ws.Cells["D1"].Value = "Permisos en SAP";
                    ws.Cells["E1"].Value = "Estatus";
                    ws.Cells["F1"].Value = "ID Medico";
                    ws.Cells["G1"].Value = "Núm.Solicitud";
                    ws.Cells["H1"].Value = "Medico";
                    ws.Cells["I1"].Value = "Titulos";
                    ws.Cells["J1"].Value = "Especialidades";
                    ws.Cells["K1"].Value = "Última Modificación";
                    ws.View.FreezePanes(2, 1);


                    using (var rng = ws.Cells["A1:A" + res2])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }
                    using (var rng = ws.Cells["L1:L" + res2])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }

                    //Console.WriteLine("{0:HH.mm.ss}
                    ws.Cells[1, 1, res2, 12].AutoFitColumns(30); //Autofit columns and lock and format cells...", DateTime.Now);
                    var ro = res2 + 1;

                    Console.WriteLine("{0:HH.mm.ss}\tSaving...", DateTime.Now);
                    target.Compression = CompressionLevel.BestSpeed;
                    target.Save();
                }

                var re = new { R = 1, URL = returl };
                return Json(re);

            }
            catch (Exception e)
            {
                var result = new { R = 0, e.Message };
                return Json(result);
            }
        }



        public class med
        {
            public string NumRegistro { set; get; }
            public string folio { set; get; }
            public string Medico { set; get; }
            public string FechaRegistro { set; get; }
            public string NombreUnidad { set; get; }
            public string Descripcion_Perfil { set; get; }
            public string Estatus_ID { set; get; }
            public string estatus { set; get; }
            public string Descripcion_Jerarquia { set; get; }
            public string Codigo { set; get; }
            public string esp { set; get; }
            public string tit { set; get; }
            public string IdMedico { set; get; }
            public string DocAdm { set; get; }
            public string DocLegales { set; get; }
            public string FechaModi { set; get; }
            public string FechaOrd { set; get; }
        }

    }
}