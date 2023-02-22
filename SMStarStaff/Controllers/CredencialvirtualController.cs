using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;
using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;


namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class CredencialvirtualController : Controller
    {
        // GET: Credencialvirtual
        private ApplicationDbContext db = new ApplicationDbContext();
        public FuncionesGenericas FN = new FuncionesGenericas();
        public ActionResult Index()
        {
            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();


            ViewBag.UniMed = UniMed;

            ViewBag.Est = est;
            return View();
        }
        public ActionResult IndexP()
        {
            Session["FnombreE"] = "";
            Session["FhospitalE"] = "";
            Session["FnoIniE"] = "";
            Session["FnoFinE"] = "";
            Session["FfIniE"] = "";
            Session["FfFniE"] = "";
            Session["FordenE"] = "";

            Session["Fhospital"] = "";
            Session["Fpermisos"] = "";

            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            var est = db.Estatus.ToList();

            ViewBag.UniMed = UniMed;

            ViewBag.Est = est;
            return PartialView("Index");
        }

        public ActionResult Consulta(string nombre, string hospital, string noregistroIni, string noregistroFin, string FechaIni,
                                   string FechaFin, string orden, string hospitalT, int permisos)
        {
            try
            {
                List<SolMed> medicos = new List<SolMed>();
                Session["FnombreE"] = nombre;
                Session["FhospitalE"] = hospital;
                Session["FnoIniE"] = noregistroIni;
                Session["FnoFinE"] = noregistroFin;
                Session["FfIniE"] = FechaIni;
                Session["FfFniE"] = FechaFin;
                Session["FordenE"] = orden;

                Session["Fhospital"] = hospitalT;
                Session["Fpermisos"] = orden;

                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();

                var Condiciones = "";// " d.Estatus_ID in (1,2,5) ";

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
                var orderby = " order by NumRegistro ";
                if (orden != "0")
                {
                    if (orden == "1") orderby = "order by um.Codigo,NumRegistro   ";
                    if (orden == "2") orderby = "order by NumRegistro ";
                    if (orden == "3") orderby = "order by  d.Nombre ";
                    if (orden == "4") orderby = "order by NumRegistro ";
                    //if (orden == 4) orderby = "order by d.FechaRegistro";
                }

                var sql = " select d.IdMedico, es.Descripcion, um.NombreUnidad, " +
                            " CONCAT(d.Nombre,' ', d.ApellidoPaterno,+' '+d.ApellidoMaterno) as nombre, " +
                            " isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit " +
                            " , d.NumRegistro " +
                               ", umf.NombreUnidad as NombreUnidadT,j.ValorSAP " +
                            " from DatosGeneralesStarStaf d " +
                            " inner " +
                            " join UnidadesMedicas um " +
                            " on um.Id_UnidadMed = d.Id_UnidadMed " +
                               "left join UnidadesMedicas as umf on umf.Id_UnidadMed = d.UnidadTerminoRegistro  " +
                                     "inner join Jerarquia as j on j.Jerarquia_ID = d.Jerarquia_ID " +
                            " inner " +
                            " join Estatus es " +
                            " on es.Estatus_ID = d.Estatus_ID";

                if (Condiciones.Length > 0) { sql += " where"; }
                var Query = " ";
                Query = sql + Condiciones + orderby;

                var result = FN.EjectQDt(Query);
                if (result.Rows.Count > 0)
                {
                    for (int x = 0; x < result.Rows.Count; x++)
                    {
                        //sacamos el total de documentos adm faltantes
                        int numRegistro = Convert.ToInt32(result.Rows[x].ItemArray[5].ToString());
                        var ad1 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro == numRegistro
                                   && dc.TipoDocumento_ID == 2
                                   && ad.completo == 1
                                   select ad.NombreDocumento).ToList();

                        //sacamos el numero de documentos legales faltantes
                        var ad2 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro == numRegistro
                                   && dc.TipoDocumento_ID == 1
                                   && ad.completo == 0
                                   select ad).ToList();

                        /*var ad3 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro == numRegistro
                                   && ad.QuienVerifica != null
                                   select ad).ToList();*/
                        var sqlad3 = "select * from Documento d inner join Catalogo_Documento cd on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID where d.NumRegistro=" + numRegistro + " and d.QuienVerifica is not null";
                        var r3 = FN.EjectQDt(sqlad3);

                        var status = "En Trámite";

                        SolMed s1 = new SolMed();
                        s1.IdMed = result.Rows[x].ItemArray[0].ToString();

                        s1.Unidad = result.Rows[x].ItemArray[2].ToString();
                        s1.Nombre = result.Rows[x].ItemArray[3].ToString();
                        s1.Titulos = result.Rows[x].ItemArray[4].ToString();
                        s1.DocAdm = 8 - ad1.Count();
                        s1.DocLeg = ad2.Count();
                        if (s1.DocAdm == 0 && s1.DocLeg == 0)
                            status = "Completa";
                        s1.Status = status;
                        //s1.Vof = ad3.Count();
                        s1.Vof = r3.Rows.Count;
                        s1.Reg = numRegistro;
                        s1.NombreUnidadT = result.Rows[x].ItemArray[6].ToString();
                        s1.DescripcionJerarquia = result.Rows[x].ItemArray[7].ToString();
                        medicos.Add(s1);
                    }

                }

                var resul = new { DC = jsonSerialiser.Serialize(medicos) };
                return Json(resul, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Error = e.Message + "--ERROR JAi--" });
            }
        }
        //public ActionResult codigo(int[] ids, int bandera)
        //{
        //    try
        //    {
        //        if (bandera == 0)// envio de correo
        //        {

        //            foreach (int x in ids)
        //            {
        //                DatosGeneralesStarStaf d = db.DatosGeneralesStarStaf.Find(x);
        //                d.CredencialGenerada = 1;
        //                //db.Entry(d).State = entityState.Modified;                      

        //                db.Entry(d).State = EntityState.Modified;
        //                db.SaveChanges();
        //            }
        //            var mensaje = "Correo";
        //            var re = new { R = 1,mensaje };
        //            //return Json(new { R = 1, N = nfecha });
        //            return Json(re, JsonRequestBehavior.AllowGet);

        //        }
        //        else {
        //            foreach (int x in ids)
        //            {
        //                DatosGeneralesStarStaf d = db.DatosGeneralesStarStaf.Find(x);
        //                d.CredencialGenerada = 1;
        //                //db.Entry(d).State = entityState.Modified;                      

        //                db.Entry(d).State = EntityState.Modified;
        //                db.SaveChanges();
        //            }
        //            var mensaje = "Descargar";
        //            var re = new { R = 2, mensaje };
        //            //return Json(new { R = 1, N = nfecha });
        //            return Json(re, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return Json(new { Error = e.Message, R = 0 });
        //    }


        //}

        public ActionResult SendMail(List<int> Ids )
        {
            try
            {
                var Res =  GetDGS_rpdf(Ids,1);
                foreach (var item in Res) {
                    if (!string.IsNullOrEmpty(item.Email)){
                        List<string> mails = new List<string> { item.Email };
                        FN.SendMail("<strong>"+item.Sexo+" " + item.Doctor + "</strong> <br> <label>Presente</label> <br/><br/> <label>Por este medio nos permitimos enviarle su <b>ID Star Staff</b> el cual lo identifica como médico <b>CREDENCIALIZADO</b> en toda la constelación de <b>Hospitales Star Médica.</b></label>", mails, "", "Credencial virtual", item.UrlPdf);
                    }
                }
                return Json(new { R = 1,  Res });
            }
            catch (Exception e)
            {
                return Json(new { R = 0 });
            }
        }


        public ActionResult PdfDownload(List<int> Ids)
        {
            try
            {
                var Res =  GetDGS_rpdf(Ids,2);
                return Json(new { R = 1, Res });
            }
            catch(Exception e)
            {
                return Json(new { R = 0 });
            }
        }

        public List<PdfUs> GetDGS_rpdf(List<int> Ids, int Op)
        {
            List<PdfUs> pu = new List<PdfUs>();
            try
            {
                var Dgs =  db.DatosGeneralesStarStaf.Where(x => Ids.Contains(x.NumRegistro)).ToList();
                foreach(var item in Dgs)
                {
                    var Resp = GeneraCred(item, Op);
                    if (Resp.UrlPdf != null)
                        pu.Add(Resp);
                }
                return pu;
            }
            catch (Exception e)
            {
              
            }
            return pu;
        }



       public PdfUs GeneraCred(DatosGeneralesStarStaf dg, int Op)
        {
            List<int> Ign = new List<int> { 126, 127, 128 };

            var pref = "";
            var pref2 = "";
            if (dg.Sexo == "H")
            {
                pref = "Dr. ";
                pref2 = "Estimado Dr. ";
            }
            else {
                pref = "Dra. ";
                pref2 = "Estimada Dra. ";
            } 

            var NombreC = dg.Nombre+" " +  dg.ApellidoPaterno +" "+ dg.ApellidoMaterno;
            var splitNom = NombreC.Split(' ');
            var NombreModif = "";
            foreach(var item in splitNom)
            {
                if (!string.IsNullOrEmpty(NombreModif))
                    NombreModif += " ";

                NombreModif += UppercaseFirst(item);
            }
            var Especialidades = "";
            var Espe = db.EspecialidadesXSolicitud.Where(x => x.NumRegistro == dg.NumRegistro).ToList();
            if(Espe.Count > 1)
            {
                foreach(var item in Espe)
                {
                    if (!Ign.Contains(item.Especialidad_ID))
                    {
                        Especialidades = item.Especialidad.Descripcion;
                        break;
                    }
                }
                if(string.IsNullOrEmpty(Especialidades))
                    Especialidades = Espe[2].Especialidad.Descripcion;
            }
            else if(Espe.Count == 1)
            {
                Especialidades = Espe[0].Especialidad.Descripcion;
            }
            //foreach(var item in Espe)
            //{
            //    if (Especialidades != "")
            //        Especialidades += ", ";

            //    Especialidades += item.Especialidad.Descripcion;
            //}
            PdfUs p = new PdfUs();
            try
            {
                string path = System.Web.HttpContext.Current.Server.MapPath("~/Archivos/Credenciales/"+ dg.NumRegistro+"/");
                Directory.CreateDirectory(path);
                var pdfNamex = dg.IdMedico;
                var docName = path + pdfNamex + ".pdf";

                    var x = 1;
                    if (System.IO.File.Exists(docName))
                    {
                        try
                        {
                            System.IO.File.Delete(docName);
                        }catch(Exception e)
                        {
                            for (var x2 = 0; x2 < x; x2++)
                            {
                                docName = Path.Combine(path, pdfNamex + "_" + x2 + ".pdf");
                                if (System.IO.File.Exists(docName))
                                {
                                    x++;
                                }
                            }
                        }
                        
                    }

               

                //Response.ContentType = "application/pdf";
                //Response.AddHeader("content-disposition", "attachment;filename="+ docName);
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                string imageFilePath = System.Web.HttpContext.Current.Server.MapPath("~/images/im_gris2.png");
                iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(imageFilePath);

                // Page site and margin left, right, top, bottom is defined
                Document pdfDoc = new Document(PageSize.LETTER, 70f, 50f, 50f, 0f);

                //Resize image depend upon your need
                //For give the size to image
                jpg.ScaleToFit(550, 500);

                //If you want to choose image as background then,

                jpg.Alignment = iTextSharp.text.Image.ALIGN_TOP;

                //If you want to give absolute/specified fix position to image.
                jpg.SetAbsolutePosition(30, 450);
                PdfWriter writer  = PdfWriter.GetInstance(pdfDoc, new FileStream(docName, FileMode.Create));
                pdfDoc.Open();
                pdfDoc.NewPage();
                pdfDoc.Add(jpg);
                Paragraph paragraph = new Paragraph("");
                pdfDoc.Add(paragraph);
                var logostar = System.Web.HttpContext.Current.Server.MapPath("~/images/logoc.png");
                iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logostar);
                logo.ScalePercent(20f);
                pdfDoc.Add(logo);

                ////BaseFont bf = BaseFont.CreateFont( BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.EMBEDDED);
                ////BaseFont bf2 = BaseFont.CreateFont( BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.EMBEDDED);
                var FontColour = new BaseColor(160, 146, 133);
                var HELVETICA20 = FontFactory.GetFont("HELVETICA", 17, BaseColor.WHITE);
                var HELVETICA10 = FontFactory.GetFont("HELVETICA", 8, iTextSharp.text.Font.ITALIC, BaseColor.WHITE);
                var HELVETICABold30 = FontFactory.GetFont("HELVETICA_BOLD", 23,1, BaseColor.WHITE);
                var HELVETICA30 = FontFactory.GetFont("HELVETICA", 21,0, BaseColor.WHITE);
                var HELVETICA30X2 = FontFactory.GetFont("HELVETICA", 21,0, FontColour);

                //Font font = new Font(bf, 30 );
                //Font font3 = new Font(bf, 20);
                //Font font2 = new Font(bf2, 30 );


                PdfPTable table = new PdfPTable(3);
                table.SpacingBefore =15;
                table.WidthPercentage = 100;
                float[] widths = new float[] { 70, 10, 20};
                table.SetWidths(widths);
                table.DefaultCell.Border = 0;
                 var s1=new Chunk("Credencial Virtual", HELVETICA30X2);
                var s2= new Chunk(" Star Staff", HELVETICA30);

                var phrase = new Phrase(s1);
                phrase.Add(s2);
                var cell = new PdfPCell(phrase);
                //var cell = new PdfPCell(new Phrase(0, "", HELVETICA30X2))
                //{ 
                //    PaddingTop= 10f,
                //    FixedHeight = 40f,
                //    Padding = 5,
                //    Border = PdfPCell.NO_BORDER
                //};
                
                cell.PaddingTop=10f;
                cell.FixedHeight = 40F;
                cell.Padding = 5;
                cell.Border = PdfPCell.NO_BORDER;
                table.AddCell(cell);

                //table.AddCell("Star Staff");
               // var cell2 = new PdfPCell(new Phrase(0, "Star Staff", HELVETICA30))
                var cell2 = new PdfPCell(new Phrase(0, "", HELVETICA30))
                {
                    Colspan = 2,
                    FixedHeight = 40f,
                    PaddingBottom = 5,
                    PaddingTop = 5,
                    Border = PdfPCell.NO_BORDER
                };
                table.AddCell(cell2);




                var cell4 = new PdfPCell(new Phrase(0, pref + NombreModif, HELVETICABold30))
                {
                    Colspan = 3,
                    Border = PdfPCell.NO_BORDER
                };
                table.AddCell(cell4);

                var cell5 = new PdfPCell(new Phrase(0, Especialidades, HELVETICA20))
                {
                    Colspan = 3,
                    Border = PdfPCell.NO_BORDER
                };
                table.AddCell(cell5);

              
                var cell6 = new PdfPCell(new Phrase(0, "ID " + dg.IdMedico, HELVETICA20))
                {
                    FixedHeight = 25f,
                    Colspan = 3,
                    Border = PdfPCell.NO_BORDER
                };
                table.AddCell(cell6);
                var cell66 = new PdfPCell(new Phrase(0, "", HELVETICA20))
                {
                    FixedHeight = 10f,
                    Colspan = 3,
                    Border = PdfPCell.NO_BORDER
                };
                table.AddCell(cell66);

                var cell7 = new PdfPCell(new Phrase(10, "En mi calidad de médico en el ejercicio independiente de mi profesión y especialidad me obligo a cumplir con las disposiciones éticas y legales que regulan mi práctica médica y asumir cualquier responsabilidad que derive de la misma, reconociendo que, cómo médico independiente, no existirá relación laboral, de sociedad, ni dependencia de tipo profesional o económica ni de ninguna otra naturaleza con Star Médica, S.A de C.V. y/o cualquiera de sus empresas filiales y/o subsidiarias.", HELVETICA10))
                {
                    Colspan = 2,
                    Border = PdfPCell.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_JUSTIFIED,
                    VerticalAlignment = Element.ALIGN_TOP
                };
                cell7.SetLeading(1.2f,1.2f);

                table.AddCell(cell7);
                //cell2.BorderColor = BaseColor.WHITE;
                //cell2.BackgroundColor = new BaseColor(233, 240, 242);
                var strQr = dg.IdMedico + "-" + NombreModif + "-"+ Especialidades;
                strQr = strQr.PadLeft(150 - strQr.Length, '-');
                
                QRCodeGenerator qrGenerator = new QRCodeGenerator();


                //QRCodeData qrCodeData = qrGenerator.CreateQrCode(dg.IdMedico+"-"+ NombreModif + "-", QRCodeGenerator.ECCLevel.Q);
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(strQr, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode =  new QRCode(qrCodeData);
                System.Drawing.Image qrCodeImage = qrCode.GetGraphic(1, Color.Black, Color.White, false); //
                byte[] arr = ToByteArray(qrCodeImage, System.Drawing.Imaging.ImageFormat.Jpeg);
                iTextSharp.text.Image pdfImage = iTextSharp.text.Image.GetInstance(arr);
                //pdfImage.ScalePercent(50f);
                var cell8 = new PdfPCell(pdfImage)
                {
                    
                    Padding = 5,
                    PaddingLeft = 20,
                    Border = PdfPCell.NO_BORDER,
                };
                table.AddCell(cell8);


                pdfDoc.Add(table);

                pdfDoc.Close();

                //Response.Write(pdfDoc);

                //Response.End();
                var msgbit = "";
                if (Op == 2)
                {
                    p.UrlPdf = "../Archivos/Credenciales/" + dg.NumRegistro + "/" + pdfNamex + ".pdf";
                    msgbit = "Credencial generada para descarga.";
                }
                else
                {
                    p.UrlPdf = System.Web.HttpContext.Current.Server.MapPath("~/Archivos/Credenciales/" + dg.NumRegistro + "/" + pdfNamex + ".pdf");
                    msgbit = "Credencial enviada por correo.";
                }
                p.Email = dg.Email;
                p.Doctor = NombreModif;
                p.Sexo = pref2;

                dg.CredencialGenerada = 1;
                db.Entry(dg).State = EntityState.Modified;
                db.SaveChanges();


                var cx = new Bitcomentarios();
                cx.NumRegsitro = dg.NumRegistro;
                cx.UserID = (System.Web.HttpContext.Current.Session !=null ? System.Web.HttpContext.Current.Session["UserID"].ToString() : "8162cfa5-68ed-4cec-b237-ae97e2f14b0e");
                cx.Comentario = msgbit;
                cx.NumRegsitro = dg.NumRegistro;
                cx.JerarquiaID = dg.Jerarquia_ID;
                cx.status = dg.Estatus_ID;
                cx.Fecha = DateTime.Now;
                /*db.Entry(c).State = EntityState.Added;
                db.SaveChanges();*/
                db.Bitcomentarios.Add(cx);
                db.SaveChanges();

                return p;
            }
            catch(Exception e)
            {
                return p;
            }
        }

        public byte[] ToByteArray(System.Drawing.Image image, ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, format);
                return ms.ToArray();
            }
        }

        public ActionResult CreaLayout(int[] ids)
        {
            try
            {
                string nombre = "layoutmedicos";
                string filePath = string.Empty;
                string path = Server.MapPath("~/Layout/");

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                filePath = path + Path.GetFileName(nombre + ".txt");
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                using (FileStream fs = System.IO.File.Create(filePath)) { }

                foreach (int x in ids)
                {
                    var line = "";


                    line = linea(x);

                    using (StreamWriter sw = System.IO.File.AppendText(filePath))
                    {

                        sw.WriteLine(line);
                    }
                }
                var nfecha = DateTime.Now.ToString("ddMMyyyy");
                var re = new { R = 1, N = nfecha };
                //return Json(new { R = 1, N = nfecha });
                return Json(re, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Error = e.Message, R = 0 });
            }


        }

        

        public String linea(int x)
        {
            var line = "";
            var aux = "";
            var d = (from d1 in db.DatosGeneralesStarStaf where d1.NumRegistro == x select d1).FirstOrDefault();
            aux = d.IdMedico.Replace(" ", "");
            line = line + aux + "\t";//1- idMedico
            if (d.Sexo == "H")
            {
                line = line + "SR";
            }
            else if (d.Sexo == "F")
            {
                line = line + "SRA";
            }
            else
            {
                line = line + "SR";
            }
            line = line + "\t";//2-tratam

            var ap = d.ApellidoPaterno + " " + d.ApellidoMaterno;
            ap = ap.ToUpper();
            if (ap.Length > 35)
                ap = ap.Substring(0, 34);
            line = line + ap + "\t";//3-apellidos
            var n = d.Nombre;
            if (n.Length > 35)
                n = n.Substring(0, 34);
            line = line + n.ToUpper() + "\t";//4-nombre

            aux = d.FechaNacimiento.ToString("ddMMyyyy");
            line = line + aux + "\t";//5-Fecha de nac

            if (d.Sexo == "H")
            {
                line = line + "H";
            }
            else if (d.Sexo == "F")
            {
                line = line + "M";
            }
            line = line + "\t";//6-sexo

            line = line + "DR.\t";//7-titulo

            if (ap.Length > 12)
                ap = ap.Substring(0, 11);
            line = line + ap + "\t";//8-nombre breve

            line = line + "\t";//9-especialidad, dice que va solo el tab
            line = line + "\t";//10- prefijo campo que no se ocupa va con el tabulador

            aux = d.Direccion + " " + d.Colonia;
            if (aux.Length > 40)
                aux = aux.Substring(0, 39);
            line = line + aux + "\t";//11-Calle/N°

            line = line + "MX\t";//12-Pais

            line = line + d.CodigoPostal + "\t"; //13-Codigo Postal

            aux = d.Ciudad;
            if (aux.Length > 40)
                aux = aux.Substring(0, 39);
            line = line + aux + "\t";//14 ciudad/poblacion

            if (d.Estado != null)
            {
                aux = d.Estado.Descripcion;
                if (aux.Length > 40)
                    aux = aux.Substring(0, 39);
                line = line + aux + "\t";//15-distrito----estado
            }
            else
            {
                line = line + "\t";//15-distrito----estado null
            }

            aux = "";
            if (d.Estado != null)
            {
                aux = d.Estado.Region;
            }
            line = line + aux + "\t";//16-Region del estado


            line = line + "\t"; //17- no se ocupa

            line = line + "\t";//18 no se ocupa

            line = line + "\t";//19 no se ocupa

            aux = d.TelCasa;
            if (aux.Length > 10)
                aux = aux.Substring(0, 9);
            line = line + aux + "\t";//20-telefono de casa

            aux = d.TelCelular;
            if (aux.Length > 10)
                aux = aux.Substring(0, 9);
            line = line + aux + "\t";//21-telefono celular

            aux = d.Email;
            line = line + aux + "\t";//22-email

            line = line + "ES\t";//23-idioma

            line = line + "STARMEDICA\t";//24-no int/ext

            aux = d.Comentarios;
            if (aux.Length > 50)
                aux = aux.Substring(0, 47);
            line = line + aux + "\t";//25-Comentarios

            line = line + "X\t";//26- Medico solo va X

            line = line + "X\t";//27- Med. ext. solo va X

            line = line + "\t";//28- Empleado

            line = line + "\t";//29- Enfermero

            line = line + d.Jerarquia.idSAP.ToString() + "\t"; //"Z1\t";//30- Jer line = line + "Z1\t";//30- Jer

            aux = DateTime.Now.ToString("ddMMyyyy");
            line = line + aux + "\t";//31 Validez de

            line = line + "\t";//32- rango ant

            line = line + "\t";//33- Acreditado

            line = line + "X\t";//34- Autoriz ext.

            //numero de cedula de la primera especialidad que se encuentre, diferente a medico general id 128
            var esp = (from es in db.EspecialidadesXSolicitud where es.NumRegistro == d.NumRegistro && es.Especialidad_ID != 128 select es).FirstOrDefault();
            aux = "";
            if (esp != null)
            {
                var aux2 = (from d2 in db.Documento
                            where d2.NumRegistro == d.NumRegistro
                            && d2.idEspecialidad == esp.Especialidad_ID
                            select d2).FirstOrDefault();
                if (aux2.NumeroDocumento != null)
                    aux = aux2.NumeroDocumento;
                if (aux.Length > 12)
                    aux = aux.Substring(0, 11);

            }
            else
            {
                aux = "";
            }
            line = line + aux + "\t";//35- numero de celuda de la primera especialidad

            var esp3 = (from e1 in db.EspecialidadesXSolicitud where e1.NumRegistro == d.NumRegistro select e1).ToList();
            aux = "";
            foreach (EspecialidadesXSolicitud k in esp3)
            {
                if (aux != "")
                    aux = aux + ",";
                var su = 600 + k.Especialidad_ID;
                aux = aux + su;
            }

            line = line + aux + "\t";//36- Numero de especialidad,,,,,,,QUEDA PENDIENTE.

            line = line + "1\t";//37-Tp especialista

            var con = (from c1 in db.Convenio where c1.NumRegistro == d.NumRegistro select c1).ToList();
            aux = "";
            foreach (Convenio xc in con)
            {
                if (aux != "")
                    aux = aux + ",";
                aux = aux + xc.NumAseguradora;
            }
            line = line + aux + "";//38- RFC.
            return line;
        }

        public class SolMed
        {
            public string IdMed { set; get; }
            public string Status { set; get; }
            public string Unidad { set; get; }
            public string NombreUnidadT { set; get; }
            public string Nombre { set; get; }
            public string DescripcionJerarquia { set; get; }
            public string Titulos { set; get; }
            public int DocAdm { set; get; }
            public int DocLeg { set; get; }
            public int Vof { set; get; }
            public int Reg { set; get; }
        }

        public class PdfUs
        {
            public string Email { get; set; }
            public string UrlPdf { get; set; }
            public string Doctor { get; set; }
            public string Sexo { get; set; }
        }

        static string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            return char.ToUpper(s[0]) +  s.Substring(1).ToLower();
        }
    }
}