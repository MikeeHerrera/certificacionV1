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
    public class ProveedoresACertificarController : Controller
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

        public ActionResult SolicitarActualizacion(int numReg)
        {
            try
            {

                DateTime today = DateTime.Now;
                DateTime answer = today.AddDays(20);


                var c = (from a in db.DatosGeneralesStarStaf 
                         where a.NumRegistro == numReg
                         select a).FirstOrDefault();

                if (c != null)
                {
                    c.ExpiryDate = answer;
                    db.SaveChanges();
                    //Produccion
                    //string finalUrl = "https://certificacion-proveedores.starmedica.com:8095/";

                    //Calidad
                    string finalUrl = "http://200.57.156.74:8105/";

                    AlternateView mailBody = Mail_Body(finalUrl);
                    FuncionesGenericas funciones = new FuncionesGenericas();
                    List<string> who = new List<string>(1);
                    who.Add(c.Email);
                    string Result = funciones.SendMail(mailBody, who, "", "Solicitud para actualizar Documentos", "");
                    return Json(new { r = 1, Error = Result });
                }
                else
                {
                    return Json(new
                    {
                        Error = "El usuario no tiene correo registrado."
                    });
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
            string mailBody = "<!DOCTYPE html><html lang=\"en\" xmlns:o=\"urn: schemas - microsoft - com:office: office\" xmlns:v=\"urn: schemas - microsoft - com:vml\"><head> <title></title> <meta charset=\"utf - 8\" /> <meta content=\"width = device - width, initial - scale = 1.0\" name=\"viewport\" /> <!--[if mso]><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch><o:AllowPNG/></o:OfficeDocumentSettings></xml><![endif]--> <style> * { box-sizing: border-box; } body { margin: 0; padding: 0; background-color:#fff; } a[x-apple-data-detectors] { color: inherit !important; text-decoration: inherit !important; } #MessageViewBody a { color: inherit; text-decoration: none; } p { line-height: inherit } @media (max-width:520px) { .icons-inner { text-align: center; } .icons-inner td { margin: 0 auto; } .row-content { width: 100% !important; } .image_block img.big { width: auto !important; } .stack .column { width: 100%; display: block; } } </style></head><body style=\"background - color: #FFFFFF; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"nl-container\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-1\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img src=cid:logo style=\"display: block; height: auto; border: 0; width: 250px; max-width: 100%;\" width=\"250\" /></div><br> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"heading_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;text-align:center;\"> <h1 style=\"margin: 0; color: #858585; font-size: 23px; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; line-height: 120%; text-align: center; direction: ltr; font-weight: normal; letter-spacing: normal; margin-top: 0; margin-bottom: 0;\"> <strong>Estimado Proveedor de Star Médica: </strong></h1> </td> </tr> </table> <table border=\"0\" cellpadding=\"20\" cellspacing=\"0\" class=\"text_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;\" width=\"100%\"> <tr> <td> <div style=\"font-family: sans-serif\"> <div style=\"font-size: 14px; mso-line-height-alt: 28px; color: #555555; line-height: 2; font-family: Arial, Helvetica Neue, Helvetica, sans-serif;\"> <p style=\"margin: 0; font-size: 14px; letter-spacing: 01px;\">Se le solicita una actualización de la documentación proporcionada a Star Médica para su proceso de alta y certificación, misma que podrá registrar dentro de la siguiente liga:  <a href=\"" + theURL + "\" rel=\"noopener\" style=\"text-decoration: underline; color: #1b9cdc;\" target=\"_blank\">aquí.</a> </p> <br> <p style=\"margin: 0; font-size: 14px;letter-spacing: 01px;\">Agradecemos de antemano su apoyo, si tiene alguna duda favor de comunicarse al teléfono proporcionado en la firma de este correo.</p><br><p style=\"margin: 0; font-size: 14px;letter-spacing: 01px;\">Saludos</p> </div> </div> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img class=\"big\" src=cid:footerImg style=\"display: block; height: auto; border: 0; width: 500px; max-width: 100%;\" width=\"500\" /></div> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-2\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"icons_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"color:#9d9d9d;font-family:inherit;font-size:15px;padding-bottom:5px;padding-top:5px;text-align:center;\"> <table cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"text-align:center;\"> <!--[if vml]><table align=\"left\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"display:inline-block;padding-left:0px;padding-right:0px;mso-table-lspace: 0pt;mso-table-rspace: 0pt;\"><![endif]--> <!--[if !vml]><!--> <table cellpadding=\"0\" cellspacing=\"0\" class=\"icons-inner\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; display: inline-block; margin-right: -4px; padding-left: 0px; padding-right: 0px;\"> <!--<![endif]--> </table> </td> </tr> </table> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table><!-- End --></body></html>";

            //string str =@"<img src=cid:logo  id='img' alt='' width='100px' height='100px'/>";
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            AV.LinkedResources.Add(Img2);
            return AV;
        }

        public ActionResult Consulta(string nombre, string hospital, string folio)
        {
            int z = 0;
            try
            {
                var Usuario = Session["UserID"].ToString();
                List<ProveedorEspecialidad> Proveedor = (from es in db.EspecialidadesXSolicitud
                                                         join p in db.DatosGeneralesStarStaf on es.NumRegistro equals p.NumRegistro
                                                         join e in db.Especialidad on es.Especialidad_ID equals e.Especialidad_ID
                                                         where es.ProveedorSAP_ID == null || es.ProveedorSAP_ID == ""
                                                         select new ProveedorEspecialidad
                                                         {
                                                             NumReg = p.NumRegistro,
                                                             Correo = p.Email,
                                                             Especialidad = es.Especialidad_ID,
                                                             EspecialidadDescripcion = e.Descripcion,
                                                             EspecialidadMontoEsperado = "$" + e.MontoEsperado.ToString(),
                                                             MontoAnual = p.MontoAnual,
                                                             MontoEsperado = p.MontoEsperado,
                                                             NombreProveedor = string.Concat(p.Nombre, " ", p.ApellidoPaterno, " ", p.ApellidoMaterno, " ", p.RazonSocial).Trim(),
                                                             NumeroRegistro = p.NumRegistro,
                                                             UnidadMedica = p.Id_UnidadMed,
                                                             Folio = p.folio
                                                         }).ToList();

                List<ProveedorEspecialidad> Certificacion = new List<ProveedorEspecialidad>();

                foreach (var proveedor in Proveedor)
                {
                    float monto = 0f;
                    string Cadena = "";

                    //Usar monto esperado
                    if (string.IsNullOrEmpty(proveedor.MontoAnual))
                    {
                        if (!string.IsNullOrEmpty(proveedor.MontoEsperado)) { 
                            Cadena = proveedor.MontoEsperado.Replace(",", "");
                            Cadena = Cadena.Replace("$", "");
                        }
                    }

                    //usar monto anual
                    else
                    {
                        Cadena = proveedor.MontoAnual.Replace(",", "");
                        Cadena = Cadena.Replace("$", "");
                    }

                    if (Cadena != "") { 
                        monto = float.Parse(Cadena);
                    }

                    float montoEspecialidad = 0;
                    if (!string.IsNullOrEmpty(proveedor.EspecialidadMontoEsperado))
                    {
                       montoEspecialidad = float.Parse(proveedor.EspecialidadMontoEsperado.Replace("$", "").Replace(",", ""));
                    }

                    if (monto >= montoEspecialidad)
                    {
                        Certificacion.Add(proveedor);
                        z++;
                    }
                }

                //Filtrar
                if (nombre != "") {
                    Certificacion = Certificacion.Where(x => x.NombreProveedor.ToLower().Contains(nombre.ToLower())).ToList();
                }

                if (hospital != "0") {
                    Certificacion = Certificacion.Where(x => x.UnidadMedica.Equals(hospital)).ToList();
                }

                if (folio != ""){
                    Certificacion = Certificacion.Where(x => x.Folio.Contains(folio)).ToList();
                }

                var result = new { r = 1, Proveedor = Certificacion };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                return RJs;
               
            }
            catch (Exception e)
            {
                var result = new { r = 0, error = e.Message};
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                return RJs;
            }
        }

    }
}