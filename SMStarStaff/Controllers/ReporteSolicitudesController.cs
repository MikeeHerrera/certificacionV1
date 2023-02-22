using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Drawing;
using OfficeOpenXml.Core.ExcelPackage;
using System.Data;

namespace SMStarStaff.Controllers
{
    public class ReporteSolicitudesController : Controller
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
                          select um).ToList();// db.UnidadesMedicas.Where(x => x.Ind_Activo).OrderBy(X => X.NombreUnidad).ToList();
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            //var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            //var Perfil = db.Perfiles.ToList();

            ViewBag.Jerarquia = jerarquia;
            //ViewBag.Perfil = Perfil;
            //ViewBag.TipoPersona = tipopersona;
            ViewBag.UniMed = UniMed;
            //ViewBag.Esp = Esp;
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

            Session["Fhospital"] = "";
            Session["Fpermisos"] = "";

            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            //var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();

            //var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            //var Perfil = db.Perfiles.ToList();

            ViewBag.Jerarquia = jerarquia;
            //ViewBag.Perfil = Perfil;
            //ViewBag.TipoPersona = tipopersona;
            ViewBag.UniMed = UniMed;
            //ViewBag.Esp = Esp;
            ViewBag.Est = est;

            return PartialView("Index");
        }

        public ActionResult Consulta(string nombre, string hospital, string folio, string noregistroIni, string noregistroFin, string FechaIni, string FechaFin,
           int orden, string hospitalT, int permisos)
        {

            try
            {
                Session["Fnombre"] = nombre;
                Session["folio"] = folio;
                Session["Fhospital"] = hospital;
                Session["FnoIni"] = noregistroIni;
                Session["FnoFin"] = noregistroFin;
                Session["FfIni"] = FechaIni;
                Session["FfFni"] = FechaFin;
                Session["Forden"] = orden;

                Session["Fhospital"] = hospitalT;
                Session["Fpermisos"] = permisos;

                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();

                var Condiciones = "";// " d.Estatus_ID in (1,2,5) ";

                //if (folio != "")
                //{
                //    if (Condiciones.Length > 0) { Condiciones += " and "; }
                //    Condiciones += " d.folio  like ('%" + folio + "%') ";
                //}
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
                    Condiciones += " d.Nombre+' '+d.ApellidoPaterno+' '+d.ApellidoMaterno+' '+d.RazonSocial  LIKE '%" + nombre + "%' COLLATE Latin1_General_CI_AI ";
                }
                var orderby = " order by NumRegistro ";
                if (orden > 0)
                {
                    if (orden == 1) orderby = "order by um.Codigo,NumRegistro   ";
                    if (orden == 2) orderby = "order by NumRegistro ";
                    if (orden == 3) orderby = "order by  d.Nombre ";
                    if (orden == 4) orderby = "order by NumRegistro ";
                    //if (orden == 4) orderby = "order by d.FechaRegistro";
                }



                var SelectQuery = "  select NumRegistro,folio ,CONCAT(d.Nombre, ' ', d.ApellidoPaterno, ' ', d.ApellidoMaterno, ' ', d.RazonSocial)" + 
                    " as Medico,FORMAT( d.FechaRegistro,'dd/MM/yyyy')as FechaRegistro, RFC, TipoPersona_id, Email, um.NombreUnidad," +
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


        public ActionResult generaXcel(string nombre, string hospital, string folio, string noregistroIni, string noregistroFin, string FechaIni, string FechaFin,
           int orden)
        {

            try
            {
                var Usuario = Session["UserID"].ToString();
                var subPath = "~/Documentos/";
                var fname = "ReporteSolicitudes" + ".xlsx";
                try
                {
                    string filePath = string.Empty;
                    string path = Server.MapPath("~/Documentos/");

                    filePath = path + Path.GetFileName("ReporteSolicitudes" + ".xlsx");
                    System.IO.File.Delete(filePath);
                }
                catch (Exception er)
                {
                    Console.WriteLine("No existe el archivo");
                }
                System.IO.Directory.CreateDirectory(Server.MapPath(subPath));
                var RFisica = Path.Combine(Server.MapPath(subPath), fname);

                var returl = subPath.Replace("~", "..") + fname;
                Color azulStar2 = System.Drawing.ColorTranslator.FromHtml("#B7B5B5");
                azulStar2 = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");

                using (var target = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(RFisica)))
                {
                    var ws = target.Workbook.Worksheets.Add("Hoja 1");
                    var rw = 2;
                    ExcelRange cols = ws.Cells["A:XFD"];
                    var res2 = 0;

                    var res = fn.ConsultaReporte(Usuario,nombre, hospital, folio, noregistroIni, noregistroFin, FechaIni, FechaFin, orden);
                    var mer = rw;
                        if (res.Rows.Count == 0)
                        {
                            rw++;
                        }
                    var h = "";
                    var count = 0;
                    var TOTAL = 0;
                        foreach (DataRow itm in res.Rows)
                        {
                            if (h == "") {
                                 h = itm[4].ToString();
                            }
                            if (h!= itm[4].ToString()) {
                                
                                 ws.SetValue(rw, 2, h);//hospital
                                 ws.SetValue(rw, 3, count.ToString());//hospital
                            h = itm[4].ToString();
                            using (var rng = ws.Cells["A" + rw + ":J" + rw])
                                 {
                                    rng.Style.Font.Color.SetColor(Color.White);
                                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                                 }
                            rw++;
                            TOTAL = TOTAL + count;
                               count = 0;
                             }
                            count = count + 1;
                            ws.SetValue(rw, 2, itm[1].ToString());//registro
                            ws.SetValue(rw, 3, itm[7].ToString());//estatus
                            ws.SetValue(rw, 4, itm[3].ToString());//fecha
                            ws.SetValue(rw, 5, itm[4].ToString());//hospital
                            //ws.SetValue(rw, 6, itm[12].ToString());//hospital
                            //ws.SetValue(rw, 7, itm[8].ToString());//permisos en sap
                            //ws.SetValue(rw, 6, itm[10].ToString());//idmedico
                            ws.SetValue(rw, 6, (itm[2].ToString()).TrimStart());//medico
                            ws.SetValue(rw, 7, itm[13].ToString());//RFC
                            ws.SetValue(rw, 8, (itm[14].ToString()== "1" ? "Física" : "Moral"));//Tipo persona
                            ws.SetValue(rw, 9, itm[15].ToString());//mail
                            //ws.SetValue(rw, 10, itm[5].ToString());//titulos

                           
                            rw++;
                        }
                    
                    ws.SetValue(rw, 2, h);//hospital
                    ws.SetValue(rw, 3, count.ToString());//hospital
                    TOTAL = TOTAL + count;
                    ws.SetValue(rw+1, 2, "TOTAL DE SOLICITUDES");//hospital
                    ws.SetValue(rw+1, 3, TOTAL.ToString());//hospital
                    res2 = rw ;

                    //using (var rng = ws.Cells["B"+(rw + 1) + "B" + (rw + 1)])
                    //{
                    //    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //    rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    //}


                    //   ws.InsertRow(rw, 1);


                    using (var rng = ws.Cells["A" + rw + ":J" + rw])
                        {
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                        }
                        rw++;
                    



                    //Write the headers and style them

                    ws.Cells["B1"].Value = "Núm. Certificación";
                    ws.Cells["C1"].Value = "Estatus";
                    ws.Cells["D1"].Value = "Fecha Solicitud";
                    ws.Cells["E1"].Value = "Centro dónde se hace registro";
                    //ws.Cells["F1"].Value = "Hospital dónde se terminó registro";
                    //ws.Cells["G1"].Value = "Permisos en SAP";
                    ws.Cells["F1"].Value = "Proveedor";
                    ws.Cells["G1"].Value = "RFC";
                    ws.Cells["H1"].Value = "Tipo de persona";
                    ws.Cells["I1"].Value = "E-mail";
                    //ws.Cells["J1"].Value = "Titulos";
                   
                    ws.View.FreezePanes(2, 1);

                    Color azulStar = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");
                    using (var rng = ws.Cells["A1:I1"])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.WrapText = true;
                        rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                    }
                    using (var rng = ws.Cells["A1:A" + res2])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                    }
                    using (var rng = ws.Cells["J1:J" + res2])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                    }

                    //Console.WriteLine("{0:HH.mm.ss}
                    ws.Cells[1, 1, res2, 12].AutoFitColumns(30); //Autofit columns and lock and format cells...", DateTime.Now);
                    var ro = res2 + 1;
                    ws.Column(1).Width = 5;
                    ws.Column(2).Width = 20;
                    ws.Column(12).Width = 70;
                    
                    Console.WriteLine("{0:HH.mm.ss}\tSaving...", DateTime.Now);
                    target.Compression = CompressionLevel.BestSpeed;
                    target.Save();
                }

                var re = new { R = 1, URL = returl };
                return Json(re);
            }
            catch (Exception e)
            {
                var re = new { R = 0, e.Message };
                return Json(re);
            }
        }



    }
}
