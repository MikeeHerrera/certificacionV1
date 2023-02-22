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
    public class DocumentosProximosAVencerController : Controller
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

        public List<Notificacion> DocumentosPorVencer()
        {

            List<Notificacion> Notificaciones = new List<Notificacion>();
            try
            {
                DateTime hoy = DateTime.Today.AddHours(0).AddMinutes(0).AddSeconds(0);

                DateTime fechaLimite = DateTime.Today.AddDays(7).AddHours(23).AddMinutes(59).AddSeconds(59);

                //Tabla documentos
                var documentos = (from d in db.Documento
                                  join c in db.Catalogo_Documento on d.Catalogo_Documento_ID equals c.Catalogo_Documento_ID
                                  join p in db.DatosGeneralesStarStaf on d.NumRegistro equals p.NumRegistro
                                  where d.FinVigencia != null && d.FinVigencia <= fechaLimite && p.folio != null && c.FechaFinVig
                                  select new Notificacion
                                  {
                                      idProveedor = d.NumRegistro,
                                      Documento = c.Documento,
                                      nombreProveedor = string.Concat(p.Nombre, " ", p.ApellidoPaterno, " ", p.ApellidoMaterno, " ", p.RazonSocial).Trim(),
                                      FechaVigecia = (DateTime)d.FinVigencia,
                                      vencido = (d.FinVigencia <= hoy),
                                      Folio = p.folio,
                                      TipoProveedor = (from exp in db.EspecialidadesXSolicitud
                                                       join e in db.Especialidad on exp.Especialidad_ID equals e.Especialidad_ID
                                                       where exp.NumRegistro == d.NumRegistro
                                                       select e.Descripcion).ToList(),
                                      RFC = p.RFC,
                                      tipo = (p.TipoPersona_ID == 1) ? "Moral" : "Fisica",
                                      UnidadMedica = p.Id_UnidadMed.ToString(),
                                      Correo = (p.Email != null && p.Email != "") ? p.Email : "S/N",
                                      Catalogo_Documento_ID = d.Catalogo_Documento_ID,
                                      Documento_ID = d.Documento_ID
                                  }).ToList();

                //Tabla contratos por proveedor
                var contratos = (from d in db.ContratosXProveedor
                                 join p in db.DatosGeneralesStarStaf on d.NumRegistro equals p.NumRegistro
                                 where d.FinVigencia != null && d.FinVigencia <= fechaLimite && p.folio != null
                                 select new Notificacion
                                 {
                                     idProveedor = d.NumRegistro,
                                     Documento = string.Concat("CONTRATOS -> ", d.Concepto),
                                     nombreProveedor = string.Concat(p.Nombre, " ", p.ApellidoPaterno, " ", p.ApellidoMaterno, " ", p.RazonSocial).Trim(),
                                     FechaVigecia = (DateTime)d.FinVigencia,
                                     vencido = (d.FinVigencia <= hoy),
                                     Folio = p.folio,
                                     RFC = p.RFC,
                                     tipo = (p.TipoPersona_ID == 1) ? "Moral" : "Fisica",
                                     TipoProveedor = (from exp in db.EspecialidadesXSolicitud
                                                      join e in db.Especialidad on exp.Especialidad_ID equals e.Especialidad_ID
                                                      where exp.NumRegistro == d.NumRegistro
                                                      select e.Descripcion).ToList(),
                                     UnidadMedica = p.Id_UnidadMed.ToString(),
                                     Correo = (p.Email != null && p.Email != "") ? p.Email : "S/N",
                                     Catalogo_Documento_ID = 55,
                                     Documento_ID = d.ContratosXProveedor_ID
                                 }).ToList();

                contratos.AddRange(documentos);

                Notificaciones.AddRange(contratos);
                
                return Notificaciones;
            }

            catch (Exception e)
            {
                Notificaciones = new List<Notificacion>();
                return Notificaciones;
            }
        }

        public ActionResult SolicitarActualizacion(List<Notificacion> documentos)
        {
            try
            {

                DateTime today = DateTime.Now;
                DateTime answer = today.AddDays(20);

                int numReg = documentos[0].idProveedor;

                var c = (from a in db.DatosGeneralesStarStaf 
                         where a.NumRegistro == numReg
                         select a).FirstOrDefault();


                if (c != null)
                {
                    foreach (var documento in documentos) {
                        //Se agregar el documento

                        var d = (from x in db.DocumentoXActualizar
                                 where x.Catalogo_Documento_ID == documento.Catalogo_Documento_ID 
                                 && x.Proveedor_GUID.ToString() == c.ProveedorGUID 
                                 && x.Documento_ID == documento.Documento_ID
                                 select x).FirstOrDefault();

                        if (d == null) { 
                            DocumentoXActualizar DXA = new DocumentoXActualizar() { 
                                Catalogo_Documento_ID = documento.Catalogo_Documento_ID,
                                Documento = documento.Documento,
                                Proveedor_GUID = int.Parse(c.ProveedorGUID),
                                Documento_ID = documento.Documento_ID
                            };

                            db.DocumentoXActualizar.Add(DXA);
                        }


                        db.SaveChanges();
                    }

                    c.ExpiryDate = answer;
                    db.SaveChanges();
                    //Pruduccion
                    //string finalUrl = "https://certificacion-proveedores.starmedica.com:8095/";

                    //Calidad
                    string finalUrl = "http://200.57.156.74:8105/";

                    AlternateView mailBody = Mail_Body_Actualizar(finalUrl);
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

        private AlternateView Mail_Body_Actualizar(string theURL)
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
            string mailBody = "<!DOCTYPE html><html lang=\"en\" xmlns:o=\"urn: schemas - microsoft - com:office: office\" xmlns:v=\"urn: schemas - microsoft - com:vml\"><head> <title></title> <meta charset=\"utf - 8\" /> <meta content=\"width = device - width, initial - scale = 1.0\" name=\"viewport\" /> <!--[if mso]><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch><o:AllowPNG/></o:OfficeDocumentSettings></xml><![endif]--> <style> * { box-sizing: border-box; } body { margin: 0; padding: 0; background-color:#fff; } a[x-apple-data-detectors] { color: inherit !important; text-decoration: inherit !important; } #MessageViewBody a { color: inherit; text-decoration: none; } p { line-height: inherit } @media (max-width:520px) { .icons-inner { text-align: center; } .icons-inner td { margin: 0 auto; } .row-content { width: 100% !important; } .image_block img.big { width: auto !important; } .stack .column { width: 100%; display: block; } } </style></head><body style=\"background - color: #FFFFFF; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"nl-container\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-1\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img src=cid:logo style=\"display: block; height: auto; border: 0; width: 250px; max-width: 100%;\" width=\"250\" /></div><br> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"heading_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;text-align:center;\"> <h1 style=\"margin: 0; color: #858585; font-size: 23px; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; line-height: 120%; text-align: center; direction: ltr; font-weight: normal; letter-spacing: normal; margin-top: 0; margin-bottom: 0;\"> <strong>Enlace de Actualización</strong></h1> </td> </tr> </table> <table border=\"0\" cellpadding=\"20\" cellspacing=\"0\" class=\"text_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;\" width=\"100%\"> <tr> <td> <div style=\"font-family: sans-serif\"> <div style=\"font-size: 14px; mso-line-height-alt: 28px; color: #555555; line-height: 2; font-family: Arial, Helvetica Neue, Helvetica, sans-serif;\"> <p style=\"margin: 0; font-size: 14px; letter-spacing: 01px;\">Para para actualizar sus documentos haga clic <a href=\"" + theURL + "\" rel=\"noopener\" style=\"text-decoration: underline; color: #1b9cdc;\" target=\"_blank\">aquí.</a> </p> </div> </div> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img class=\"big\" src=cid:footerImg style=\"display: block; height: auto; border: 0; width: 500px; max-width: 100%;\" width=\"500\" /></div> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-2\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"icons_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"color:#9d9d9d;font-family:inherit;font-size:15px;padding-bottom:5px;padding-top:5px;text-align:center;\"> <table cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"text-align:center;\"> <!--[if vml]><table align=\"left\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"display:inline-block;padding-left:0px;padding-right:0px;mso-table-lspace: 0pt;mso-table-rspace: 0pt;\"><![endif]--> <!--[if !vml]><!--> <table cellpadding=\"0\" cellspacing=\"0\" class=\"icons-inner\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; display: inline-block; margin-right: -4px; padding-left: 0px; padding-right: 0px;\"> <!--<![endif]--> </table> </td> </tr> </table> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table><!-- End --></body></html>";

            //string str =@"<img src=cid:logo  id='img' alt='' width='100px' height='100px'/>";
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            AV.LinkedResources.Add(Img2);
            return AV;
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

        public ActionResult Consulta(string nombre, string hospital, string folio, string estatus)
        {
            try
            {
                var Usuario = Session["UserID"].ToString();
                List<Notificacion> Notificaciones = DocumentosPorVencer();

                //Filtrar
                if (nombre != "") {
                    Notificaciones = Notificaciones.Where(x => x.nombreProveedor.ToLower().Contains(nombre.ToLower())).ToList();
                }

                if (hospital != "0") {
                    Notificaciones = Notificaciones.Where(x => x.UnidadMedica.Contains(hospital)).ToList();
                }

                if (folio != ""){
                    Notificaciones = Notificaciones.Where(x => x.Folio.Contains(folio)).ToList();
                }

                if (estatus != "0"){
                    if (estatus == "1") {
                        Notificaciones = Notificaciones.Where(x => x.vencido).ToList();
                    }
                    else {
                        Notificaciones = Notificaciones.Where(x => !x.vencido).ToList();
                    }
                }


                var result = new { r = 1, Notificaciones = Notificaciones };
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                return RJs;
               
            }
            catch (Exception e)
            {
                var result = new { r = 0,error = e.Message};
                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                return RJs;
            }
        }

        public string TipoProveedor(int numRegistro)
        {

            List<string> tipoProv = (from exp in db.EspecialidadesXSolicitud
                                     join e in db.Especialidad on exp.Especialidad_ID equals e.Especialidad_ID
                                     where exp.NumRegistro == numRegistro
                                     select e.Descripcion).ToList();

            return string.Join(", ", tipoProv);
        }
    }
}