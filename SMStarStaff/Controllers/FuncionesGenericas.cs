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
            var mensaje = db.MensajesCorreos.Where(x => x.Estatus_ID == status).Select(x=> x.Mensaje).FirstOrDefault();
            //if (status == 5 || status == 7) {
            //    cuerpo = "<br>La solicitud ha sido rechazada :<br><br>";
            //}
            //else {
                cuerpo = "<br>"+mensaje+"<br><br>";
                
           // }
            string rfc = (from r in db.Documento where r.Catalogo_Documento_ID == 11 && r.NumRegistro== solicitud select (r.NombreDocumento != null ? r.NombreDocumento : "")).FirstOrDefault();
            string curp = (from r in db.Documento where r.Catalogo_Documento_ID == 12 && r.NumRegistro == solicitud select (r.NombreDocumento != null ? r.NombreDocumento : "")).FirstOrDefault();
            cuerpo = cuerpo + "<table style='width:90%;border: 1px solid #ddd;'> " +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Solicitud</th><td style='border: 1px solid #ddd'>" + sol.folio + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>CeSa</th><td style='border: 1px solid #ddd'>" + sol.UnidadesMedicas.NombreUnidad + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Nombre</th><td style='border: 1px solid #ddd'>" + sol.Nombre + " " +sol.ApellidoPaterno+" "+sol.ApellidoMaterno + "</td> </tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>RFC</th><td style='border: 1px solid #ddd'>" + (rfc!=null? rfc.ToUpper():"") + " </td></tr>" +
                "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>CURP</th><td style='border: 1px solid #ddd'>" + (curp!=null?curp.ToUpper():"") + " </td></tr>" +
            "<tr><th style='border: 1px solid #ddd;background:#74B6B8;text-align: left;'>Especialidades</th><td style='border: 1px solid #ddd'><ul>";

            foreach (var item in esp) {
                cuerpo = cuerpo +"<li>" +item.Especialidad.Descripcion + "</li>";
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

            
            var  Confcorreos= ((from c in db.ConfiguracionCorreos
                       where c.Estatus_ID == sol.Estatus_ID && c.Activo==1 && c.Id_UnidadMedica== sol.Id_UnidadMed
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


        public void btnGeneratePDFFile(int IdSol, string p,string pi)
        {
            try
            {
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

                //datosgenerales
                var datosG = db.DatosGeneralesStarStaf.Find(IdSol);


                string imagePath =pi+ "\\logo-small.png";
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imagePath);
                img.Alignment = Element.ALIGN_LEFT;
                img.ScaleToFit(180f, 250f);

                doc.Add(img);
                float[] headers = { 20, 20, 30, 30 }; //Header Widths  
                tableLayout.SetWidths(headers); //Set the pdf headers  
                
                tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
                                                   //Add Title to the PDF file at the top  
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
                    BackgroundColor=BaseColor.LIGHT_GRAY,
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
                AddCellToBody(tableLayout,(datosG.Estado!=null? datosG.Estado.Descripcion:""));
                AddCellToHeader(tableLayout, "C.P.");
                AddCellToBody(tableLayout, datosG.CodigoPostal);
                AddCellToHeader(tableLayout, "Municipio");
                AddCellToBody(tableLayout, (datosG.Municipio!=null? datosG.Municipio.Descripcion:""));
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
                foreach(var item in esp)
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
                    AddCellToBody(tableLayout, item.Fecha+" / "+db.Estatus.Where(x=> x.Estatus_ID==item.status).Select(x=>x.Descripcion).FirstOrDefault() +" / " + item.Comentario);
                }


                tableLayout.AddCell(new PdfPCell(new Phrase("Datos de Documentos Anexos  ", new Font(Font.FontFamily.COURIER, 15, 1, BaseColor.BLACK)))
                {
                    Colspan = 4,
                    Border = 0,
                    PaddingBottom = 10,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });

                doc.Add(tableLayout);
                var docs = db.Documento.Where(x => x.NumRegistro == datosG.NumRegistro &&  (!string.IsNullOrEmpty( x.NombreOriginal) || (!string.IsNullOrEmpty(x.NombreOriginal) && !string.IsNullOrEmpty(x.NombreOriginalVerifica)))).Select(x => x.Documento_ID).ToList();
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
                    tableLayout.AddCell(new PdfPCell(new Phrase(datosG.CatDocumento.Documento+" "+db.Especialidad.Where(x=> x.Especialidad_ID==datosG.idEspecialidad).Select(x=> x.Descripcion).FirstOrDefault(), new Font(Font.NORMAL, 13, 1, BaseColor.WHITE)))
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
                else{ 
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
                AddCellToBody(tableLayout, (datosG.ifePass != 0 ? (datosG.ifePass == 1 ? "INE" : "Pasaporte") : datosG.NombreDocumento) );
                cont++;
                AddCellToHeader(tableLayout, "Nombre del archivo");
                AddCellToBody(tableLayout,( datosG.NombreOriginal));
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
                    AddCellToBody(tableLayout, db.ConsejoEspecialidad.Where(x=> x.ConsejoEspecialidad_ID==idc).Select(x=> x.Descripcion).FirstOrDefault());
                    cont++;
                }
                //Institución IniVig
                if (datosG.CatDocumento.FechaInicioVig && datosG.InicioVigencia!=null)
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
                if (datosG.CatDocumento.FechaFinVig && datosG.FinVigencia!=null)
                {
                    AddCellToHeader(tableLayout, "Fin Vigencia");
                    AddCellToBody(tableLayout, datosG.FinVigencia.Value.ToShortDateString());
                    cont++;
                }
                //Institución FechaNacimiento
                if (datosG.CatDocumento.FechaNacimiento && datosG.FechaNacimiento!=null)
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
                    AddCellToBody(tableLayout,"");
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
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.NORMAL,8,Font.BOLD,BaseColor.BLACK)))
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
                        DocsComp.Add(pa + File.Documento_ID.ToString() + ext);
                    }
                    if (File.NombreOriginalVerifica != "")
                    {
                        fname = File.NombreOriginalVerifica;
                        ext = Path.GetExtension(fname);
                        if (System.IO.File.Exists(pa + File.Documento_ID.ToString() + 'v' + ext))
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
                            DocsComp.Add(pa + File.Documento_ID.ToString() + 'v' + ext);
                        }
                    }
                }

                if (System.IO.File.Exists(fnameFinal))
                {
                    System.IO.File.Delete(fnameFinal);
                }

                MergePDFs(idsol, DocsComp, DocsComp2, fnameFinal,pa);

                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }

        public string SaveMultiplesFiles(int IdSol, string fnameFinal,string pa,string pi)
        {
            try
            {
                List <String> DocsComp = new List<String>();
                List<String> DocsComp2 = new List<String>();
                var files = (from f in db.Documento where f.NumRegistro == IdSol && (f.NombreOriginal != "" || f.NombreOriginalVerifica != "" ) select f).ToList();
                btnGeneratePDFFile(IdSol, pa + "Datos" + IdSol.ToString() + ".pdf",pi);
                DocsComp.Add(pa + "Datos"+ IdSol.ToString() + ".pdf");
                DocsComp2.Add("");
                //MergePDFs(IdSol, DocsComp, fnameFinal);
                foreach (var File in files)
                {
                    string fname="";
                    string ext = "";
                    fname = File.NombreOriginal;
                    ext = Path.GetExtension(fname);
                    if (System.IO.File.Exists(pa + File.Documento_ID.ToString() + ext))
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
                        else { DocsComp2.Add( File.CatDocumento.Documento); }
                        DocsComp.Add(pa + File.Documento_ID.ToString() + ext);
                    }
                    if (File.NombreOriginalVerifica != "")
                    {
                        fname = File.NombreOriginalVerifica;
                        ext = Path.GetExtension(fname);
                        if (System.IO.File.Exists(pa + File.Documento_ID.ToString() + 'v' + ext))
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
                                DocsComp2.Add( File.CatDocumento.Documento);
                            }
                            DocsComp.Add(pa + File.Documento_ID.ToString() + 'v' + ext);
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

                MergePDFs(IdSol,DocsComp, DocsComp2, fnameFinal,pa);
               
                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }


        

        public static bool MergePDFs(int IdSol,IEnumerable<string> fileNames, List<string> fileNames2, string targetPdf,string pa)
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
                                    pbover.Rectangle(50, pageSize.Height-23, 300, 23);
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

                                    ColumnText.ShowTextAligned(pbover, Element.ALIGN_LEFT   , new Phrase(fileNames2[c], font), x, y, 0,1,0);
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

                                        ColumnText.ShowTextAligned(pbover, Element.ALIGN_LEFT, new Phrase(fileNames2[c], font), x, y, 0,1,0);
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

        public DataTable ConsultaReporte(string us,string nombre, string hospital, string folio, string noregistroIni, string noregistroFin, string FechaIni, string FechaFin,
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



            var SelectQuery = "  select NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno) as Medico,FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro,um.NombreUnidad," +
                "p.Descripcion_Perfil, d.Estatus_ID ,es.Descripcion as estatus,j.ValorSAP as DescripcionJerarquia,um.Codigo, d.IdMedico," +
                "isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit " +
                   ", umf.NombreUnidad as NombreUnidadT " +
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

            return  EjectQDt(Query);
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

        public string DocFaltantesXid(int id) {
            try
            {
                var fal = "";

                var sql = " select concat( "+
" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro = "+ id+
" where c.TipoDocumento_ID = 2 and d.completo = 1 FOR XML PATH('')), 1, 2, '') ),','," +
" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro = " + id +
" where c.TipoDocumento_ID = 2 and d.completo = 2 FOR XML PATH('')),1,2, '') ))";
                var r2 = EjectQDt(sql);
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
                return r2.Rows[0][0].ToString();
               // return fal;
            }
            catch (Exception e)
            {
                return "";
            }
        }

        public string EspecialidadesxId(int id) {
            var Esp = "";
            var sql = " SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id "+
                        "where NumRegistro = "+id +" FOR XML PATH('')),1,2, '') as esp";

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
            var sql = " SELECT STUFF( (select  ', ' + nombre from convenio where  NumRegistro="+id+" FOR XML PATH ('')),1,2, '') as e";
            var r = EjectQDt(sql);

            return r.Rows[0][0].ToString();
            //return Aseg;
        }
    }
}
