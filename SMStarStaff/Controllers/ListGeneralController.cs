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
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net.Mime;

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

            var CR = (from cr in db.Catalogo_Ramos select cr);
            ViewBag.CR = CR;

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

            var CR = (from cr in db.Catalogo_Ramos select cr);
            ViewBag.CR = CR;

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

        public ActionResult Enviar(int id)
        {
            try
            {
                DateTime today = DateTime.Now;
                DateTime answer = today.AddDays(20);

                var c = (from a in db.DatosGeneralesStarStaf where a.ProveedorGUID == id.ToString() select a).FirstOrDefault();
                if (c != null)
                {
                    c.ExpiryDate = answer;
                    db.SaveChanges();
                    //Pruduccion
                    //string finalUrl = "https://certificacion-proveedores.starmedica.com:8095/Register/RegisterNew/?b=" + c.ProveedorGUID.ToString();

                    //Calidad
                    string finalUrl = "http://200.57.156.74:8105/Register/RegisterNew/?b=" + c.ProveedorGUID.ToString();
                    AlternateView mailBody = Mail_Body(finalUrl);
                    FuncionesGenericas funciones = new FuncionesGenericas();
                    List<string> who = new List<string>(1);
                    who.Add(c.Email);
                    string Result = funciones.SendMail(mailBody, who, "", "Enlace de Registro Star Médica", "");
                    return Json(new { r = 1, Error = Result });
                }
                else
                {
                    return Json(new
                    {
                        Error = "El usuario no tiene correo registrado."
                    });
                }

                //string query = "";
                //int VerifyID = 0;
                //string VerifyIDString = "";
                //SqlConnection con1 = new SqlConnection(@"Data Source = localhost\MSSQLSERVER01; Initial Catalog =Gestion_Proveedores; Integrated Security = True");

                //con1.Open();

                //query = "select * from VerificarRegistro WHERE UserID=" + id;
                //SqlCommand cmd3 = new SqlCommand(query, con1);
                //SqlDataReader dr2;
                //dr2 = cmd3.ExecuteReader(CommandBehavior.SingleResult);
                //if (dr2.HasRows)
                //{
                //    con1.Close();
                //    con1.Open();
                //    query = "DELETE FROM VerificarRegistro WHERE UserID=" + id;
                //    SqlCommand cmd4 = new SqlCommand(query, con1);
                //    cmd4.ExecuteNonQuery();
                //    con1.Close();
                //}
                //else
                //{
                //    con1.Close();
                //}
                //con1.Open();
                //query = "INSERT INTO VerificarRegistro VALUES ('" + today.ToString("yyyy-MM-dd HH:mm:ss") + "','" + answer.ToString("yyyy-MM-dd HH:mm:ss") + "'," + id.ToString() + ")";
                //SqlCommand cmd = new SqlCommand(query, con1);
                //cmd.ExecuteNonQuery();
                //con1.Close();

                //con1.Open();
                //query = "select * from VerificarRegistro WHERE UserID=" + id;
                //SqlCommand cmd2 = new SqlCommand(query, con1);
                //SqlDataReader dr;
                //dr = cmd2.ExecuteReader(CommandBehavior.SingleResult);
                //while (dr.Read())
                //{
                //    VerifyID = dr.GetInt32(0); //The 0 stands for "the 0'th column", so the first column of the result.
                //}

                //con1.Close();



                //VerifyIDString = VerifyID.ToString();

                //var c = (from a in db.DatosGeneralesStarStaf where a.ProveedorGUID == id.ToString() select a).FirstOrDefault();
                //if (c != null)
                //{
                //    string finalUrl = "http://localhost:50734/Register/RegisterNew/?a=" + VerifyIDString + "&b=" + id.ToString();
                //    AlternateView mailBody = Mail_Body(finalUrl);
                //    FuncionesGenericas funciones = new FuncionesGenericas();
                //    List<string> who = new List<string>(1);
                //    who.Add(c.Email);
                //    funciones.SendMail(mailBody, who, "", "Enlace de Registro Star Médica", "");
                //    return Json(new { r = 1, Error = "" });
                //}
                //else
                //{
                //    return Json(new
                //    {
                //        Error = "El usuario no tiene correo registrado."
                //    });
                //}

            }
            catch (Exception e)
            {
                return Json(new
                {
                    Error = e.Message
                });
            }
        }

        private AlternateView Mail_Body(string theURL)
        {
            string path = "";
            try
            {
                path = Server.MapPath("~/Images/logo.jpg");
            }
            catch (Exception e)
            {

            }
            LinkedResource Img = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
            Img.ContentId = "logo";
            string path2 = Server.MapPath("~/Images/Footer.jpg");
            LinkedResource Img2 = new LinkedResource(path2, MediaTypeNames.Image.Jpeg);
            Img2.ContentId = "footerImg";
            string mailBody = "<!DOCTYPE html><html lang=\"en\" xmlns:o=\"urn: schemas - microsoft - com:office: office\" xmlns:v=\"urn: schemas - microsoft - com:vml\"><head> <title></title> <meta charset=\"utf - 8\" /> <meta content=\"width = device - width, initial - scale = 1.0\" name=\"viewport\" /> <!--[if mso]><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch><o:AllowPNG/></o:OfficeDocumentSettings></xml><![endif]--> <style> * { box-sizing: border-box; } body { margin: 0; padding: 0; background-color:#fff; } a[x-apple-data-detectors] { color: inherit !important; text-decoration: inherit !important; } #MessageViewBody a { color: inherit; text-decoration: none; } p { line-height: inherit } @media (max-width:520px) { .icons-inner { text-align: center; } .icons-inner td { margin: 0 auto; } .row-content { width: 100% !important; } .image_block img.big { width: auto !important; } .stack .column { width: 100%; display: block; } } </style></head><body style=\"background - color: #FFFFFF; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"nl-container\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-1\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img src=cid:logo style=\"display: block; height: auto; border: 0; width: 250px; max-width: 100%;\" width=\"250\" /></div><br> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"heading_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;text-align:center;\"> <h1 style=\"margin: 0; color: #858585; font-size: 23px; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; line-height: 120%; text-align: center; direction: ltr; font-weight: normal; letter-spacing: normal; margin-top: 0; margin-bottom: 0;\"> <strong>Enlace de Registro</strong></h1> </td> </tr> </table> <table border=\"0\" cellpadding=\"20\" cellspacing=\"0\" class=\"text_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;\" width=\"100%\"> <tr> <td> <div style=\"font-family: sans-serif\"> <div style=\"font-size: 14px; mso-line-height-alt: 28px; color: #555555; line-height: 2; font-family: Arial, Helvetica Neue, Helvetica, sans-serif;\"> <p style=\"margin: 0; font-size: 14px; letter-spacing: 01px;\">Para registrarse como proveedor haga clic <a href=\"" + theURL + "\" rel=\"noopener\" style=\"text-decoration: underline; color: #1b9cdc;\" target=\"_blank\">aquí.</a> </p> </div> </div> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img class=\"big\" src=cid:footerImg style=\"display: block; height: auto; border: 0; width: 500px; max-width: 100%;\" width=\"500\" /></div> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-2\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"icons_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"color:#9d9d9d;font-family:inherit;font-size:15px;padding-bottom:5px;padding-top:5px;text-align:center;\"> <table cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"text-align:center;\"> <!--[if vml]><table align=\"left\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"display:inline-block;padding-left:0px;padding-right:0px;mso-table-lspace: 0pt;mso-table-rspace: 0pt;\"><![endif]--> <!--[if !vml]><!--> <table cellpadding=\"0\" cellspacing=\"0\" class=\"icons-inner\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; display: inline-block; margin-right: -4px; padding-left: 0px; padding-right: 0px;\"> <!--<![endif]--> </table> </td> </tr> </table> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table><!-- End --></body></html>";

            //string str =@"<img src=cid:logo  id='img' alt='' width='100px' height='100px'/>";
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            AV.LinkedResources.Add(Img2);
            return AV;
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
                    Condiciones += " or d.NombreComercial+' '+d.RazonSocial LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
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



                /*Se quito nombre comercial*/
                var SelectQuery = " select * from ( select d.NumRegistro,folio, d.CorreoAbierto, d.ProveedorGUID, CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno,' ', d.RazonSocial) as Medico," +
                    "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                    "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP,um.Codigo, " +
                    "isnull( STUFF( " +
                     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp, " +
                    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, d.IdMedico, " +
                    " d.Nombre,  FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaModi ,FORMAT( d.FechaModi,'yyyyMMddHHmm')as FechaOrd, umf.NombreUnidad as NombreUnidadT, d.RFC, TiP.Descripcion " +
                    "from DatosGeneralesStarStaf as d " +
                    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                    //"inner join TipoPersona as tp on tp.TipoPersona_ID = d.TipoPersona_id " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                    "inner join TipoPersona as TiP on TiP.TipoPersona_ID = d.TipoPersona_id " +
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
                    //RJs.MaxJsonLength = 2147483644;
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
                var sql = "select c.Documento, d.completo, c.TipoDocumento_ID from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =" + id+" ";

                var ad1 = fn.EjectQJson(sql);

                sql = "select TipoPersona_id, Tipo_Distribuidor, Estatus_ID from DatosGeneralesStarStaf where NumRegistro = " + id;
                var per = fn.EjectQJson(sql);

                var tipoProv = from especialidades in db.EspecialidadesXSolicitud
                               where especialidades.NumRegistro == id
                               join especial in db.Especialidad on especialidades.Especialidad_ID equals especial.Especialidad_ID
                               select new { especialidades, especial };
                bool medic = false;

                if(tipoProv.Where(r=> r.especial.Descripcion == "Materiales y Medicamentos").Any())
                {
                    medic = true;
                }
                //sacamos el numero de documentos legales faltantes
                /*  se comento para crtificacion de proveedores por q esto ya no existe
                 *  var ad2 = (from ad in db.Documento
                              join dc in db.Catalogo_Documento
                              on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                              where ad.NumRegistro == id
                              && dc.TipoDocumento_ID == 1
                              select new {
                                  NombreDocumento = dc.Documento +" "+ ad.NombreDocumento,
                                  ad.completo
                              }).ToList();*/
                var ad2 = "";
                //return Json(new { Adm = ad1, Leg = ad2});
                var result = new { Adm = ad1, Leg = ad2, R=1, persona=per, Medic = medic};

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e) {
                return Json(new {R=0, Error = e.Message + "--ERROR JAi--" });
            }
        }

        public ActionResult ConsultaPreregistro(int numReg) {
            try
            {
                DatosGeneralesStarStaf usuario = db.DatosGeneralesStarStaf.Find(numReg);

                var result = new { r = 1, Usuario = usuario };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Preregistro(int tipo, string nombre, string apa, string ama, string nombreComercial, string razonSocial,
                                        string rfc, string email, int estatus, string giro_empre, string monto_esperado, int numReg = 0) {
            try {

                //Nuevo registro
                if (numReg == 0) 
                {
                    var ProveedorGUIDG = GenerateRandomNumber(); 
                    DatosGeneralesStarStaf pre = new DatosGeneralesStarStaf()
                    {
                        TipoPersona_ID = tipo,
                        Nombre = nombre,
                        ApellidoPaterno = apa,
                        ApellidoMaterno = ama,

                        NombreComercial = nombreComercial,
                        RazonSocial = razonSocial,

                        RFC = rfc,
                        Email = email,

                        FechaRegistro = DateTime.Now,
                        FechaModi = DateTime.Now,

                        ProveedorGUID = ProveedorGUIDG,

                        //Estatus para preregistro = 15
                        Estatus_ID = estatus,

                        //Datos de relleno para que no erre el registro
                        FechaNacimiento = DateTime.Today,
                        PermisosEnHospital = 0,
                        Jerarquia_ID = 1,
                        Id_UnidadMed = (from p in db.UnidadesMedicas select p.Id_UnidadMed).FirstOrDefault(),
                        UnidadTerminoRegistro = (from p in db.UnidadesMedicas select p.Id_UnidadMed).FirstOrDefault(),
                        Perfil_ID = (from p in db.Perfiles select p.Perfil_ID).FirstOrDefault(),
                        CredencialGenerada = 0,
                        EnvioDatos = 1,
                        GiroEmpresa = giro_empre,
                        MontoEsperado = monto_esperado,

                        //ID para mexico en la base de datos
                        Pais_ID = 146,
                        Antiguedad = DateTime.Today,
                        DiasCheck = false,
                        Tipo_Distribuidor = 0,
                        
                    };

                    

                    db.DatosGeneralesStarStaf.Add(pre);
                    db.SaveChanges();

                    return Enviar(Convert.ToInt32(ProveedorGUIDG));
                    //Enviar(Parse.int(ProveedorGUIDG));
                }

                else //Se actualiza
                {
                    DatosGeneralesStarStaf pre = db.DatosGeneralesStarStaf.Find(numReg);
                    pre.TipoPersona_ID = tipo;
                    pre.Nombre = nombre;
                    pre.ApellidoPaterno = apa;
                    pre.ApellidoMaterno = ama;
                    pre.MontoEsperado = monto_esperado;
                    pre.GiroEmpresa = giro_empre;
                    pre.NombreComercial = nombreComercial;
                    pre.RazonSocial = razonSocial;

                    pre.RFC = rfc;
                    pre.Email = email;
                }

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
        public string GenerateRandomNumber()
        {
            int number = 0;
            bool repetido = false; 
            Random random = new Random();
            number = random.Next(1, 2147483640);
            var ids = (from guid in db.DatosGeneralesStarStaf select guid.ProveedorGUID).ToList();
            foreach (var id in ids) {
                if (id != null)
                {
                    if (id.Equals(number.ToString()))
                    {
                        repetido = true;
                        break;
                    }
                }
            }
            if (repetido) {
                return GenerateRandomNumber();
            }
            else {
                return number.ToString();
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

                    /*Se quito d.nombreComercial*/
                    SelectQuery = " select * from ( select d.NumRegistro,folio ,LTRIM(CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno,' ', d.RazonSocial)) as Medico," +
                    "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                    "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP,um.Codigo, " +
                    "isnull( STUFF( " +
                     "   (SELECT ', ' + e.Descripcion from Especialidad as e " +
                     " inner join EspecialidadesXSolicitud as es on e.Especialidad_ID = es.Especialidad_ID " +
                    "  where es.NumRegistro = d.NumRegistro  FOR XML PATH('')), " +
                    "1,2, ''),'') as esp, " +
                    "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit, d.IdMedico, " +
                    " d.Nombre,  FORMAT( d.FechaModi,'dd/MM/yyyy')as FechaModi ,FORMAT( d.FechaModi,'yyyyMMddHHmm')as FechaOrd, umf.NombreUnidad as NombreUnidadT, d.RFC, TiP.Descripcion " +
                    "from DatosGeneralesStarStaf as d " +
                    "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                    //"inner join TipoPersona as tp on tp.TipoPersona_ID = d.TipoPersona_id " +
                    "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                    "inner join TipoPersona as TiP on TiP.TipoPersona_ID = d.TipoPersona_id " +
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
                        //ws.SetValue(rw, 2, itm["NombreUnidad"]);
                        //ws.SetValue(rw, 3, itm["NombreUnidadT"]);
                        //ws.SetValue(rw, 4, itm["ValorSAP"]);
                        ws.SetValue(rw, 2, itm["estatus"]);
                        ws.SetValue(rw, 3, itm["IdMedico"]);
                        ws.SetValue(rw, 4, itm["folio"]);
                        ws.SetValue(rw, 5, itm["RFC"]);
                        ws.SetValue(rw, 6, itm["Descripcion"]);
                        ws.SetValue(rw, 7, itm["Medico"]);
                        //ws.SetValue(rw, 9, itm["tit"]);
                        ws.SetValue(rw, 8, itm["esp"]);
                        ws.SetValue(rw, 9, itm["FechaModi"]);
           
                        rw++;
                    }


                    ws.InsertRow(rw, 1);

                    Color azulStar2 = System.Drawing.ColorTranslator.FromHtml("#32568F");
                    using (var rng = ws.Cells["B" + 1 + ":J" + 1])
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
                    using (var rng = ws.Cells["A" + rw + ":J" + rw])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }


                    //Write the headers and style them
                    //ws.Cells["B1"].Value = "Centro dónde se hace registro";
                    //ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
                    //ws.Cells["D1"].Value = "Permisos en SAP";
                    ws.Cells["B1"].Value = "Estatus";
                    ws.Cells["C1"].Value = "ID Proveedor";
                    ws.Cells["D1"].Value = "Núm.Solicitud";
                    ws.Cells["E1"].Value = "RFC";
                    ws.Cells["F1"].Value = "Tipo de persona";
                    ws.Cells["G1"].Value = "Proveedor";
                    //ws.Cells["I1"].Value = "Titulos";
                    ws.Cells["H1"].Value = "Tipo de proveedor";
                    ws.Cells["I1"].Value = "Última Modificación";
                    ws.View.FreezePanes(2, 1);


                    using (var rng = ws.Cells["A1:A" + res2])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }
                    using (var rng = ws.Cells["J1:J" + res2])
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


        public class EnviarResult
        {
            public Data Data { get; set; }
        }
        public class Data
        {
            public string Error { get; set; }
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