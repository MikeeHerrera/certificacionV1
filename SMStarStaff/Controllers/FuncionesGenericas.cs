using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web.Mvc;
using System.Data.Entity;
using iTextSharp.text.pdf;
using System.Web;
using iTextSharp.text;
using SMStarStaff.Controllers.Mergepdf;
using Newtonsoft.Json;
using System.Net;
using System.Net.Mime;

namespace SMStarStaff.Controllers
{
    public class FuncionesGenericas : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public System.Data.DataTable EjectQDt(string Query)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = Query;
                da.SelectCommand = cmd;
                System.Data.DataTable TablaDatos = new System.Data.DataTable();
                conn.Open();
                da.Fill(TablaDatos);
                conn.Close();
                return TablaDatos;
            }
            catch (Exception e)
            {
                DataTable dt = new DataTable();
                return dt;
            }

        }

        public string EjectQJsonFactura(string Query)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FacturaConnection"].ConnectionString);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = Query;
                da.SelectCommand = cmd;
                System.Data.DataTable TablaDatos = new System.Data.DataTable();
                conn.Open();
                da.Fill(TablaDatos);
                conn.Close();
                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
                Dictionary<string, object> row;
                foreach (DataRow dr in TablaDatos.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in TablaDatos.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
                return serializer.Serialize(rows);
            }
            catch (Exception e)
            {
                return "";
            }

        }
        public System.Data.DataTable EjectQDtFactura(string Query)
        {
            try
            {

                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["FacturaConnection"].ConnectionString);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = Query;
                da.SelectCommand = cmd;
                System.Data.DataTable TablaDatos = new System.Data.DataTable();
                conn.Open();
                da.Fill(TablaDatos);
                conn.Close();
                return TablaDatos;
            }
            catch (Exception e)
            {
                DataTable dt = new DataTable();
                return dt;
            }

        }

        public string registrobit(Object ob, ApplicationDbContext db2)
        {
            try
            {
                var campos = "Detalle: ";
                var dbEntityEntry = db2.Entry(ob);
                foreach (var property in dbEntityEntry.CurrentValues.PropertyNames)
                {
                    //  var original = dbEntityEntry.OriginalValues.GetValue<object>(property);
                    var current = dbEntityEntry.CurrentValues.GetValue<object>(property);
                    if (current != null)// && !original.Equals(current))
                    {
                        if (current.ToString() == "True") current = "Si";
                        if (current.ToString() == "False") current = "No";
                        campos = campos + property + ":" + current + ", ";
                    }

                }
                return campos;
            }
            catch (Exception e)
            {
                return "Regsitro modificado";
            }
        }

        public bool Bitacora(int Operacion, int Registro, string User, Object ob, ApplicationDbContext db2)
        {
            try
            {
                var descOP = "";
                switch (Operacion) {
                    case 1:
                        descOP = "Alta ";
                        break;
                    case 2:
                        descOP = "Baja ";
                        break;
                    case 3:
                        descOP = "Modificacion ";
                        break;
                }

                string Desc = registrobit(ob, db2);

                Bitacora bit = new Bitacora();
                bit.Descripcion = descOP + " " + Desc;
                bit.UserID = User;
                bit.Registro = Registro;
                bit.FechaAlta = DateTime.Now;
                bit.Active = true;

                db.Bitacora.Add(bit);
                db.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public string EjectQJson(string Query)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = Query;
                da.SelectCommand = cmd;
                System.Data.DataTable TablaDatos = new System.Data.DataTable();
                conn.Open();
                da.Fill(TablaDatos);
                conn.Close();
                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
                Dictionary<string, object> row;
                foreach (DataRow dr in TablaDatos.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in TablaDatos.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
                return serializer.Serialize(rows);
            }
            catch (Exception e)
            {
                return "";
            }

        }

        public string GeneraCuerpoMail(int status, int solicitud) {
            var cuerpo = "";

            var sol = db.DatosGeneralesStarStaf.Find(solicitud);
            var esp = (from x in db.EspecialidadesXSolicitud where x.NumRegistro == solicitud select x).ToList();
            var mensaje = db.MensajesCorreos.Where(x => x.Estatus_ID == status).Select(x => x.Mensaje).FirstOrDefault();
            //if (status == 5 || status == 7) {
            //    cuerpo = "<br>La solicitud ha sido rechazada :<br><br>";
            //}
            //else {
            cuerpo = "<br>" + mensaje + "<br><br>";

            // }
            string rfc = (from r in db.Documento where r.Catalogo_Documento_ID == 11 && r.NumRegistro == solicitud select (r.NombreDocumento != null ? r.NombreDocumento : "")).FirstOrDefault();
            string curp = (from r in db.Documento where r.Catalogo_Documento_ID == 12 && r.NumRegistro == solicitud select (r.NombreDocumento != null ? r.NombreDocumento : "")).FirstOrDefault();
            cuerpo = cuerpo + "<table style='width:90%;border: 1px solid #ddd;'> " +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Solicitud</th><td style='border: 1px solid #ddd'>" + sol.folio + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>CeSa</th><td style='border: 1px solid #ddd'>" + sol.UnidadesMedicas.NombreUnidad + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Nombre</th><td style='border: 1px solid #ddd'>" + sol.Nombre + " " + sol.ApellidoPaterno + " " + sol.ApellidoMaterno + "</td> </tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>RFC</th><td style='border: 1px solid #ddd'>" + (rfc != null ? rfc.ToUpper() : "") + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>CURP</th><td style='border: 1px solid #ddd'>" + (curp != null ? curp.ToUpper() : "") + " </td></tr>" +
            "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Especialidades</th><td style='border: 1px solid #ddd'><ul>";

            foreach (var item in esp) {
                cuerpo = cuerpo + "<li>" + item.Especialidad.Descripcion + "</li>";
            }
            if (status == 5 || status == 7)
            {
                cuerpo = cuerpo + "</ul></td></table> <br><br> Haga click  en el siguiente link para consultar:<br><br>"; }
            else {
                cuerpo = cuerpo + "</ul></td></table> <br><br> Haga click  en el siguiente link para autorizar:<br><br>";
            }
            cuerpo = cuerpo + "<a href='https://credencializacion.starmedica.com:8097/'> https://credencializacion.starmedica.com:8097/</a>";

            return cuerpo;

        }

        public List<string> GetCorreos(int solicitud) {
            var correos = new List<string>();
            var sol = db.DatosGeneralesStarStaf.Find(solicitud);


            var Confcorreos = ((from c in db.ConfiguracionCorreos
                                where c.Estatus_ID == sol.Estatus_ID && c.Activo == 1 && c.Id_UnidadMedica == sol.Id_UnidadMed
                                //db.UsuarioxUmedica.Where(z => z.Id_UnidadMedica == sol.Id_UnidadMed).Select(z => z.UserID).ToList().Contains(c.UserID)
                                select c.IdApplicationUser.Email).ToList());
            correos = Confcorreos;

            return correos;

        }


        public void SendMail(string Mensaje, List<string> MailTo, string cc, string Titulo, string Adjunto)
        {
            try
            {

                DateTime localDate = DateTime.Now;
                using (var client = new SmtpClient())
                using (var mail = new System.Net.Mail.MailMessage())
                {
                    foreach (var m in MailTo)
                    {
                        mail.To.Add(m);
                    }
                    mail.Subject = Titulo;
                    mail.Body = Mensaje;
                    mail.IsBodyHtml = true;
                    if (Adjunto != "")
                    {
                        System.Net.Mail.Attachment attachment;
                        attachment = new System.Net.Mail.Attachment(Adjunto);
                        mail.Attachments.Add(attachment);
                    }

                    try
                    {
                        client.Send(mail);
                        mail.Dispose();
                    }
                    catch (IOException e)
                    {


                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine("error al enviar correo");
            }

        }
        public string SendMail(AlternateView Mensaje, List<string> MailTo, string cc, string Titulo, string Adjunto)
        {
            string server = "email-smtp.us-east-2.amazonaws.com";
            string correoEmisor = "certificacion-proveedores@starmedica.com";
            //Puerto testing
            int puerto = 587;

            //Puerto server
            //int puerto = 25;
            string correoDestinatario = MailTo[0];
            string contrasena = "BDQm0rM/u4JsI5S5BiCX1vmS0tA8/9/O6lDYFFMSpLAm";
            string username = "AKIAX3OVMROA2LTCJWMK";

            MailMessage mail = new MailMessage
            {
                From = new System.Net.Mail.MailAddress(correoEmisor)

            };
            

            mail.To.Add(correoDestinatario);
            mail.Subject = Titulo;
            mail.Priority = System.Net.Mail.MailPriority.High;
            mail.AlternateViews.Add(Mensaje);
            //mail.Body = Mensaje;
            mail.IsBodyHtml = true;

            try
            {
               

                var servidor = new System.Net.Mail.SmtpClient();
                servidor.Timeout = 15000;
                servidor.Host = server;
                servidor.Port = puerto;
                servidor.EnableSsl = true;
                servidor.Credentials = new System.Net.NetworkCredential(username, contrasena);
                servidor.Send(mail);
                return "Correcto";
            }
            catch (Exception ex)
            {
                var a = ex.Message;
                return a;
                Console.WriteLine(a);
            }

        }

        public void btnGeneratePDFFile(int IdSol, string p, string pi)
        {
            try
            {

                //Primero busca si el nombre del documento existe, de ser el caso, lo borra
                if (System.IO.File.Exists(p))
                {
                    //  System.IO.File.Delete(fnameFinal);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    FileInfo f = new FileInfo(p);
                    f.Delete();
                }
                //Create document  
                Document doc = new Document();
                //Create PDF Table  
                PdfPTable tableLayout = new PdfPTable(4);
                //Create a PDF file in specific path  
                PdfWriter.GetInstance(doc, new FileStream(p, FileMode.Create));
                //Open the PDF document  
                doc.Open();
                //Add Content to PDF  

                //datosgenerales busca la solicitud mandada
                var datosG = db.DatosGeneralesStarStaf.Find(IdSol);


                ////busca la imagen del logo
                //string imagePath = "~/Images/logo-small.png";
                ////string imagePath =pi+ "\\logo-small.png";

                //iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagePath);
                //img.Alignment = Element.ALIGN_LEFT;
                //img.ScaleToFit(180f, 250f);
                ////añadir la imagen al documento
                //doc.Add(img);
                //configura los headers de la tabla
                float[] headers = { 20, 20, 30, 30 }; //Header Widths  
                tableLayout.SetWidths(headers); //Set the pdf headers  

                tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
                                                   //Add Title to the PDF file at the top  
                                                   //header de la tabla
                tableLayout.AddCell(new PdfPCell(new Phrase("Credencialización de Médicos  ", new Font(Font.FontFamily.COURIER, 15, 1, BaseColor.BLACK)))
                {
                    Colspan = 4,
                    Border = 0,
                    PaddingBottom = 20,
                    HorizontalAlignment = Element.ALIGN_CENTER
                });

                tableLayout.AddCell(new PdfPCell(new Phrase("Expediente Médico  ", new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                {
                    Colspan = 4,
                    Border = 1,
                    BorderColorLeft = BaseColor.WHITE,
                    BorderColorRight = BaseColor.WHITE,
                    BorderColorTop = BaseColor.WHITE,
                    BorderColorBottom = BaseColor.BLACK,
                    PaddingBottom = 5,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });
                //Add header  
                AddCellToHeader(tableLayout, "Id Médico");
                AddCellToBody(tableLayout, datosG.IdMedico);
                AddCellToHeader(tableLayout, "No. Solicitud");
                AddCellToBody(tableLayout, datosG.folio);
                //Add body  
                AddCellToHeader(tableLayout, "Hospital de registro");
                AddCellToBody(tableLayout, datosG.UnidadesMedicas.NombreUnidad);
                AddCellToHeader(tableLayout, "Fecha solicitud");
                AddCellToBody(tableLayout, datosG.FechaRegistro.ToShortDateString());
                AddCellToHeader(tableLayout, "Nombre completo");
                AddCellToBody(tableLayout, datosG.Nombre + " " + datosG.ApellidoPaterno + " " + datosG.ApellidoMaterno);
                AddCellToHeader(tableLayout, "Fecha de Nacimiento");
                AddCellToBody(tableLayout, datosG.FechaNacimiento.ToShortDateString());
                AddCellToHeader(tableLayout, "Sexo");
                AddCellToBody(tableLayout, (datosG.Sexo == "H" ? "Masculino" : "Femenino"));
                AddCellToHeader(tableLayout, "Nacionalidad");
                AddCellToBody(tableLayout, datosG.Nacionalidad);

                doc.Add(tableLayout);

                tableLayout.Rows.RemoveRange(0, tableLayout.Rows.Count);
                tableLayout = new PdfPTable(4);

                tableLayout.SetWidths(headers);
                tableLayout.WidthPercentage = 100;
                tableLayout.AddCell(new PdfPCell(new Phrase("Dirección  ", new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                {
                    Colspan = 4,
                    Border = 1,
                    BorderColorLeft = BaseColor.WHITE,
                    BorderColorRight = BaseColor.WHITE,
                    BorderColorTop = BaseColor.WHITE,
                    BorderColorBottom = BaseColor.BLACK,
                    PaddingBottom = 5,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                AddCellToHeader(tableLayout, "Dirección");
                AddCellToBody(tableLayout, datosG.Direccion);
                AddCellToHeader(tableLayout, "Colonia");
                AddCellToBody(tableLayout, datosG.Colonia);
                AddCellToHeader(tableLayout, "Estado");
                AddCellToBody(tableLayout, (datosG.Estado != null ? datosG.Estado.Descripcion : ""));
                AddCellToHeader(tableLayout, "C.P.");
                AddCellToBody(tableLayout, datosG.CodigoPostal);
                AddCellToHeader(tableLayout, "Municipio");
                AddCellToBody(tableLayout, (datosG.Municipio != null ? datosG.Municipio.Descripcion : ""));
                AddCellToHeader(tableLayout, "Teléfono");
                AddCellToBody(tableLayout, datosG.TelCasa);
                AddCellToHeader(tableLayout, "Celular:");
                AddCellToBody(tableLayout, datosG.TelCelular);
                AddCellToHeader(tableLayout, "Consultorio");
                AddCellToBody(tableLayout, datosG.TelConsultorio1);
                AddCellToHeader(tableLayout, "Email");
                AddCellToBody(tableLayout, datosG.Email);

                doc.Add(tableLayout);

                tableLayout.Rows.RemoveRange(0, tableLayout.Rows.Count);
                tableLayout = new PdfPTable(4);

                tableLayout.SetWidths(headers);
                tableLayout.WidthPercentage = 100;
                tableLayout.AddCell(new PdfPCell(new Phrase("Control  ", new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                {
                    Colspan = 4,
                    Border = 1,
                    BorderColorLeft = BaseColor.WHITE,
                    BorderColorRight = BaseColor.WHITE,
                    BorderColorTop = BaseColor.WHITE,
                    BorderColorBottom = BaseColor.BLACK,
                    PaddingBottom = 5,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                AddCellToHeader(tableLayout, "Jerarquia");
                AddCellToBody(tableLayout, datosG.Jerarquia.Descripcion_Jerarquia);
                AddCellToHeader(tableLayout, "Perfil");
                AddCellToBody(tableLayout, datosG.Colonia);


                doc.Add(tableLayout);

                tableLayout.Rows.RemoveRange(0, tableLayout.Rows.Count);
                tableLayout = new PdfPTable(1);
                tableLayout.WidthPercentage = 100;
                AddCellToHeader(tableLayout, "Especialidades ");

                var esp = db.EspecialidadesXSolicitud.Where(x => x.NumRegistro == IdSol).Select(x => x.Especialidad.Descripcion).ToList();
                foreach (var item in esp)
                {
                    AddCellToBody(tableLayout, item);
                }

                AddCellToHeader(tableLayout, "Convenios");
                var conv = db.Convenio.Where(x => x.NumRegistro == IdSol).Select(x => x.Nombre).ToList();
                foreach (var item in conv)
                {
                    AddCellToBody(tableLayout, item);
                }

                AddCellToHeader(tableLayout, "Comentarios");
                AddCellToBody(tableLayout, datosG.Comentarios);

                tableLayout.AddCell(new PdfPCell(new Phrase("Comentarios en cambio de estatus.", new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                {
                    Colspan = 4,
                    Border = 1,
                    BorderColorLeft = BaseColor.WHITE,
                    BorderColorRight = BaseColor.WHITE,
                    BorderColorTop = BaseColor.WHITE,
                    BorderColorBottom = BaseColor.BLACK,
                    PaddingBottom = 5,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                var Bit = db.Bitcomentarios.Where(x => x.NumRegsitro == datosG.NumRegistro).Select(x => x).ToList();
                AddCellToHeader(tableLayout, "Historial de comentarios");

                foreach (var item in Bit)
                {
                    AddCellToBody(tableLayout, item.Fecha + " / " + db.Estatus.Where(x => x.Estatus_ID == item.status).Select(x => x.Descripcion).FirstOrDefault() + " / " + item.Comentario);
                }


                tableLayout.AddCell(new PdfPCell(new Phrase("Datos de Documentos Anexos  ", new Font(Font.FontFamily.COURIER, 15, 1, BaseColor.BLACK)))
                {
                    Colspan = 4,
                    Border = 0,
                    PaddingBottom = 10,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                doc.Add(tableLayout);
                var docs = db.Documento.Where(x => x.NumRegistro == datosG.NumRegistro && (!string.IsNullOrEmpty(x.NombreOriginal) || (!string.IsNullOrEmpty(x.NombreOriginal) && !string.IsNullOrEmpty(x.NombreOriginalVerifica)))).Select(x => x.Documento_ID).ToList();
                foreach (var it in docs) {
                    doc.Add(btnGeneratePDFDocInfo(it, ""));
                }
                // Closing the document  
                doc.Close();
            }
            catch (Exception e)
            {
                if (System.IO.File.Exists(p))
                {
                    //  System.IO.File.Delete(fnameFinal);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    FileInfo f = new FileInfo(p);
                    f.Delete();
                }
            }

        }


        public ActionResult btnGeneratePDFFileForProviders(int IdSol, string p,string pimage)
        {
            try
            {
                string pathCombine = p;
                //Primero busca si el nombre del documento existe, de ser el caso, lo borra
                if (System.IO.File.Exists(pathCombine))
                {
                    //  System.IO.File.Delete(fnameFinal);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    FileInfo f = new FileInfo(pathCombine);
                    f.Delete();
                }
                BaseColor titlesColor = new BaseColor(50, 86, 143);
                BaseColor labelsColor = new BaseColor(102, 128, 171);
                Font fuenteTitles = new Font(Font.FontFamily.HELVETICA, 12f, Font.UNDERLINE, titlesColor);

                Font fuenteLabels = FontFactory.GetFont(FontFactory.HELVETICA, 11f);
                Font fuenteCampos = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11f);
                //Create document  
                Document doc = new Document();
                doc.SetMargins(40, 40, 110, 70);
                //Create PDF Table  
                PdfPTable tableLayout = new PdfPTable(4);
                //Create a PDF file in specific path  
                PdfWriter pdfWriter = PdfWriter.GetInstance(doc, new FileStream(pathCombine, FileMode.Create));
                //Open the PDF document  
                pdfWriter.PageEvent = new ITextEvents();
                //Open the PDF document  
                doc.Open();
                //Add Content to PDF  

                //datosgenerales busca la solicitud mandada
                var datosG = db.DatosGeneralesStarStaf.Find(IdSol);
                //encuentra los ocumentos en base a 
                var DocsProv = db.Documento.Where(r => r.NumRegistro == datosG.NumRegistro);
                var Documentos = from Documento in db.Documento where Documento.NumRegistro == datosG.NumRegistro join Catalogo
                            in db.Catalogo_Documento on Documento.Catalogo_Documento_ID equals Catalogo.Catalogo_Documento_ID
                                 select new { Documento, Catalogo };
                var constancia = Documentos.Where(r => r.Catalogo.Documento == "CONSTANCIA DE SITUACIÓN FISCAL");

                var DatosCompletos = from Datos in db.DatosGeneralesStarStaf where Datos.NumRegistro == IdSol
                                     join Pais in db.Paises on Datos.Pais_ID equals Pais.Pais_ID
                                     join Ciudad in db.Municipio on Datos.Municipio_ID equals Ciudad.Municipio_ID
                                     select new { Datos, Pais, Ciudad };
                var actividadEconomica = from actividad in db.ActividadEconomica where actividad.Documento_ID == constancia.FirstOrDefault().Documento.Documento_ID select new { actividad };

                var tipoProv = from especialidades in db.EspecialidadesXSolicitud
                               where especialidades.NumRegistro == datosG.NumRegistro
                               join especial in db.Especialidad on especialidades.Especialidad_ID equals especial.Especialidad_ID
                               select new { especialidades, especial };
                string tipoProveedores = "";
                foreach(var x in tipoProv)
                {
                    tipoProveedores += x.especial.Descripcion + ", ";
                }

                if (tipoProv.Count() > 0) { 
                    tipoProveedores = tipoProveedores.Remove(tipoProveedores.Length - 2);
                }

                //busca la imagen del logo

                //string imagePath = Server.MapPath("~/Images");
                //imagePath += "/logo-small.png";
                //string imagePath =pi+ "\\logo-small.png";
                Image img = Image.GetInstance(pimage);
                img.Alignment = Element.ALIGN_LEFT;
                //img.SetAbsolutePosition
                img.ScaleToFit(180f, 250f);
                //añadir la imagen al documento
                //doc.Add(img);
                //configura los headers de la tabla
                float[] headers = { 20, 20, 30, 30 }; //Header Widths  

                Paragraph paragraph = new Paragraph();

                //              Fecha
                //paragraph.Alignment = Element.ALIGN_RIGHT;
                //paragraph.Add("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
                //doc.Add(paragraph);


                //Se crea una tabla
                PdfPTable table = new PdfPTable(2);

                paragraph = new Paragraph("");
                doc.Add(paragraph);

                paragraph = new Paragraph();
                paragraph.Alignment = Element.ALIGN_CENTER;
                paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA, 12f, labelsColor);
                paragraph.Add("Alta de proveedor");
                doc.Add(paragraph);


                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Add("Datos Generales.");
                paragraph.Alignment = Element.ALIGN_LEFT;

                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                //doc.Add(table);
                paragraph = new Paragraph("");
                doc.Add(paragraph);

                PdfPTable tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                PdfPCell celdasDatos = new PdfPCell();
                float[] widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                string name = datosG.Nombre + " " + datosG.ApellidoPaterno + " " + datosG.ApellidoMaterno + datosG.NombreComercial + " " + datosG.RazonSocial;
                name = name.TrimStart();


                celdasDatos = new PdfPCell(new Phrase("Razón social:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(name, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("RFC:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.RFC, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Giro de la empresa:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);

                string GiroDesc = "";
                GiroDesc = (from gd in db.Catalogo_Ramos where gd.Descripcion == datosG.GiroEmpresa
                            select gd.CodigoSAP).FirstOrDefault();

                celdasDatos = new PdfPCell(new Phrase(GiroDesc, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);

                celdasDatos = new PdfPCell(new Phrase("Tipo de persona:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.TipoPersona_ID == 1 ? "PERSONA FÍSICA" : "PERSONA MORAL", fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Monto anual de la operación:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.MontoAnual, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Número de certificación:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.folio, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Correo:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.Email, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Tipo de proveedor:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(tipoProveedores, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                doc.Add(tablaDatos);

                

                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Add("Comprobante de domicilio.");
                paragraph.Alignment = Element.ALIGN_LEFT;
                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);

                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                

                
                celdasDatos = new PdfPCell(new Phrase("Calle/Número:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.Direccion + (datosG.NoExt == "" ? "" : (" #" + datosG.NoExt)), fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Código postal:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.CodigoPostal, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("País:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(DatosCompletos.FirstOrDefault().Pais.Descripcion, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Ciudad:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(DatosCompletos.FirstOrDefault().Ciudad.Descripcion, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "COMPROBANTE DE DOMICILIO FISCAL (NO MAYOR A TRES MESES)").FirstOrDefault().Documento.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);

                doc.Add(tablaDatos);


                

                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Alignment = Element.ALIGN_LEFT;
                paragraph.Add("Días de crédito.");
                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);

                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                string dias = "";

                string Descricion_Corta = "";

                Descricion_Corta = (from dc in db.Catalogo_Dias_Credito 
                                           where dc.CodigoSAP == datosG.DiasCredito
                                           select dc.Descripcion_Corta).FirstOrDefault();

                switch (Descricion_Corta)
                {
                    case "90 días":
                        dias = "PROVEEDORES MATERIALES Y MEDICAMENTOS (90 DÍAS)" + (datosG.DiasCheck == true ? ", SÍ CUMPLE" : ", NO CUMPLE");
                        break;
                    case "60 días":
                        dias = "PROVEEDORES VISTAS (60 DÍAS)" + (datosG.DiasCheck == true ? ", SÍ CUMPLE" : ", NO CUMPLE");
                        break;
                    case "30 días":
                        dias = "PROVEEDORES SERVICIOS (30 DÍAS)" + (datosG.DiasCheck == true ? ", SÍ CUMPLE" : ", NO CUMPLE");
                        break;
                    case "8 días":
                        dias = "PEQUEÑOS CONTRIBUYENTES BARRA FRESCA (8 DÍAS)" + (datosG.DiasCheck == true ? ", SÍ CUMPLE" : ", NO CUMPLE");
                        break;
                    default:
                        dias = "No aplica.";
                        break;
                }

                celdasDatos = new PdfPCell(new Phrase("Dias de crédito:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(dias, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                doc.Add(tablaDatos);


                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Alignment = Element.ALIGN_LEFT;
                paragraph.Add("Constancia de situación fiscal.");
                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);

                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                string actividades = "";
                foreach (var a in actividadEconomica)
                {
                    actividades += a.actividad.Descripcion + ", ";
                }

                actividades = actividades.Remove(actividades.Length - 2);
                celdasDatos = new PdfPCell(new Phrase("Inicio de operaciones:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "CONSTANCIA DE SITUACIÓN FISCAL").FirstOrDefault().Documento.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Actividad económica:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(actividades, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                doc.Add(tablaDatos);


                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Alignment = Element.ALIGN_LEFT;
                paragraph.Add("Opinión de cumplimiento de obligaciones");
                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);

                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);


                celdasDatos = new PdfPCell(new Phrase("Evaluación:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "OPINIÓN DE CUMPLIMIENTO DE OBLIGACIONES FISCALES (NO MAYOR A 1 MES)").FirstOrDefault().Documento.NumeroDocumento, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "OPINIÓN DE CUMPLIMIENTO DE OBLIGACIONES FISCALES (NO MAYOR A 1 MES)").FirstOrDefault().Documento.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);



                doc.Add(tablaDatos);


                


                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Alignment = Element.ALIGN_LEFT;
                paragraph.Add("Estado de cuenta");
                doc.Add(paragraph);
                paragraph = new Paragraph(" ");
                doc.Add(paragraph);

                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                var EstadodeCuenta = Documentos.Where(r => r.Catalogo.Documento == "ESTADO DE CUENTA BANCARIO, DONDE SE VISUALICE CUENTA Y CLABE (NO MAYOR A 3 MESES)").FirstOrDefault();
                celdasDatos = new PdfPCell(new Phrase("Cuenta CLABE:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(EstadodeCuenta.Documento.NumeroDocumento, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Titular de la cuenta:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(EstadodeCuenta.Documento.NombreDocumento, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase("Nombre del banco:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(EstadodeCuenta.Documento.GeneroDocumento, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);

                doc.Add(tablaDatos);



                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                paragraph = new Paragraph();
                paragraph.Font = fuenteTitles;
                paragraph.Alignment = Element.ALIGN_LEFT;
                paragraph.Add("Identificación oficial");
                doc.Add(paragraph);

                paragraph = new Paragraph(" ");
                doc.Add(paragraph);
                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                celdasDatos = new PdfPCell(new Phrase("Nombre del representante legal:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "IDENTIFICACIÓN OFICIAL (INE, PASAPORTE O CÉDULA PROFESIONAL)").FirstOrDefault().Documento.NombreDocumento, fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                doc.Add(tablaDatos);

               

                if (datosG.TipoPersona_ID == 2)
                {
                    //doc.NewPage();
                    var Estructura = Documentos.Where(r => r.Catalogo.Documento == "ACTA CONSTITUTIVA / ESTRUCTURA ACCIONARIA");
                    var EstrucAccionaria = from estructura in db.EstructuraAccionaria where estructura.Usuario_ID == IdSol select new { estructura };

                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Acta constitutiva");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                    paragraph.Add("Estructura accionaria");
                    doc.Add(paragraph);
                    
                    PdfPTable tabla = new PdfPTable(4);
                    tabla.TotalWidth = doc.PageSize.Width - 80f;
                    tabla.WidthPercentage = 100;
                    PdfPCell celda = new PdfPCell();
                    foreach (var a in EstrucAccionaria)
                    {

                        celda = new PdfPCell(new Phrase("Titular: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f)));
                        celda.Border = 0;
                        tabla.AddCell(celda);
                        celda = new PdfPCell(new Phrase(a.estructura.Estructura));
                        celda.Border = 0;
                        tabla.AddCell(celda);
                        celda = new PdfPCell(new Phrase("Capital: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f)));
                        celda.Border = 0;
                        tabla.AddCell(celda);
                        celda = new PdfPCell(new Phrase(a.estructura.Capital));
                        celda.Border = 0;
                        tabla.AddCell(celda);

                        //paragraph = new Paragraph();
                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                        //paragraph.Add("Titular: ");
                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA, 12f);
                        //paragraph.Add(a.estructura.Estructura);
                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                        //paragraph.Add(".     Capital:");
                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA, 12f);
                        //paragraph.Add(a.estructura.Capital);
                        //paragraph.Alignment = Element.ALIGN_LEFT;
                        //doc.Add(paragraph);
                    }
                    doc.Add(tabla);

                }


                paragraph = new Paragraph(" ");
                        doc.Add(paragraph);
                tablaDatos = new PdfPTable(2);
                tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                tablaDatos.WidthPercentage = 100;
                widths = new float[] { 1f, 2f };
                tablaDatos.SetWidths(widths);

                celdasDatos = new PdfPCell(new Phrase("Antigüedad de la empresa:", fuenteCampos));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                celdasDatos = new PdfPCell(new Phrase(datosG.Antiguedad.ToString("dd/MM/yyyy"), fuenteLabels));
                celdasDatos.Border = 0;
                tablaDatos.AddCell(celdasDatos);
                doc.Add(tablaDatos);

                

                


                var Repse = Documentos.Where(r => r.Catalogo.Documento == "REPSE").FirstOrDefault();
                if(Repse != null)
                {
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("REPSE");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);


                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);
                    celdasDatos = new PdfPCell(new Phrase("Aplica:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(Repse.Documento.NombreDocumento, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);



                    if (Repse.Documento.NombreDocumento != "NO")
                    {
                        celdasDatos = new PdfPCell(new Phrase("Fecha de emisión:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(Repse.Documento.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(Repse.Documento.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                    }
                    doc.Add(tablaDatos);
                }
                
                
                paragraph = new Paragraph(" ");
                paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                paragraph.Alignment = Element.ALIGN_LEFT;
                doc.Add(paragraph);
                doc.Add(paragraph);
                //doc.NewPage();

                //doc.Add(img);
                //configura los headers de la tabla

                //paragraph = new Paragraph();
                //paragraph.Alignment = Element.ALIGN_RIGHT;
                //paragraph.Add("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
                //doc.Add(paragraph);

                string MontoAnual = datosG.MontoAnual;

                string substring = MontoAnual.Substring(1, MontoAnual.Length - 1);

                Decimal CantidadMontoAnual = System.Convert.ToDecimal(substring);

                Decimal MontoAnualMinimo = 100000;

                if (CantidadMontoAnual >= MontoAnualMinimo)
                {
                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f, labelsColor);
                    paragraph.Alignment = Element.ALIGN_CENTER;
                    paragraph.Add("Certificación de proveedor");
                    doc.Add(paragraph);

                    paragraph = new Paragraph();
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Font = fuenteTitles;
                    paragraph.Add("Clientes con los cuales mantiene su principal operación");
                    doc.Add(paragraph);


                    //var Clientes = Documentos.Where(r => r.Catalogo.Documento == "ACTA CONSTITUTIVA / ESTRUCTURA ACCIONARIA");
                    var Clients = from Clientes in db.ClientesProveedor where Clientes.Usuario_ID == IdSol select new { Clientes };

                    PdfPTable tablaClientes = new PdfPTable(4);
                    tablaClientes.TotalWidth = doc.PageSize.Width - 80f;
                    tablaClientes.WidthPercentage = 100;

                    PdfPCell celdaClientes = new PdfPCell();
                    paragraph = new Paragraph(" ");
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);

                    doc.Add(paragraph);

                    foreach (var a in Clients)
                    {
                        celdaClientes = new PdfPCell(new Phrase("Titular: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f)));
                        celdaClientes.Border = 0;
                        tablaClientes.AddCell(celdaClientes);

                        celdaClientes = new PdfPCell(new Phrase(a.Clientes.Cliente));
                        celdaClientes.Border = 0;
                        tablaClientes.AddCell(celdaClientes);

                        celdaClientes = new PdfPCell(new Phrase("Monto: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f)));
                        celdaClientes.Border = 0;
                        tablaClientes.AddCell(celdaClientes);

                        celdaClientes = new PdfPCell(new Phrase(a.Clientes.Monto));
                        celdaClientes.Border = 0;
                        tablaClientes.AddCell(celdaClientes);



                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                        //paragraph = new Paragraph("Titular: ");
                        //paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA, 12f);
                        //paragraph = new Paragraph(a.Clientes.Cliente + ".     Monto: $" + a.Clientes.Monto+".00");
                        //paragraph.Alignment = Element.ALIGN_LEFT;
                        //doc.Add(paragraph);
                    }

                    doc.Add(tablaClientes);

                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Tipo de distribuidor: ");

                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);

                    celdasDatos = new PdfPCell(new Phrase("Tipo de distribuidor:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(datosG.Tipo_Distribuidor == 1 ? "Fabricante directo" : "Distribuidor", fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    doc.Add(tablaDatos);



                    if (Documentos.Where(r => r.Catalogo.Documento == "CARTA DISTRIBUIDOR AUTORIZADO").Count() != 0)
                    {
                        tablaDatos = new PdfPTable(2);
                        tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                        tablaDatos.WidthPercentage = 100;
                        widths = new float[] { 1f, 2f };
                        tablaDatos.SetWidths(widths);

                        celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "CARTA DISTRIBUIDOR AUTORIZADO").FirstOrDefault().Documento.Observaciones, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        doc.Add(tablaDatos);


                    }

                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    doc.Add(paragraph);

                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Instalaciones / Nómina");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);

                    string jso = Documentos.Where(r => r.Catalogo.Documento == "EVIDENCIAS FOTOGRAFICAS").FirstOrDefault().Documento.NombreDocumento;
                    Encuestas encuesta = JsonConvert.DeserializeObject<Encuestas>(jso);

                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);

                    //celdasDatos = new PdfPCell(new Phrase("¿Gastos de nómina en sus estados financieros?", fuenteCampos));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);
                    //celdasDatos = new PdfPCell(new Phrase(encuesta.Gasto.Aplica, fuenteLabels));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);
                    //celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);
                    //celdasDatos = new PdfPCell(new Phrase(encuesta.Gasto.Observaciones, fuenteLabels));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Personal Laborando en sus instalaciones:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(encuesta.Personal.Aplica, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(encuesta.Personal.Observaciones, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("¿Instalaciones óptimas para laborar?", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(encuesta.Instalaciones.Aplica, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(encuesta.Instalaciones.Observaciones, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);

                    doc.Add(tablaDatos);


                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA, 11f);
                    paragraph.Add((Documentos.Where(r => r.Catalogo.Documento == "CONTRATOS DE ARRENDAMIENTO").Count() == 0 ? "NO CUENTA CON CONTRATO DE ARRENDAMIENTO" : "SÍ CUENTA CON CONTRATO DE ARRENDAMIENTO"));
                    doc.Add(paragraph);
                    if (Documentos.Where(r => r.Catalogo.Documento == "CONTRATOS DE ARRENDAMIENTO").Count() != 0)
                    {

                        tablaDatos = new PdfPTable(2);
                        tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                        tablaDatos.WidthPercentage = 100;
                        widths = new float[] { 1f, 2f };
                        tablaDatos.SetWidths(widths);

                        celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(Documentos.Where(r => r.Catalogo.Documento == "CONTRATOS DE ARRENDAMIENTO").FirstOrDefault().Documento.Observaciones, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);


                        doc.Add(tablaDatos);


                    }



                    paragraph = new Paragraph();
                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12f);
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    doc.Add(paragraph);


                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Contrato (s)");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);

                    //Contratos
                    tablaDatos = new PdfPTable(6);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 2f, 4f,2f,2f,2f,2f };
                    tablaDatos.SetWidths(widths);

                    //Get ContratosXProveedor
                    var ConXPro = (from cd in db.ContratosXProveedor 
                                   where cd.NumRegistro == IdSol
                                   select cd).ToList();

                    foreach (var contrato in ConXPro) { 

                        celdasDatos = new PdfPCell(new Phrase("Concepto:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                        celdasDatos = new PdfPCell(new Phrase(contrato.Concepto, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                        celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                        celdasDatos = new PdfPCell(new Phrase(contrato.InicioVigencia.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                        celdasDatos = new PdfPCell(new Phrase("Expiración:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                        celdasDatos = new PdfPCell(new Phrase(contrato.InicioVigencia.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);

                    }

                    doc.Add(tablaDatos);

                    //var contratos = Documentos.Where(r => r.Catalogo.Documento == "CONTRATOS").FirstOrDefault().Documento;

                    //celdasDatos = new PdfPCell(new Phrase(contratos.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);

                    //celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);

                    //celdasDatos = new PdfPCell(new Phrase(contratos.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                    //celdasDatos.Border = 0;
                    //tablaDatos.AddCell(celdasDatos);


                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Evaluacion de proveedores");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);

                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);


                    var Evaluacion = Documentos.Where(r => r.Catalogo.Documento == "EVALUACION DE PROVEEDORES").FirstOrDefault().Documento;
                    string calif = "";
                    switch (Evaluacion.NumeroDocumento)
                    {
                        case "1":
                            calif = "Mala";
                            break;
                        case "2":
                            calif = "Regular";
                            break;
                        case "3":
                            calif = "Buena";
                            break;
                        case "4":
                            calif = "Muy buena";
                            break;
                        case "5":
                            calif = "Excelente";
                            break;
                        default:
                            calif = "Desconocida";
                            break;
                    }

                    celdasDatos = new PdfPCell(new Phrase("Fecha de emisión:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(Evaluacion.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(Evaluacion.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Fecha de emisión:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(calif, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);



                    doc.Add(tablaDatos);


                    if (tipoProv.Where(r => r.especial.Descripcion == "Materiales y Medicamentos").Any())
                    {
                        paragraph = new Paragraph(" ");
                        doc.Add(paragraph);
                        paragraph = new Paragraph();
                        paragraph.Alignment = Element.ALIGN_LEFT;
                        paragraph.Font = fuenteTitles;
                        paragraph.Add("Proveedores de medicamentos");
                        doc.Add(paragraph);
                        paragraph = new Paragraph(" ");
                        doc.Add(paragraph);


                        tablaDatos = new PdfPTable(2);
                        tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                        tablaDatos.WidthPercentage = 100;
                        widths = new float[] { 1f, 2f };
                        tablaDatos.SetWidths(widths);


                        var aviso = Documentos.Where(r => r.Catalogo.Documento == "AVISO DEL RESPONSABLE SANITARIO").FirstOrDefault().Documento;
                        celdasDatos = new PdfPCell(new Phrase("Cuenta con aviso del responable sanitario:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(aviso.NombreDocumento, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(aviso.Observaciones, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Fecha de emisión:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(aviso.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(aviso.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);


                        doc.Add(tablaDatos);

                        doc.Add(paragraph);
                        paragraph = new Paragraph(" ");
                        doc.Add(paragraph);

                        tablaDatos = new PdfPTable(2);
                        tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                        tablaDatos.WidthPercentage = 100;
                        widths = new float[] { 1f, 2f };
                        tablaDatos.SetWidths(widths);


                        var licencia = Documentos.Where(r => r.Catalogo.Documento == "LICENCIA SANITARIA").FirstOrDefault().Documento;
                        celdasDatos = new PdfPCell(new Phrase("Cuenta con aviso del responable sanitario:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(licencia.NombreDocumento, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(licencia.Observaciones, fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Fecha de emisión:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(licencia.FechaDocumento.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase("Vigencia:", fuenteCampos));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                        celdasDatos = new PdfPCell(new Phrase(licencia.InicioVigencia.Value.ToString("dd/MM/yyyy"), fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);


                        doc.Add(tablaDatos);
                    }

                    paragraph = new Paragraph();



                    string jord = Documentos.Where(r => r.Catalogo.Documento == "ESTADOS FINANCIEROS DE SU ÚLTIMO EJERCICIO FISCAL Y DEL TRIMESTRE INMEDIATO ANTERIOR, PARA VERIFICAR EBITDAS Y VENTAS").FirstOrDefault().Documento.NombreDocumento;
                    string jord2 = Documentos.Where(r => r.Catalogo.Documento == "ESTADOS FINANCIEROS DE SU ÚLTIMO EJERCICIO FISCAL Y DEL TRIMESTRE INMEDIATO ANTERIOR, PARA VERIFICAR EBITDAS Y VENTAS").FirstOrDefault().Documento.NumeroDocumento;
                    string jord3 = Documentos.Where(r => r.Catalogo.Documento == "ESTADOS FINANCIEROS DE SU ÚLTIMO EJERCICIO FISCAL Y DEL TRIMESTRE INMEDIATO ANTERIOR, PARA VERIFICAR EBITDAS Y VENTAS").FirstOrDefault().Documento.Consejo;
                    Estados estados = JsonConvert.DeserializeObject<Estados>(jord);
                    Estados estados2 = JsonConvert.DeserializeObject<Estados>(jord2);
                    Gasto estados3 = JsonConvert.DeserializeObject<Gasto>(jord3);



                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);
                    paragraph = new Paragraph();
                    paragraph.Font = fuenteTitles;
                    paragraph.Alignment = Element.ALIGN_LEFT;
                    paragraph.Add("Estados Financieros del último trimestre y ejercicio inmediato anterior");
                    doc.Add(paragraph);
                    paragraph = new Paragraph(" ");
                    doc.Add(paragraph);


                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);


                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLDOBLIQUE, 12f);

                    paragraph = new Paragraph();
                    paragraph.Add("Ebitdas");
                    doc.Add(paragraph);

                    celdasDatos = new PdfPCell(new Phrase("Cuenta con gastos de nómina en sus edos. financieros:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    if (estados3.Aplica == "SI")
                    {
                        celdasDatos = new PdfPCell(new Phrase("SI", fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                    }
                    else
                    {
                        celdasDatos = new PdfPCell(new Phrase("NO", fuenteLabels));
                        celdasDatos.Border = 0;
                        tablaDatos.AddCell(celdasDatos);
                    }
                    celdasDatos = new PdfPCell(new Phrase("Observaciones:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);

                    celdasDatos = new PdfPCell(new Phrase(estados3.Observaciones, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);

                    celdasDatos = new PdfPCell(new Phrase("Importe:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(estados.Importe, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Porcentaje:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(estados.Porcentaje, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);

                    doc.Add(tablaDatos);



                    tablaDatos = new PdfPTable(2);
                    tablaDatos.TotalWidth = doc.PageSize.Width - 80f;
                    tablaDatos.WidthPercentage = 100;
                    widths = new float[] { 1f, 2f };
                    tablaDatos.SetWidths(widths);


                    paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLDOBLIQUE, 12f);

                    paragraph = new Paragraph();
                    paragraph.Add("Ventas");
                    doc.Add(paragraph);

                    celdasDatos = new PdfPCell(new Phrase("Importe:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(estados.Importe, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase("Porcentaje:", fuenteCampos));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);
                    celdasDatos = new PdfPCell(new Phrase(estados.Porcentaje, fuenteLabels));
                    celdasDatos.Border = 0;
                    tablaDatos.AddCell(celdasDatos);

                    doc.Add(tablaDatos);


                    tableLayout.Rows.RemoveRange(0, tableLayout.Rows.Count);
                    tableLayout = new PdfPTable(1);
                    tableLayout.WidthPercentage = 100;
                    AddCellToHeader(tableLayout, "Especialidades ");
                }

                /*
                tableLayout.AddCell(new PdfPCell(new Phrase("Datos de Documentos Anexos  ", new Font(Font.FontFamily.COURIER, 15, 1, BaseColor.BLACK)))
                {
                    Colspan = 4,
                    Border = 0,
                    PaddingBottom = 10,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                doc.Add(tableLayout);
                var docs = db.Documento.Where(x => x.NumRegistro == datosG.NumRegistro && (!string.IsNullOrEmpty(x.NombreOriginal) || (!string.IsNullOrEmpty(x.NombreOriginal) && !string.IsNullOrEmpty(x.NombreOriginalVerifica)))).Select(x => x.Documento_ID).ToList();
                foreach (var it in docs)
                {
                    doc.Add(btnGeneratePDFDocInfo(it, ""));
                }*/
                // Closing the document  
                doc.Close();
                string returl = "../Documento/" + IdSol + ".pdf";
                var re = new { R = 1, URL = returl };
                return Json(re);
            }
            catch (Exception e)
            {
                if (System.IO.File.Exists(p))
                {
                    //  System.IO.File.Delete(fnameFinal);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    FileInfo f = new FileInfo(p);
                    f.Delete();
                }
                var result = new { R = 0, e.Message };
                return Json(result);
            }

        }

        public RespuestaCorreos CorreoCambioEstatus(int NumRegistro, string Mensaje, string correoAutorizador, string CorreoPersonalizado, string path, string path2) {
            RespuestaCorreos RC = new RespuestaCorreos() {
                Error = false,
                Log = new List<MensajeCambioEstatus>(),
            };

            try {
           
                List<string> Log = new List<string>();

                var Proveedor = (from a in db.DatosGeneralesStarStaf
                                          where a.NumRegistro == NumRegistro
                                          select a).FirstOrDefault();

                string nombre = string.Concat(Proveedor.Nombre, " ", Proveedor.ApellidoPaterno, " ", Proveedor.ApellidoMaterno, " ", Proveedor.RazonSocial).TrimStart().TrimEnd();
                
                AlternateView mailBodyProveedor = Mail_Body_Cambio_Estatus_Proveedor(nombre, Mensaje, path, path2);
                AlternateView mailBodyCertificador = Mail_Body_Cambio_Estatus_Certificador(nombre, Mensaje, path, path2);

                MensajeCambioEstatus MCEP = new MensajeCambioEstatus();
                MensajeCambioEstatus MCEC = new MensajeCambioEstatus();

                List<string> Proveedores = new List<string>();
                List<string> Certificadores = new List<string>();

                string correoFinal = (CorreoPersonalizado == "") ? Proveedor.Email : CorreoPersonalizado;

                Proveedores.Add(correoFinal);
                Certificadores.Add(correoAutorizador);

                string ResultProveedor = SendMail(mailBodyProveedor, Proveedores, "", "Solicitud para actualizar Documentos", "");

                MCEP.Receptor = "Proveedor";
                //en caso de que quieran ver a que correo se envio
                //agregar una nueva propiedad
                MCEP.Mensaje = ResultProveedor;
                RC.Log.Add(MCEP);

                string ResultCertificador = SendMail(mailBodyCertificador, Certificadores, "", "Solicitud para actualizar Documentos", "");

                MCEC.Receptor = "Certificador";
                MCEC.Mensaje = ResultCertificador;

                RC.Log.Add(MCEC);

                return RC;
            }

            catch (Exception ex)
            {
                MensajeCambioEstatus MCE = new MensajeCambioEstatus()
                {
                    Receptor = "",
                    Mensaje = ex.Message
                };

                RC = new RespuestaCorreos()
                {
                    Error = true,
                    Log = new List<MensajeCambioEstatus> () { 
                        MCE
                    },
                };
                return RC;
            }
        }

        private AlternateView Mail_Body_Cambio_Estatus_Proveedor(string nombreProveedor, string mensajeProveedor, string path, string path2)
        {
            LinkedResource Img = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
            Img.ContentId = "logo";
            LinkedResource Img2 = new LinkedResource(path2, MediaTypeNames.Image.Jpeg);
            Img2.ContentId = "footerImg";
            string mailBody = "<!DOCTYPE html><html lang=\"en\" xmlns:o=\"urn: schemas - microsoft - com:office: office\" xmlns:v=\"urn: schemas - microsoft - com:vml\"><head> <title></title> <meta charset=\"utf - 8\" /> <meta content=\"width = device - width, initial - scale = 1.0\" name=\"viewport\" /> <!--[if mso]><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch><o:AllowPNG/></o:OfficeDocumentSettings></xml><![endif]--> <style> * { box-sizing: border-box; } body { margin: 0; padding: 0; background-color:#fff; } a[x-apple-data-detectors] { color: inherit !important; text-decoration: inherit !important; } #MessageViewBody a { color: inherit; text-decoration: none; } p { line-height: inherit } @media (max-width:520px) { .icons-inner { text-align: center; } .icons-inner td { margin: 0 auto; } .row-content { width: 100% !important; } .image_block img.big { width: auto !important; } .stack .column { width: 100%; display: block; } } </style></head><body style=\"background - color: #FFFFFF; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"nl-container\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-1\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img src=cid:logo style=\"display: block; height: auto; border: 0; width: 250px; max-width: 100%;\" width=\"250\" /></div><br> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"heading_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;text-align:center;\"> <h1 style=\"margin: 0; color: #858585; font-size: 23px; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; line-height: 120%; text-align: center; direction: ltr; font-weight: normal; letter-spacing: normal; margin-top: 0; margin-bottom: 0;\"> <strong>¡Felicidades!</strong></h1> </td> </tr> </table> <table border=\"0\" cellpadding=\"20\" cellspacing=\"0\" class=\"text_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;\" width=\"100%\"> <tr> <td> <div style=\"font-family: sans-serif\"> <div style=\"font-size: 14px; mso-line-height-alt: 28px; color: #555555; line-height: 2; font-family: Arial, Helvetica Neue, Helvetica, sans-serif;\"> <p style=\"margin: 0; font-size: 14px; letter-spacing: 01px;\">Felicidades, usted se ha "+mensajeProveedor+" en nuestro portal de Alta, gestión y certificación de proveedores</p> </div> </div> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img class=\"big\" src=cid:footerImg style=\"display: block; height: auto; border: 0; width: 500px; max-width: 100%;\" width=\"500\" /></div> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-2\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"icons_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"color:#9d9d9d;font-family:inherit;font-size:15px;padding-bottom:5px;padding-top:5px;text-align:center;\"> <table cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"text-align:center;\"> <!--[if vml]><table align=\"left\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"display:inline-block;padding-left:0px;padding-right:0px;mso-table-lspace: 0pt;mso-table-rspace: 0pt;\"><![endif]--> <!--[if !vml]><!--> <table cellpadding=\"0\" cellspacing=\"0\" class=\"icons-inner\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; display: inline-block; margin-right: -4px; padding-left: 0px; padding-right: 0px;\"> <!--<![endif]--> </table> </td> </tr> </table> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table><!-- End --></body></html>";

            //string str =@"<img src=cid:logo  id='img' alt='' width='100px' height='100px'/>";
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            AV.LinkedResources.Add(Img2);
            return AV;
        }

        private AlternateView Mail_Body_Cambio_Estatus_Certificador(string nombreProveedor, string mensajeProveedor, string path, string path2)
        {
           
            LinkedResource Img = new LinkedResource(path, MediaTypeNames.Image.Jpeg);
            Img.ContentId = "logo";
            LinkedResource Img2 = new LinkedResource(path2, MediaTypeNames.Image.Jpeg);
            Img2.ContentId = "footerImg";
            string mailBody = "<!DOCTYPE html><html lang=\"en\" xmlns:o=\"urn: schemas - microsoft - com:office: office\" xmlns:v=\"urn: schemas - microsoft - com:vml\"><head> <title></title> <meta charset=\"utf - 8\" /> <meta content=\"width = device - width, initial - scale = 1.0\" name=\"viewport\" /> <!--[if mso]><xml><o:OfficeDocumentSettings><o:PixelsPerInch>96</o:PixelsPerInch><o:AllowPNG/></o:OfficeDocumentSettings></xml><![endif]--> <style> * { box-sizing: border-box; } body { margin: 0; padding: 0; background-color:#fff; } a[x-apple-data-detectors] { color: inherit !important; text-decoration: inherit !important; } #MessageViewBody a { color: inherit; text-decoration: none; } p { line-height: inherit } @media (max-width:520px) { .icons-inner { text-align: center; } .icons-inner td { margin: 0 auto; } .row-content { width: 100% !important; } .image_block img.big { width: auto !important; } .stack .column { width: 100%; display: block; } } </style></head><body style=\"background - color: #FFFFFF; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"nl-container\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-1\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img src=cid:logo style=\"display: block; height: auto; border: 0; width: 250px; max-width: 100%;\" width=\"250\" /></div><br> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"heading_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;text-align:center;\"> <h1 style=\"margin: 0; color: #858585; font-size: 23px; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; line-height: 120%; text-align: center; direction: ltr; font-weight: normal; letter-spacing: normal; margin-top: 0; margin-bottom: 0;\"> <strong>¡Felicidades!</strong></h1> </td> </tr> </table> <table border=\"0\" cellpadding=\"20\" cellspacing=\"0\" class=\"text_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;\" width=\"100%\"> <tr> <td> <div style=\"font-family: sans-serif\"> <div style=\"font-size: 14px; mso-line-height-alt: 28px; color: #555555; line-height: 2; font-family: Arial, Helvetica Neue, Helvetica, sans-serif;\"> <p style=\"margin: 0; font-size: 14px; letter-spacing: 01px;\">Has " + mensajeProveedor + " exitosamente al proveedor \"" + nombreProveedor + "\" </p> </div> </div> </td> </tr> </table> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"image_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"width:100%;padding-right:0px;padding-left:0px;\"> <div align=\"center\" style=\"line-height:10px\"><img class=\"big\" src=cid:footerImg style=\"display: block; height: auto; border: 0; width: 500px; max-width: 100%;\" width=\"500\" /></div> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row row-2\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tbody> <tr> <td> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"row-content stack\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 500px;\" width=\"500\"> <tbody> <tr> <td class=\"column\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;\" width=\"100%\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"icons_block\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"color:#9d9d9d;font-family:inherit;font-size:15px;padding-bottom:5px;padding-top:5px;text-align:center;\"> <table cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt;\" width=\"100%\"> <tr> <td style=\"text-align:center;\"> <!--[if vml]><table align=\"left\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"display:inline-block;padding-left:0px;padding-right:0px;mso-table-lspace: 0pt;mso-table-rspace: 0pt;\"><![endif]--> <!--[if !vml]><!--> <table cellpadding=\"0\" cellspacing=\"0\" class=\"icons-inner\" role=\"presentation\" style=\"mso-table-lspace: 0pt; mso-table-rspace: 0pt; display: inline-block; margin-right: -4px; padding-left: 0px; padding-right: 0px;\"> <!--<![endif]--> </table> </td> </tr> </table> </td> </tr> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table><!-- End --></body></html>";

            //string str =@"<img src=cid:logo  id='img' alt='' width='100px' height='100px'/>";
            AlternateView AV =
            AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
            AV.LinkedResources.Add(Img);
            AV.LinkedResources.Add(Img2);
            return AV;
        }

        public PdfPTable btnGeneratePDFDocInfo(int Doc, string p)
        {
            try
            {
                //if (System.IO.File.Exists(p))
                //{
                //    //  System.IO.File.Delete(fnameFinal);
                //    GC.Collect();
                //    GC.WaitForPendingFinalizers();
                //    FileInfo f = new FileInfo(p);
                //    f.Delete();
                //}
                ////Create document  
                //Document doc = new Document();
                //Create PDF Table  
                PdfPTable tableLayout = new PdfPTable(4);
                //Create a PDF file in specific path  
                //PdfWriter.GetInstance(doc, new FileStream(p, FileMode.Create));
                ////Open the PDF document  
                //doc.Open();
                ////Add Content to PDF  

                //datosgenerales
                var datosG = db.Documento.Find(Doc);
                var cont = 0;

                float[] headers = { 20, 20, 30, 30 }; //Header Widths  
                tableLayout.SetWidths(headers); //Set the pdf headers  
                tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
                                                   //Add Title to the PDF file at the top  
                if (datosG.Catalogo_Documento_ID == 1 || datosG.Catalogo_Documento_ID == 2 || datosG.Catalogo_Documento_ID == 3 || datosG.Catalogo_Documento_ID == 4) {
                    tableLayout.AddCell(new PdfPCell(new Phrase(datosG.CatDocumento.Documento + " " + db.Especialidad.Where(x => x.Especialidad_ID == datosG.idEspecialidad).Select(x => x.Descripcion).FirstOrDefault(), new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                    {
                        Colspan = 4,
                        Border = 1,
                        BorderColorLeft = BaseColor.WHITE,
                        BorderColorRight = BaseColor.WHITE,
                        BorderColorTop = BaseColor.WHITE,
                        BorderColorBottom = BaseColor.BLACK,
                        PaddingBottom = 5,
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    });
                }
                else {
                    tableLayout.AddCell(new PdfPCell(new Phrase(datosG.CatDocumento.Documento, new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                    {
                        Colspan = 4,
                        Border = 1,
                        BorderColorLeft = BaseColor.WHITE,
                        BorderColorRight = BaseColor.WHITE,
                        BorderColorTop = BaseColor.WHITE,
                        BorderColorBottom = BaseColor.BLACK,
                        PaddingBottom = 5,
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    });
                }
                //Add header  
                AddCellToHeader(tableLayout, "Documento");
                AddCellToBody(tableLayout, (datosG.ifePass != 0 ? (datosG.ifePass == 1 ? "INE" : "Pasaporte") : datosG.NombreDocumento));
                cont++;
                AddCellToHeader(tableLayout, "Nombre del archivo");
                AddCellToBody(tableLayout, (datosG.NombreOriginal));
                cont++;
                //número
                if (datosG.CatDocumento.Numero) {
                    AddCellToHeader(tableLayout, "Número de documento");
                    AddCellToBody(tableLayout, datosG.NumeroDocumento);
                    cont++;
                }

                //Fecha
                if (datosG.CatDocumento.Fecha && datosG.FechaDocumento != null)
                {
                    AddCellToHeader(tableLayout, "Fecha documento");
                    AddCellToBody(tableLayout, datosG.FechaDocumento.Value.ToShortDateString());
                    cont++;
                }
                //Institución emite
                if (datosG.CatDocumento.InstitucionEmite)
                {
                    AddCellToHeader(tableLayout, "Emite");
                    AddCellToBody(tableLayout, datosG.GeneroDocumento);
                    cont++;
                }
                //Institución consejo
                if (datosG.CatDocumento.Consejo)
                {
                    AddCellToHeader(tableLayout, "Consejo");
                    var idc = Int16.Parse(datosG.Consejo);
                    AddCellToBody(tableLayout, db.ConsejoEspecialidad.Where(x => x.ConsejoEspecialidad_ID == idc).Select(x => x.Descripcion).FirstOrDefault());
                    cont++;
                }
                //Institución IniVig
                if (datosG.CatDocumento.FechaInicioVig && datosG.InicioVigencia != null)
                {
                    if (datosG.Catalogo_Documento_ID == 10) {
                        AddCellToHeader(tableLayout, "Año de vencimiento");
                        AddCellToBody(tableLayout, datosG.InicioVigencia.Value.Year.ToString());
                        cont++;
                    }
                    else {
                        AddCellToHeader(tableLayout, "Inicio Vigencia");
                        AddCellToBody(tableLayout, datosG.InicioVigencia.Value.ToShortDateString());
                        cont++;
                    }
                }
                //Institución FinVig
                if (datosG.CatDocumento.FechaFinVig && datosG.FinVigencia != null)
                {
                    AddCellToHeader(tableLayout, "Fin Vigencia");
                    AddCellToBody(tableLayout, datosG.FinVigencia.Value.ToShortDateString());
                    cont++;
                }
                //Institución FechaNacimiento
                if (datosG.CatDocumento.FechaNacimiento && datosG.FechaNacimiento != null)
                {
                    if (datosG.Catalogo_Documento_ID == 15)
                    {
                        AddCellToHeader(tableLayout, "Fecha Vencimiento Seguro");
                        AddCellToBody(tableLayout, datosG.FechaNacimiento.Value.ToShortDateString());
                        cont++;
                    }
                    else {
                        AddCellToHeader(tableLayout, "Fecha Nacimiento");
                        AddCellToBody(tableLayout, datosG.FechaNacimiento.Value.ToShortDateString());
                        cont++;
                    }
                }
                ////Institución FinVig
                //if (datosG.CatDocumento.FechaFinVig && datosG.FinVigencia!=null)
                //{
                //    AddCellToHeader(tableLayout, "Fecha Nacimiento");
                //    AddCellToBody(tableLayout, datosG.FinVigencia.Value.ToShortDateString());
                //    cont++;
                //}
                if (cont / 2 > 0) {
                    AddCellToBody(tableLayout, "");
                    AddCellToBody(tableLayout, "");
                }
                if (datosG.CatDocumento.QuienVerifica)
                {
                    tableLayout.AddCell(new PdfPCell(new Phrase("Verificación " + datosG.CatDocumento.Documento, new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
                    {
                        Colspan = 4,
                        Border = 1,
                        BorderColorLeft = BaseColor.WHITE,
                        BorderColorRight = BaseColor.WHITE,
                        BorderColorTop = BaseColor.WHITE,
                        BorderColorBottom = BaseColor.BLACK,
                        PaddingBottom = 5,
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    });
                    //QuienVerifica
                    if (datosG.CatDocumento.QuienVerifica)
                    {
                        AddCellToHeader(tableLayout, "Quien Verifica");
                        AddCellToBody(tableLayout, datosG.QuienVerifica);
                    }
                    //Tipo
                    if (datosG.CatDocumento.Tipo)
                    {
                        AddCellToHeader(tableLayout, "Tipo");
                        AddCellToBody(tableLayout, (datosG.ifePass == 1 ? "INE" : "Pasaporte"));
                    }
                    //Lugarverifica
                    if (datosG.CatDocumento.LugarVerifica)
                    {
                        AddCellToHeader(tableLayout, "Lugar verificación");
                        AddCellToBody(tableLayout, datosG.LugarVerifica);
                    }
                    //TipoVerifica
                    if (datosG.CatDocumento.TipoVerifica)
                    {
                        AddCellToHeader(tableLayout, "Tipo verificación");
                        AddCellToBody(tableLayout, datosG.TipoVerifica);
                    }
                    //Fecha verifica
                    if (datosG.CatDocumento.FechaVerifica && datosG.FechaVerifica != null)
                    {
                        AddCellToHeader(tableLayout, "Fecha verificación");
                        AddCellToBody(tableLayout, datosG.FechaVerifica.Value.ToShortDateString());
                    }

                }


                //Add body  
                return tableLayout;
                //doc.Add(tableLayout);

                //// Closing the document  
                //doc.Close();
            }
            catch (Exception e)
            {
                //if (System.IO.File.Exists(p))
                //{
                //    //  System.IO.File.Delete(fnameFinal);
                //    GC.Collect();
                //    GC.WaitForPendingFinalizers();
                //    FileInfo f = new FileInfo(p);
                //    f.Delete();
                //}
                return null;
            }

        }

        // Method to add single cell to the header  
        private static void AddCellToHeader(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.NORMAL, 8, Font.BOLD, BaseColor.BLACK)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 2,
                Border = 0,
                //BackgroundColor = BaseColor.GRAY
            });
        }
        // Method to add single cell to the body  
        private static void AddCellToBody(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.NORMAL, 8, Font.NORMAL, BaseColor.BLACK)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 2,
                Border = 0,
                // BackgroundColor = BaseColor.WHITE
            });
        }


        public string SaveMultiplesFilesDoc(int IdDoc, string fnameFinal, string pa)
        {
            try
            {

                List<String> DocsComp = new List<String>();
                List<String> DocsComp2 = new List<String>();
                var files = (from f in db.Documento where f.Documento_ID == IdDoc && (f.NombreOriginal != "" || f.NombreOriginalVerifica != "") select f).ToList();


                var idsol = 0;
                foreach (var File in files)
                {
                    idsol = File.NumRegistro;
                    string fname = "";
                    string ext = "";
                    fname = File.NombreOriginal;
                    ext = Path.GetExtension(fname);
                    if (System.IO.File.Exists(pa + File.Documento_ID.ToString() + ext))
                    {
                        if (File.Catalogo_Documento_ID == 1 || File.Catalogo_Documento_ID == 2 || File.Catalogo_Documento_ID == 3 || File.Catalogo_Documento_ID == 4)
                        {
                            var text = File.CatDocumento.Documento + " " + db.Especialidad.Where(x => x.Especialidad_ID == File.idEspecialidad).Select(x => x.Descripcion).FirstOrDefault();
                            if (DocsComp2.Count() > 0)
                            {
                                if (DocsComp2.Contains(text))
                                {
                                    text = "Verificación " + text;
                                }
                            }
                            DocsComp2.Add(text);
                        }
                        else { DocsComp2.Add(File.CatDocumento.Documento); }
                        DocsComp.Add(pa + File.Documento_ID.ToString()+ ext);
                    }
                    if (File.NombreOriginalVerifica != "")
                    {
                        fname = File.NombreOriginalVerifica;
                        ext = Path.GetExtension(fname);
                        if (System.IO.File.Exists(pa + File.Documento_ID.ToString()+ 'v' + ext))
                        {
                            if (File.Catalogo_Documento_ID == 1 || File.Catalogo_Documento_ID == 2 || File.Catalogo_Documento_ID == 3 || File.Catalogo_Documento_ID == 4)
                            {
                                var text = File.CatDocumento.Documento + " " + db.Especialidad.Where(x => x.Especialidad_ID == File.idEspecialidad).Select(x => x.Descripcion).FirstOrDefault();
                                if (DocsComp2.Count() > 0)
                                {
                                    if (DocsComp2.Contains(text))
                                    {
                                        text = "Verificación " + text;
                                    }
                                }
                                DocsComp2.Add(text);
                            }
                            else { DocsComp2.Add(File.CatDocumento.Documento); }
                            DocsComp.Add(pa + File.Documento_ID.ToString()+ 'v' + ext);
                        }
                    }
                }

                if (System.IO.File.Exists(fnameFinal))
                {
                    System.IO.File.Delete(fnameFinal);
                }

                MergePDFs(idsol, DocsComp, DocsComp2, fnameFinal, pa);

                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }

        public string SaveMultiplesFiles(int IdSol, string fnameFinal, string pa, string pi)
        {
            try
            {
                List<String> DocsComp = new List<String>();
                List<String> DocsComp2 = new List<String>();
                var files = (from f in db.Documento where f.NumRegistro == IdSol && (f.NombreOriginal != "" || f.NombreOriginalVerifica != "") select f).ToList();
                btnGeneratePDFFile(IdSol, pa + "Datos" + IdSol.ToString()+ ".pdf", pi);
                DocsComp.Add(pa + "Datos" + IdSol.ToString()+ ".pdf");
                DocsComp2.Add("");
                //MergePDFs(IdSol, DocsComp, fnameFinal);
                foreach (var File in files)
                {
                    string fname = "";
                    string ext = "";
                    fname = File.NombreOriginal;
                    ext = Path.GetExtension(fname);
                    if (System.IO.File.Exists(pa + File.Documento_ID.ToString()+ ext))
                    {
                        if (File.Catalogo_Documento_ID == 1 || File.Catalogo_Documento_ID == 2 || File.Catalogo_Documento_ID == 3 || File.Catalogo_Documento_ID == 4)
                        {
                            var text = File.CatDocumento.Documento + " " + db.Especialidad.Where(x => x.Especialidad_ID == File.idEspecialidad).Select(x => x.Descripcion).FirstOrDefault();
                            if (DocsComp2.Count() > 0) {
                                if (DocsComp2.Contains(text)) {
                                    text = "Verificación " + text;
                                }
                            }
                            DocsComp2.Add(text);
                        }
                        else { DocsComp2.Add(File.CatDocumento.Documento); }
                        DocsComp.Add(pa + File.Documento_ID.ToString()+ ext);
                    }
                    if (File.NombreOriginalVerifica != "")
                    {
                        fname = File.NombreOriginalVerifica;
                        ext = Path.GetExtension(fname);
                        if (System.IO.File.Exists(pa + File.Documento_ID.ToString()+ 'v' + ext))
                        {
                            if (File.Catalogo_Documento_ID == 1 || File.Catalogo_Documento_ID == 2 || File.Catalogo_Documento_ID == 3 || File.Catalogo_Documento_ID == 4)
                            {
                                var text = File.CatDocumento.Documento + " " + db.Especialidad.Where(x => x.Especialidad_ID == File.idEspecialidad).Select(x => x.Descripcion).FirstOrDefault();
                                if (DocsComp2.Count() > 0)
                                {
                                    if (DocsComp2.Contains(text))
                                    {
                                        text = "Verificación " + text;
                                    }
                                }
                                DocsComp2.Add(text);
                            }
                            else
                            {
                                DocsComp2.Add(File.CatDocumento.Documento);
                            }
                            DocsComp.Add(pa + File.Documento_ID.ToString()+ 'v' + ext);
                        }
                    }
                }

                if (System.IO.File.Exists(fnameFinal)) {
                    //  System.IO.File.Delete(fnameFinal);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    FileInfo f = new FileInfo(fnameFinal);
                    f.Delete();
                }

                MergePDFs(IdSol, DocsComp, DocsComp2, fnameFinal, pa);

                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }




        public static bool MergePDFs(int IdSol, IEnumerable<string> fileNames, List<string> fileNames2, string targetPdf, string pa)
        {

            //PdfVeryDenseMergeTool tool = new PdfVeryDenseMergeTool(iTextSharp.text.PageSize.A4, 18, 18, 10);
            //List<byte[]> Files = new List<byte[]>();
            //PdfReader reader = null;
            //// Code to load each of the 3 files I need into this byte array list

            //using (MemoryStream ms = new MemoryStream())
            //{
            //    List<PdfReader> files = new List<PdfReader>();

            //    foreach (string file in fileNames)
            //    {
            //        string ext = Path.GetExtension(file);
            //        if (ext.ToLower() == ".pdf")
            //        {
            //            PdfReader.unethicalreading = true;
            //           // reader = new PdfReader(file);

            //            files.Add(new PdfReader(file));
            //           // reader.Close();
            //        }
            //        else if (ext.ToString().ToLower() == ".png" || ext.ToString().ToLower() == ".jpg" || ext.ToString().ToLower() == ".jpeg" || ext.ToString().ToLower() == ".tif")
            //        {
            //            string[] Varua = new string[1];
            //            Varua[0] = file;
            //            var subPath = "~/Documentos/" + IdSol + "/";
            //            var Doc = subPath + "Prueba" + DateTime.Now.ToString("dd-MM-yyyy HHmmss") + ".pdf";
            //            var DOcURL = System.Web.HttpContext.Current.Server.MapPath(Doc);
            //            var RutaPDF = ImagesToPdf(Varua, DOcURL);
            //            if (RutaPDF != "")
            //            {
            //                //reader = new PdfReader(RutaPDF);

            //                files.Add(new PdfReader(RutaPDF));
            //             //   reader.Close();

            //            }
            //            //System.IO.File.Delete(RutaPDF);
            //        }

            //    }

            //    //foreach (byte[] ba in Files)
            //    //{
            //    //    files.Add(new PdfReader(ba));
            //    //} // foreach of the sets of data

            //    tool.Merge(ms, files);


            //    using (FileStream file = new FileStream(targetPdf, FileMode.OpenOrCreate))
            //    {
            //        ms.WriteTo(file);
            //        file.Close();
            //        ms.Close();
            //    }
            //            // file.Write(ms.ToArray(),0,ms.ToArray().Count());

            //    // Save the file using: ms.GetBuffer()
            //} 




            bool merged = true;
            using (FileStream stream = new FileStream(targetPdf, FileMode.Create))
            {
                iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.LETTER);
                var c = 0;
                PdfCopy pdf = new PdfCopy(document, stream);
                PdfReader reader = null;
                try
                {
                    document.Open();
                    foreach (string file in fileNames)
                    {
                        string ext = Path.GetExtension(file);
                        if (ext.ToLower() == ".pdf")
                        {
                            PdfReader.unethicalreading = true;
                            reader = new PdfReader(file);
                            if (!String.IsNullOrEmpty(fileNames2[c]))
                            {
                                using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pa + Path.GetFileNameWithoutExtension(file) + "1.pdf", FileMode.Create)))
                                {
                                    //select two pages from the original document
                                    reader.SelectPages("1-2");

                                    //gettins the page size in order to substract from the iTextSharp coordinates
                                    var pageSize = reader.GetPageSize(1);

                                    // PdfContentByte from stamper to add content to the pages over the original content
                                    //PdfContentByte pbover = stamper.GetOverContent(1);
                                    PdfContentByte pbover = stamper.GetOverContent(1);
                                    pbover.SaveState();
                                    pbover.MoveText(0, 100);
                                    pbover.SetColorFill(BaseColor.WHITE);
                                    pbover.Rectangle(50, pageSize.Height - 23, 300, 23);
                                    pbover.Fill();
                                    pbover.RestoreState();
                                    pbover.BeginText();
                                    //add content to the page using ColumnText
                                    Font font = new Font();
                                    font.Size = 12;

                                    //setting up the X and Y coordinates of the document
                                    int x = 50;
                                    int y = 20;

                                    y = (int)(pageSize.Height - y);

                                    ColumnText.ShowTextAligned(pbover, Element.ALIGN_LEFT, new Phrase(fileNames2[c], font), x, y, 0, 1, 0);
                                }
                                var reader2 = new PdfReader(pa + Path.GetFileNameWithoutExtension(file) + "1.pdf");
                                pdf.AddDocument(reader2);
                                reader.Close();
                                reader2.Close();
                                if (System.IO.File.Exists(pa + Path.GetFileNameWithoutExtension(file) + "1.pdf"))
                                {
                                    //  System.IO.File.Delete(fnameFinal);
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    FileInfo f = new FileInfo(pa + Path.GetFileNameWithoutExtension(file) + "1.pdf");
                                    f.Delete();
                                }
                            }
                            else {
                                pdf.AddDocument(reader);
                                reader.Close();
                            }
                        }


                        else if (ext.ToString().ToLower() == ".png" || ext.ToString().ToLower() == ".jpg" || ext.ToString().ToLower() == ".jpeg" || ext.ToString().ToLower() == ".tif")
                        {
                            string[] Varua = new string[1];
                            Varua[0] = file;
                            var subPath = "~/Documentos/" + IdSol + "/";
                            var Doc = subPath + "Prueba" + DateTime.Now.ToString("dd-MM-yyyy HHmmss") + ".pdf";
                            var DOcURL = System.Web.HttpContext.Current.Server.MapPath(Doc);
                            var RutaPDF = ImagesToPdf(Varua, DOcURL);
                            if (RutaPDF != "")
                            {
                                reader = new PdfReader(RutaPDF);
                                if (!String.IsNullOrEmpty(fileNames2[c]))
                                {
                                    using (PdfStamper stamper = new PdfStamper(reader, new FileStream(pa + Path.GetFileNameWithoutExtension(RutaPDF) + "1.pdf", FileMode.Create)))
                                    {
                                        //select two pages from the original document
                                        reader.SelectPages("1-2");

                                        //gettins the page size in order to substract from the iTextSharp coordinates
                                        var pageSize = reader.GetPageSize(1);

                                        // PdfContentByte from stamper to add content to the pages over the original content
                                        PdfContentByte pbover = stamper.GetOverContent(1);

                                        //add content to the page using ColumnText
                                        Font font = new Font();
                                        font.Size = 15;

                                        //setting up the X and Y coordinates of the document
                                        int x = 50;
                                        int y = 20;

                                        y = (int)(pageSize.Height - y);

                                        ColumnText.ShowTextAligned(pbover, Element.ALIGN_LEFT, new Phrase(fileNames2[c], font), x, y, 0, 1, 0);
                                    }
                                    var reader2 = new PdfReader(pa + Path.GetFileNameWithoutExtension(RutaPDF) + "1.pdf");
                                    pdf.AddDocument(reader2);
                                    reader.Close();
                                    reader2.Close();
                                    if (System.IO.File.Exists(pa + Path.GetFileNameWithoutExtension(RutaPDF) + "1.pdf"))
                                    {
                                        //  System.IO.File.Delete(fnameFinal);
                                        GC.Collect();
                                        GC.WaitForPendingFinalizers();
                                        FileInfo f = new FileInfo(pa + Path.GetFileNameWithoutExtension(RutaPDF) + "1.pdf");
                                        f.Delete();
                                    }
                                    if (System.IO.File.Exists(pa + Path.GetFileNameWithoutExtension(RutaPDF) + ".pdf"))
                                    {
                                        //  System.IO.File.Delete(fnameFinal);
                                        GC.Collect();
                                        GC.WaitForPendingFinalizers();
                                        FileInfo f = new FileInfo(pa + Path.GetFileNameWithoutExtension(RutaPDF) + ".pdf");
                                        f.Delete();
                                    }
                                }
                                else {
                                    pdf.AddDocument(reader);
                                    reader.Close();
                                }

                            }
                            System.IO.File.Delete(RutaPDF);
                        }
                        //else if (ext.ToString().ToLower() == ".docx" || ext.ToString().ToLower() == ".doc")
                        //{
                        //    var Doc = file.Replace(".docx", ".pdf");
                        //    reader = new PdfReader(Doc);






                        //    //  pdf.AddDocument(reader);
                        //    reader.Close();


                        //}
                        c++;
                    }
                    document.Close();
                    pdf.Close();
                }
                catch (Exception e)
                {
                    merged = false;
                    if (reader != null)
                    {
                        reader.Close();
                    }
                }
                finally
                {
                    if (document != null)
                    {
                        document.Close();
                        //pdf.Close();
                    }
                }
            }
            return merged;
        }

        public static string ImagesToPdf(string[] imagepaths, string pdfpath)
        {
            try
            {
                using (var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.LETTER))
                {
                    iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new FileStream(pdfpath, FileMode.Create));

                    doc.Open();
                    foreach (var item in imagepaths)
                    {
                        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(item);
                        if (image.Height > image.Width)
                        {
                            //Maximum height is 800 pixels.
                            float percentage = 0.0f;
                            percentage = 700 / image.Height;
                            image.ScalePercent(percentage * 100);
                        }
                        else
                        {
                            //Maximum width is 600 pixels.
                            float percentage = 0.0f;
                            percentage = 540 / image.Width;
                            image.ScalePercent(percentage * 100);
                        }

                        doc.Add(image);
                    }
                    doc.Close();
                }
                return pdfpath;
            }
            catch (Exception e)
            {
                return "";
            }

        }

        public DataTable ConsultaReporte(string us, string nombre, string hospital, string folio, string noregistroIni, string noregistroFin, string FechaIni, string FechaFin,
           int orden) {

            var Usuario = us;


            var Condiciones = "";// " d.Estatus_ID in (1,2,5) ";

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

            if (nombre != "")
            {
                if (Condiciones.Length > 0) { Condiciones += " and "; }
                Condiciones += " d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno LIKE '%" + nombre + "%'";
            }
            var orderby = " order by um.NombreUnidad ";
            //if (orden > 0)
            //{
            //    if (orden == 1) orderby = "order by um.Codigo,NumRegistro   ";
            //    if (orden == 2) orderby = "order by NumRegistro ";
            //    if (orden == 3) orderby = "order by d.Nombre ";
            //    if (orden == 4) orderby = "order by NumRegistro ";
            //    //if (orden == 4) orderby = "order by d.FechaRegistro";
            //}



            var SelectQuery = "  select NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno, ' ', d.RazonSocial) as Medico," +
                "FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP as DescripcionJerarquia,um.Codigo, d.IdMedico," +
                "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit " +
                   ", umf.NombreUnidad as NombreUnidadT, RFC, TipoPersona_id, Email " +
                "from DatosGeneralesStarStaf as d " +
                "inner join Perfiles as p on p.Perfil_ID = d.Perfil_ID " +
                //"inner join TipoPersona as tp on tp.TipoPersona_ID = d.TipoPersona_id " +
                "inner join UnidadesMedicas as um on um.Id_UnidadMed = d.Id_UnidadMed " +
                      "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                "inner join UsuarioxUmedica as uxm on uxm.Id_UnidadMedica = um.Id_UnidadMed and uxm.UserID='" + Usuario + "'" +
                "inner join Estatus as es on es.Estatus_ID=d.Estatus_ID " +
                "inner join Jerarquia as j on j.Jerarquia_ID=d.Jerarquia_ID";




            if (Condiciones.Length > 0) { SelectQuery += " where"; }
            var Query = " ep.Codigo";
            Query = SelectQuery + Condiciones + orderby;

            return EjectQDt(Query);
        }

        public void EjectQ(string Query)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
                SqlDataAdapter da = new SqlDataAdapter();
                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = Query;
                da.SelectCommand = cmd;
                System.Data.DataTable TablaDatos = new System.Data.DataTable();
                conn.Open();
                da.Fill(TablaDatos);
                conn.Close();
            }
            catch (Exception e)
            {
            }
        }

        public WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse CrearProveedorSAP(int NumReg, int estatus) {
            try
            {
                var proveedor = db.DatosGeneralesStarStaf.Find(NumReg);

                var EspecialidadesXProveedor = (from exp in db.EspecialidadesXSolicitud
                                                where exp.NumRegistro == proveedor.NumRegistro
                                                select exp).ToList();

                WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDOR1 NuevoProveedor = new WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDOR1();


                WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = new WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse();

                string NombreMoral = proveedor.RazonSocial;
                string NombreFisico = string.Concat(proveedor.Nombre, " ", proveedor.ApellidoPaterno, " ", proveedor.ApellidoMaterno);

                WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDOR Cliente = new WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDOR();
                
                var Espe = (from exp in db.EspecialidadesXSolicitud
                            join espe in db.Especialidad on exp.Especialidad_ID equals espe.Especialidad_ID
                            where exp.NumRegistro == proveedor.NumRegistro
                            select espe).ToList();

                foreach (var especialidad in Espe) {

                    Response = new WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse();

                    //Datos proveedor
                    
                    string NombreVerificar = proveedor.TipoPersona_ID == 1 ? NombreFisico : NombreMoral;
                    int NombreLenght = NombreVerificar.Length;
                    int MaxLenght = NombreLenght;
                    if (NombreLenght > 35)
                    {
                        if (NombreLenght > 35 && NombreLenght < 70) 
                        {
                            //proveedor.NombreComercial.Substring(0, 9);
                            NuevoProveedor.NOMPROV1 = NombreVerificar.Substring(0,34);
                            NuevoProveedor.NOMPROV2 = NombreVerificar.Substring(34, MaxLenght-34);
                        }
                        else if (NombreLenght > 70 && NombreLenght < 105)
                        {
                            NuevoProveedor.NOMPROV1 = NombreVerificar.Substring(0, 34);
                            NuevoProveedor.NOMPROV2 = NombreVerificar.Substring(34, 34);
                            NuevoProveedor.NOMPROV3 = NombreVerificar.Substring(68, MaxLenght-68);
                        }
                        else if (NombreLenght >= 105)
                        {
                            NuevoProveedor.NOMPROV1 = NombreVerificar.Substring(0, 34); 
                            NuevoProveedor.NOMPROV2 = NombreVerificar.Substring(34, 34); 
                            NuevoProveedor.NOMPROV3 = NombreVerificar.Substring(68, 34);

                            if (MaxLenght - 102 <= 34) {
                                NuevoProveedor.NOMPROV3 = NombreVerificar.Substring(102, MaxLenght-102);
                            }
                            else { 
                                NuevoProveedor.NOMPROV3 = NombreVerificar.Substring(102, 34);
                            }
                        }
                    }
                    else 
                    {
                        NuevoProveedor.NOMPROV1 = NombreVerificar;
                    }

                    //NuevoProveedor.NOMPROV1 = proveedor.TipoPersona_ID == 1 ? NombreFisico : NombreMoral;
                    NuevoProveedor.RFC = proveedor.RFC;
                    NuevoProveedor.CODPOSTA = proveedor.CodigoPostal;
                    NuevoProveedor.COLONIA = proveedor.Colonia;

                    if (proveedor.NoExt.Length <= 10)
                    {
                        NuevoProveedor.NUMEXTER = proveedor.NoExt;
                    }

                    else 
                    {
                        NuevoProveedor.NUMEXTER = proveedor.NoExt.Substring(0,10);
                    }
                    
                    NuevoProveedor.CALLE = proveedor.Direccion;
                    NuevoProveedor.EMAIL = proveedor.Email;
                    NuevoProveedor.PAIS = (from pa in db.Paises where pa.Pais_ID == proveedor.Pais_ID select pa.Iso).FirstOrDefault();
                    NuevoProveedor.POBLACIO = (from mun in db.Municipio where mun.Municipio_ID == proveedor.Municipio_ID select mun.Descripcion).FirstOrDefault();
                    NuevoProveedor.REGION = (from re in db.Estado where proveedor.Estado_ID == re.Estado_ID select re.Region).FirstOrDefault();
                    NuevoProveedor.RAMO = (from ra in db.Catalogo_Ramos where proveedor.GiroEmpresa == ra.Descripcion select ra.Descripcion).FirstOrDefault();

                    NuevoProveedor.GRUPOCTA = especialidad.GrupoCuentas;
                    NuevoProveedor.ORGCOMPR = especialidad.GrupoCuenta;
                    NuevoProveedor.CTASOCIA = especialidad.CuentaAsociada;
                    NuevoProveedor.GPOTESOR = especialidad.GrupoTesoreria;

                    if (proveedor.TipoPersona_ID == 1) { 
                        NuevoProveedor.PERSOFIS = "X";
                    }

                    NuevoProveedor.CONDPAGO = proveedor.DiasCredito;
                    NuevoProveedor.CONDPAG2 = proveedor.DiasCredito;

                    string BusquedaCrite = "";

                    if (proveedor.TipoPersona_ID == 1)
                    {
                        if (proveedor.Nombre.Length >= 10)
                        {
                            BusquedaCrite = proveedor.Nombre.Substring(0, 9);
                        }
                        else {
                            BusquedaCrite = proveedor.Nombre;
                        }
                    }

                    else if (proveedor.TipoPersona_ID == 2) {
                        if (proveedor.NombreComercial.Length >= 10)
                        {
                            BusquedaCrite = proveedor.NombreComercial.Substring(0, 9);
                        }
                        else
                        {
                            BusquedaCrite = proveedor.NombreComercial;
                        }
                    }

                    NuevoProveedor.BUSQCRI1 = BusquedaCrite;

                    //Datos bancarios
                    NuevoProveedor.TITULARC = (from titu in db.Documento where titu.Catalogo_Documento_ID == 45 && titu.NumRegistro == proveedor.NumRegistro select titu.NombreDocumento).FirstOrDefault();
                    NuevoProveedor.NUMCTABA = (from titu in db.Documento where titu.Catalogo_Documento_ID == 45 && titu.NumRegistro == proveedor.NumRegistro select titu.NumeroDocumento).FirstOrDefault();
                    NuevoProveedor.CODBANCO = (from docu in db.Documento
                                               join ban in db.Banco on docu.GeneroDocumento equals ban.NombreCorto
                                               where docu.NumRegistro == proveedor.NumRegistro && docu.Catalogo_Documento_ID == 45
                                               select ban.CLABE).FirstOrDefault();

                    //Datos estaticos
                    NuevoProveedor.PAISBANC = "MX";
                    NuevoProveedor.MONPEDID = "MXN";
                    NuevoProveedor.VIASPAGO = "T"; //Transferencia bancaria
                    NuevoProveedor.INDUPFAC = "X";
                    NuevoProveedor.SOCIEDAD = "1100"; //ID para star medica


                    //En caso de no tener monto anual usar el monto esperado
                    float cantidadProveedor = 0;
                    string monto = "";

                    if (proveedor.MontoAnual == "" || proveedor.MontoAnual == null) {

                        monto = proveedor.MontoEsperado.Replace("$", "");
                        monto = monto.Replace(",", "");
                    }

                    else {
                        monto = proveedor.MontoAnual.Replace("$","");
                        monto = monto.Replace(",", "");
                    }

                    if (string.IsNullOrEmpty(monto)) {
                        cantidadProveedor = float.Parse(monto);
                    }

                    else { 
                        cantidadProveedor = float.Parse(monto);
                    }

                    //este es el monto de la tabla de especialidad
                    float cantidadEspecialidad = especialidad.MontoEsperado;

                    if (cantidadProveedor >= cantidadEspecialidad){
                        Response = Cliente.CallZFI_WS_CREAR_PROVEEDOR(NuevoProveedor);

                        EspecialidadesXProveedor.Find(x => x.Especialidad_ID.Equals(especialidad.Especialidad_ID)).ProveedorSAP_ID = Response.V_NUM_PROV;

                        db.SaveChanges();
                    }

                }

                return Response;
            }
            catch (Exception e)
            {
                WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse Response = new WSCrearProveedorSAP.ZFI_WS_CREAR_PROVEEDORResponse();
                Response.V_MENSAJE = "Error con al registrar en SAP";
                return Response;
            }
        }


        public string DocFaltantesXid(int id) {
            try
            {
                //var fal = "";

                //var DocumentosCompletos = (from Documento in db.Documento
                //                 where Documento.NumRegistro == id select  Documento).ToList();
                //var DocumentosCatalogo = (from Catalogo in db.Catalogo_Documento select Catalogo).ToList();



                //foreach (Catalogo_Documento Cat in DocumentosCatalogo)
                //{
                //    if (DocumentosCompletos.Where(x=> x.Catalogo_Documento_ID == Cat.Catalogo_Documento_ID).Any())
                //    {
                //        continue;
                //    }
                //    else
                //    {
                //        DocumentosFaltantes += Cat.Documento + ",";
                //    }
                //}

                //DocumentosFaltantes = DocumentosFaltantes.TrimEnd(',');


                //                var sql = " select concat( " +
                //" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro = " + id +
                //" where c.TipoDocumento_ID = 2 and d.completo = 1 FOR XML PATH('')), 1, 2, '') ),','," +
                //" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro = " + id +
                //" where c.TipoDocumento_ID = 2 and d.completo = 2 FOR XML PATH('')),1,2, '') ))";
                //                var r2 = EjectQDt(sql);
                //Documentos adm faltantes
                //var sql = "select c.Documento, d.completo from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =" + id + " where c.TipoDocumento_ID = 2";
                //var r2 = EjectQDt(sql);
                //var ad2 = (from ad in db.Documento
                //           join dc in db.Catalogo_Documento
                //           on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                //           where ad.NumRegistro == id
                //           && dc.TipoDocumento_ID == 1
                //           select new
                //           {
                //               NombreDocumento = dc.Documento + " " + ad.NombreDocumento,
                //               ad.completo
                //           }).ToList();
                //if (r2.Rows.Count > 0)
                //{
                //    for (var h = 0; h < r2.Rows.Count; h++)
                //    {
                //        if (r2.Rows[h].ItemArray[1].ToString() == "1")
                //        {
                //        }
                //        else
                //        {
                //            if (fal != "")
                //                fal += ", ";
                //            fal += r2.Rows[h].ItemArray[0].ToString();


                //        }
                //    }
                //}

                //for (var k = 0; k < ad2.Count; k++)
                //{
                //    if (ad2[k].completo == 1)
                //    {
                //    }
                //    else
                //    {
                //        if (fal != "")
                //            fal += ", ";
                //        fal += ad2[k].NombreDocumento;

                //    }
                //}

                String DocumentosFaltantes = "";

                var usuario = db.DatosGeneralesStarStaf.Find(id);

                List<Catalogo_Documento> catalogoDocumentos = (from CA in db.Catalogo_Documento select CA).ToList();

                //var CopiaDocumento = catalogoDocumentos;
                List<Catalogo_Documento> CopiaDocumento = (from CA in db.Catalogo_Documento select CA).ToList();

                string MontoAnual = usuario.MontoAnual;

                if (MontoAnual == null)
                {
                    MontoAnual = "$0";
                }

                string substring = MontoAnual.Substring(1, MontoAnual.Length - 1);

                Decimal CantidadMontoAnual = System.Convert.ToDecimal(substring);

                //REpse
                Catalogo_Documento REPSE = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(59)).FirstOrDefault();

                CopiaDocumento.Remove(REPSE);


                //Fisica
                if (usuario.TipoPersona_ID == 1)
                {
                    Catalogo_Documento Acta = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(47)).FirstOrDefault();
                    CopiaDocumento.Remove(Acta);
                }

                var espe = (from es in db.EspecialidadesXSolicitud
                            join desc in db.Especialidad on es.Especialidad_ID equals desc.Especialidad_ID
                            where es.NumRegistro == id
                            select desc.Descripcion).ToList();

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
                if (usuario.Tipo_Distribuidor == 1)
                {
                    Catalogo_Documento Carta_Distribuidor = catalogoDocumentos.Where(x => x.Catalogo_Documento_ID.Equals(60)).FirstOrDefault();
                    CopiaDocumento.Remove(Carta_Distribuidor);
                }

                //Remueve Documentos de Certificacion
                //Si el MontoAnual es menor a $100,000.00
                Decimal MontoAnualMinimo = 100000;

                if (CantidadMontoAnual <= MontoAnualMinimo)
                {
                    foreach (var Documento in catalogoDocumentos)
                    {
                        if (Documento.TipoDocumento_ID == 3)
                        {
                            CopiaDocumento.Remove(Documento);
                        }
                    }
                }

                var documentos = (from d in db.Documento
                                  where d.NumRegistro == id
                                  select d).ToList();

                DocumentosFaltantes = "";

                foreach (Catalogo_Documento Cat in CopiaDocumento)
                {
                    if (documentos.Any(x => x.Catalogo_Documento_ID == Cat.Catalogo_Documento_ID))
                    {
                        continue;
                    }
                    else
                    {
                        DocumentosFaltantes += Cat.Documento + ",";
                    }
                    
                }
            

                DocumentosFaltantes = DocumentosFaltantes.TrimEnd(',');









            return DocumentosFaltantes;
                // return fal;
            }
            catch (Exception e)
            {
                return "";
            }
        }

        public string EspecialidadesxId(int id) {
            var Esp = "";
            var sql = " SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
                        "where NumRegistro = " + id + " FOR XML PATH('')),1,2, '') as esp";

            /*var e = db.EspecialidadesXSolicitud.Where(y => y.NumRegistro == id).Select(y => y).ToList();
            foreach (EspecialidadesXSolicitud ex in e)
            {
                if (Esp != "")
                    Esp += ", ";
                Esp += ex.Especialidad.Descripcion + "";
            }*/
            var r = EjectQDt(sql);

            return r.Rows[0][0].ToString();
        }

        public string AsegxId(int id) {
            var Aseg = "";
            //var a = db.Convenio.Where(y => y.NumRegistro == id).Select(y => y).ToList();
            //foreach (Convenio cx in a)
            //{
            //    if (Aseg != "")
            //        Aseg += ", ";
            //    Aseg += cx.Nombre;
            //}
            var sql = " SELECT STUFF( (select  ', ' + nombre from convenio where  NumRegistro=" + id + " FOR XML PATH ('')),1,2, '') as e";
            var r = EjectQDt(sql);

            return r.Rows[0][0].ToString();
            //return Aseg;
        }
    }
    [Serializable]
    public class Encuestas
    {

        public  Gasto  Gasto{ get; set; }
        public Personal Personal { get; set; }
        public Personal Instalaciones { get; set; }
        public Personal InstalacionesPropias { get; set; }

    }
    [Serializable]
    public class Estados
    {
        public string Importe { get; set; }
        public string Porcentaje { get; set; }
}
    [Serializable]
    public class Gasto
    {
        public string Aplica;
        public string Observaciones;
    }
    [Serializable]
    public class Personal
    {
        public string Aplica;
        public string Observaciones;
    }
    [Serializable]
    public class Instalaciones
    {
        public string Aplica;
        public string Observaciones;
    }
    [Serializable]
    public class InstalacionesPropias
    {
        public string Aplica;
        public string Observaciones;
    }


}
