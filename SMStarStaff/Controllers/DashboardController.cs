using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Drawing;
using OfficeOpenXml.Core.ExcelPackage;
using System.Data;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class DashboardController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public FuncionesGenericas FN = new FuncionesGenericas();
        // GET: Dashboard
        public ActionResult Index()
        {

            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            ViewBag.UniMed = UniMed;

            return View();
        }
        public ActionResult IndexP()
        {

            var Usuario = Session["UserID"].ToString();
            var UniMed = (from PUUM in db.UsuarioxUmedica
                          join um in db.UnidadesMedicas on PUUM.Id_UnidadMedica equals um.Id_UnidadMed
                          where PUUM.UserID == Usuario && PUUM.IdUnidadesMedicas.Ind_Activo == true
                          select um).ToList();
            ViewBag.UniMed = UniMed;

            return PartialView("Index");
        }

        public ActionResult Buscar(string h1, string h2, string fi, string ff) {
            try {
                var Condiciones = "";
                if (h1 != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.Id_UnidadMed IN (" + h1 + ")";
                }

                if (h2 != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.UnidadTerminoRegistro IN (" + h2 + ")";
                }

                if (fi != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, d.FechaRegistro ,23) >= '" + fi + "'";
                }

                if (ff != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, d.FechaRegistro ,23) <= '" + ff + "'";
                }
                //if (Condiciones.Length > 0) { Condiciones += " and "; }
                    //Condiciones += " Estatus_ID in (1,4,8,9)";
                
                var con = "";
                if (Condiciones.Length > 0)
                    con = " where "+ Condiciones;
                var query = "SELECT NumRegistro,Estatus_ID,Jerarquia_ID,FechaRegistro,Id_UnidadMed FROM DatosGeneralesStarStaf d " + con;

                var re = FN.EjectQJson(query);

                var registros = (from EP in db.DatosGeneralesStarStaf
                                 where EP.Estatus_ID == 1
                                 select EP).ToList();

                int EnProceso = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 1).Count();
                int EnValidacion = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 12).Count();
                int Certificacion = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 13).Count();
                int Cancelado = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 14).Count();
                int Preregistro = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 15).Count();
                int Rechazado = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 16).Count();
                int Alta = db.DatosGeneralesStarStaf.Where(x => x.Estatus_ID == 17).Count();

                var result = new {
                    r = 1, 
                    DOC = re, 
                    EnProceso = EnProceso,
                    EnValidacion = EnValidacion,
                    Certificacion = Certificacion,
                    Rechazado = Rechazado, 
                    Preregistro = Preregistro, 
                    Alta = Alta,
                    Cancelado = Cancelado
                };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e) {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public ActionResult llenxA(string a) {
            try {
                var query = "SELECT * FROM MedicosCreden d where convert(varchar, d.FechaSAP ,23) >='" + a+ "-01-01' and convert(varchar, d.FechaSAP ,23) <='" + a + "-12-31' and Estatus_ID=9";
                var re = FN.EjectQJson(query);

                var registrosAlta = (from ra in db.DatosGeneralesStarStaf
                                    where ra.Estatus_ID == 17
                                    select ra).ToList();

                var registrosCertificacion = (from ra in db.DatosGeneralesStarStaf
                                              where ra.Estatus_ID == 13
                                              select ra).ToList();

                int anio = Convert.ToInt32(a);

                List<FechasFI_FF> Fechas = new List<FechasFI_FF>();

                for (int i = 1; i < 13; i++)
                {
                    FechasFI_FF fechas = new FechasFI_FF();
                    int diasMes = DateTime.DaysInMonth(anio,i);
                    fechas.FI = new DateTime(anio, i, 1, 0,0,0);
                    fechas.FF = new DateTime(anio, i, diasMes, 23,59,59);
                    Fechas.Add(fechas);
                }

                List<int> Alta = new List<int>();
                List<int> Certificado = new List<int>();

                foreach (FechasFI_FF fecha in Fechas) {
                    int cantidadAlta = registrosAlta.Where(x => x.FechaModi >= fecha.FI && x.FechaModi <= fecha.FF).Count();
                    int cantidadCertificacion = registrosCertificacion.Where(x => x.FechaModi >= fecha.FI && x.FechaModi <= fecha.FF).Count();

                    Alta.Add(cantidadAlta);
                    Certificado.Add(cantidadCertificacion);
                }

                var result = new { r = 1, DOC = re, Alta = Alta, Certificacion = Certificado};

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
            catch (Exception e) {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public List<lista> A1(string[] li) {
            try {
                List<lista> l = new List<lista>();

                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
               
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    var docs = db.Documento.Where(y => y.Catalogo_Documento_ID == 4 && y.NumRegistro == id).Select(y => y).ToList();

                    foreach (Documento dx in docs)
                    {
                        var dn = DateTime.Now;
                        var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        if (dx.FinVigencia != null)
                        {
                            DateTime daux = (DateTime)dx.FinVigencia;
                            var days = dias(daux, dn);
                            if (days < 31)
                            {
                                C3++;
                                column = "30 Días";
                            }

                            if (days > 30 && days < 61)
                            {
                                C6++;
                                column = "60 Días";
                            }

                            if (days > 60 && days < 91)
                            {
                                C9++;
                                column = "90 Días";
                            }

                            if (days > 90 && days < 121)
                            {
                                C120++;
                                column = "120 Días";
                            }
                            if (days > 120)
                            {
                                C121++;
                                column = "Mas de 120 Días";
                            }


                        }
                        else
                        {
                            Cn++;
                            column = "Sin Registro";
                        }
                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = d.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = d.IdMedico,
                            Especialidad = Esp,
                            FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,

                        };
                        l.Add(aux);

                    }


                }

                return l;
            }
            catch (Exception e)
            {
                List<lista> l = new List<lista>();

                return l;
            }
        }

        public ActionResult Alarma1(string[] li) {
            try {
                
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++) {
                    var id = Convert.ToInt32(li[x]);
                    var docs = db.Documento.Where(y => y.Catalogo_Documento_ID == 4 && y.NumRegistro == id ).Select(y => y).ToList();

                    if (docs.Count() >0) { 
                    var sq = "select m.NumRegistro,m.IdMedico as folio,concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno) as nombre,m.Jerarquia_ID,j.ValorSAP, " +
"es.Descripcion as estatus,  h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina,isnull(m.FechaSAP, '') as FechaSAP,isnull(m.FechaRegistro, '') as FechaRegistro, " +
"m.CredencialGenerada ,DATEDIFF(day, getdate(), isnull(m.FechaModi, getdate())) as DiasMod, '' as NombreDocumento,'' as InicioVigencia,'' as FinVigencia, " +
"CONCAT(m.TelCasa, ', ', m.TelCelular, ', ', m.TelConsultorio1, ', ', m.TelConsultorio2) as telefono, m.Email,m.FechaNacimiento,  " +
"isnull((SELECT STUFF((select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
"where NumRegistro = m.NumRegistro FOR XML PATH('')), 1, 2, '')),'') as esp  , " +
"(select concat(" +
" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =  m.NumRegistro " +
"where c.TipoDocumento_ID = 2 and d.completo = 1 FOR XML PATH('')), 1, 2, '') ),',', " +
" (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =  m.NumRegistro " +
"where c.TipoDocumento_ID = 2 and d.completo = 2 FOR XML PATH('')),1,2, '') )))as docf, " +
" (SELECT STUFF( (select  ', ' + nombre from convenio where  NumRegistro=m.NumRegistro FOR XML PATH ('')),1,2, '')) as aseg "+
"from DatosGeneralesStarStaf as m " +
//"inner join(select max(FechaModi)as FechaModi ,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi = m.FechaModi and b.idmedico = m.IdMedico " +
"inner join Estatus as es on m.Estatus_ID = es.Estatus_ID " +
"left join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
"left join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
"left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed " +
"where m.NumRegistro = " + id;

                    var d = FN.EjectQDt(sq); //db.DatosGeneralesStarStaf.Find(id);
                   
                    foreach (Documento dx in docs) {
                        var dn = DateTime.Now;

                        
                        var column = "";
                        var days=0;
                        if (dx.FinVigencia != null)
                        {
                            DateTime daux = (DateTime)dx.FinVigencia;
                            days = dias(daux, dn);
                            if (days < 31) {
                                C3++;
                                column = "30 Días";
                            }

                            if (days > 30 && days < 61) {
                                C6++;
                                column = "60 Días";
                            }

                            if (days > 60 && days < 91) {
                                C9++;
                                column = "90 Días";
                            }

                            if (days > 90 && days < 121) {
                                C120++;
                                column = "120 Días";
                            }
                            if (days > 120) {
                                C121++;
                                column = "Mas de 120 Días";
                            }
                                

                        }
                        else {
                            Cn++;
                            column = "Sin Registro";
                        }
                       // var Esp = FN.EspecialidadesxId(id);
                     //   var As = FN.AsegxId(id);
                      //  var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = Int32.Parse( d.Rows[0]["NumRegistro"].ToString()),//d.NumRegistro,
                            hini = d.Rows[0]["inicia"].ToString(),//db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = d.Rows[0]["termina"].ToString(),//db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = d.Rows[0]["estatus"].ToString(),//  db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = d.Rows[0]["ValorSAP"].ToString(),//  db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = d.Rows[0]["folio"].ToString(),//  d.IdMedico,
                            Medico = d.Rows[0]["nombre"].ToString(),//  d.Nombre+ " "+ d.ApellidoPaterno+" "+ d.ApellidoMaterno,
                            Especialidad = d.Rows[0]["esp"].ToString(),// Esp,
                            FechaR = d.Rows[0]["FechaRegistro"].ToString(),// d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = d.Rows[0]["FechaSAP"].ToString(),//     d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = d.Rows[0]["docf"].ToString() == ""?"Si":"No",
                            DocPen = d.Rows[0]["docf"].ToString(),//                    Docp,
                            Aseg = d.Rows[0]["aseg"].ToString(),//As,
                            Crede = d.Rows[0]["CredencialGenerada"].ToString() == "1" ? "Si" : "No",
                            dias = column,
                            dias1 = days+"",

                        };
                        l.Add(aux);

                    }
                    }

                }

                var result = new { r = 1, C3, C6, C9,C120, C121, Cn, l};

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e) {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public List<lista> A2(string[] li, int a)
        {
            try
            {
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    //var docs = db.Documento.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    var Reg = db.DatosGeneralesStarStaf.Where(y => y.NumRegistro == id).Select(y => y).ToList();

                    foreach (DatosGeneralesStarStaf dx in Reg)
                    {
                        var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        //var dn = DateTime.Now.AddYears(5);
                        var dh = DateTime.Now;
                        if (dx.FechaSAP != null)
                        {
                            DateTime daux = (DateTime)dx.FechaSAP;
                            var dn = daux.AddDays(a);

                            var days = dias(dn, dh);
                            if (days < 31)
                            {
                                C3++;
                                column = "30 Días";
                            }

                            if (days > 30 && days < 61)
                            {
                                C6++;
                                column = "60 Días";
                            }

                            if (days > 60 && days < 91)
                            {
                                C9++;
                                column = "90 Días";
                            }

                            if (days > 90 && days < 121)
                            {
                                C120++;
                                column = "120 Días";
                            }

                            if (days > 120)
                            {
                                C121++;
                                column = "Más de 120 Días";
                            }


                        }
                        else
                        {
                            Cn++;
                            column = "Sin registro";
                        }

                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = d.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = d.IdMedico,
                            Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                            Especialidad = Esp,
                            FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,

                        };
                        l.Add(aux);
                    }


                }

                return l;
            }
            catch (Exception e)
            {
                List<lista> l = new List<lista>();

                return l;
            }
        }

        public ActionResult Alarma2(string[] li, int a) {
            try {
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    //var docs = db.Documento.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    var Reg = db.DatosGeneralesStarStaf.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    
                    foreach (DatosGeneralesStarStaf dx in Reg)
                    {
                       // var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        //var dn = DateTime.Now.AddYears(5);
                        var dh = DateTime.Now;
                        var days=0;
                        if (dx.FechaSAP != null)
                        {
                            DateTime daux = (DateTime)dx.FechaSAP;
                            var dn = daux.AddDays(a);
                            
                            days = dias(dn, dh);
                            if (days < 31) {
                                C3++;
                                column = "30 Días";
                            }

                            if (days > 30 && days < 61) {
                                C6++;
                                column = "60 Días";
                            }

                            if (days > 60 && days < 91) {
                                C9++;
                                column = "90 Días";
                            }

                            if (days > 90 && days < 121) {
                                C120++;
                                column = "120 Días";
                            }

                            if (days > 120) {
                                C121++;
                                column = "Más de 120 Días";
                            }
                                

                        }
                        else
                        {
                            Cn++;
                            column = "Sin registro";
                        }

                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = dx.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == dx.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == dx.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == dx.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == dx.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = dx.IdMedico,
                            Medico = dx.Nombre + " " + dx.ApellidoPaterno + " " + dx.ApellidoMaterno,
                            Especialidad = Esp,
                            FechaR = dx.FechaRegistro != null ? dx.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = dx.FechaSAP != null ? dx.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = dx.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,
                            dias1 = days+"",

                        };
                        l.Add(aux);
                    }


                }


                var result = new { r = 1, C3, C6, C9, C120, C121, Cn,l };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);
                RJs.MaxJsonLength = 2147483644;
                return RJs;
            }
            catch (Exception e) {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public List<lista> A3(string[] li)
        {
            try
            {
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    //var docs = db.Documento.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    var Reg = db.DatosGeneralesStarStaf.Where(y => y.NumRegistro == id).Select(y => y).ToList();

                    foreach (DatosGeneralesStarStaf dx in Reg)
                    {
                        var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        //var dn = DateTime.Now.AddYears(5);
                        var dh = DateTime.Now;
                        if (dx.FechaModi != null)
                        {
                            DateTime daux = (DateTime)dx.FechaSAP;
                            var days = dias(dh, daux);
                            if (days >= 30 && days < 61)
                            {
                                C3++;
                                column = "30 Días";
                            }

                            if (days >= 60 && days < 91)
                            {
                                C6++;
                                column = "60 Días";
                            }

                            if (days >= 90 && days < 121)
                            {
                                C9++;
                                column = "90 Días";
                            }

                            if (days >= 120 && days < 180)
                            {
                                C120++;
                                column = "120 Días";
                            }

                            if (days >= 180)
                            {
                                C121++;
                                column = "Más de 120 Días";
                            }


                        }
                        else
                        {
                            Cn++;
                            column = "Sin registro";
                        }
                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = d.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = d.IdMedico,
                            Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                            Especialidad = Esp,
                            FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,

                        };
                        l.Add(aux);
                    }
                }

                return l;
            }
            catch (Exception e)
            {
                List<lista> l = new List<lista>();

                return l;
            }
        }


        public ActionResult Alarma3(string[] li)
        {
            try
            {
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    //var docs = db.Documento.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    var Reg = db.DatosGeneralesStarStaf.Where(y => y.NumRegistro == id).Select(y => y).ToList();
                    
                    foreach (DatosGeneralesStarStaf dx in Reg)
                    {
                      //  var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        //var dn = DateTime.Now.AddYears(5);
                        var dh = DateTime.Now;
                        var days=0;
                        if (dx.FechaModi != null)
                        {
                            DateTime daux = (DateTime)dx.FechaSAP;                            
                            days = dias(dh, daux);                            
                            if (days >= 30 && days < 61){
                                C3++;
                                column = "30 Días";
                            }

                            if (days >= 60 && days < 91) {
                                C6++;
                                column = "60 Días";
                            }

                            if (days >= 90 && days < 121) {
                                C9++;
                                column = "90 Días";
                            }

                            if (days >= 120 && days < 180) {
                                C120++;
                                column = "120 Días";
                            }

                            if (days >= 180) {
                                C121++;
                                column = "Más de 120 Días";
                            }
                                

                        }
                        else
                        {
                            Cn++;
                            column = "Sin registro";
                        }
                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = dx.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == dx.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == dx.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == dx.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == dx.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = dx.IdMedico,
                            Medico = dx.Nombre + " " + dx.ApellidoPaterno + " " + dx.ApellidoMaterno,
                            Especialidad = Esp,
                            FechaR = dx.FechaRegistro != null ? dx.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = dx.FechaSAP != null ? dx.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = dx.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,
                            dias1 = days+"",

                        };
                        l.Add(aux);
                    }
                }
                var result = new { r = 1, C3, C6, C9, C120, C121, Cn,l };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
            catch (Exception e)
            {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public List<lista> A4(string[] li)
        {
            try
            {
                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    var docs = db.Documento.Where(y => y.Catalogo_Documento_ID == 10 && y.NumRegistro == id).Select(y => y).ToList();
                    foreach (Documento dx in docs)
                    {
                        var d = db.DatosGeneralesStarStaf.Find(id);
                        var column = "";
                        var dn = DateTime.Now;
                        if (dx.InicioVigencia != null)
                        {
                            DateTime daux = (DateTime)dx.InicioVigencia;
                            var days = dias(daux, dn);
                            if (days < 31)
                            {
                                C3++;
                                column = "30 Días";
                            }
                            if (days > 30 && days < 61)
                            {
                                C6++;
                                column = "60 Días";
                            }

                            if (days > 60 && days < 91)
                            {
                                C9++;
                                column = "90 Días";
                            }

                            if (days > 90 && days < 121)
                            {
                                C120++;
                                column = "3120 Días";
                            }

                            if (days > 120)
                            {
                                C121++;
                                column = "Más de 120 Días";
                            }


                        }
                        else
                        {
                            Cn++;
                            column = "Sin registro";
                        }
                        var Esp = FN.EspecialidadesxId(id);
                        var As = FN.AsegxId(id);
                        var Docp = FN.DocFaltantesXid(id);
                        var aux = new lista()
                        {
                            id = d.NumRegistro,
                            hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                            status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                            priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                            idMedico = d.IdMedico,
                            Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                            Especialidad = Esp,
                            FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                            FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                            Exp = Docp == "" ? "Si" : "No",
                            DocPen = Docp,
                            Aseg = As,
                            Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                            dias = column,

                        };
                        l.Add(aux);

                    }


                }

                return l;
            }
            catch (Exception e)
            {
                List<lista> l = new List<lista>();

                return l;
            }
        }


        public ActionResult Alarma4(string[] li)
        {
            try
            {

                var C3 = 0;
                var C6 = 0;
                var C9 = 0;
                var C120 = 0;
                var C121 = 0;
                var Cn = 0;
                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    var docs = db.Documento.Where(y => y.Catalogo_Documento_ID == 10 && y.NumRegistro == id).Select(y => y).ToList();
                    if (docs.Count>0 )
                    {

                            var sq = "select m.NumRegistro,m.IdMedico as folio,concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno) as nombre,m.Jerarquia_ID,j.ValorSAP, " +
        "es.Descripcion as estatus,  h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina,isnull(m.FechaSAP, '') as FechaSAP,isnull(m.FechaRegistro, '') as FechaRegistro, " +
        "m.CredencialGenerada ,DATEDIFF(day, getdate(), isnull(m.FechaModi, getdate())) as DiasMod, '' as NombreDocumento,'' as InicioVigencia,'' as FinVigencia, " +
        "CONCAT(m.TelCasa, ', ', m.TelCelular, ', ', m.TelConsultorio1, ', ', m.TelConsultorio2) as telefono, m.Email,m.FechaNacimiento,  " +
        "isnull((SELECT STUFF((select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
        "where NumRegistro = m.NumRegistro FOR XML PATH('')), 1, 2, '')),'') as esp  , " +
        "(select concat(" +
        " (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =  m.NumRegistro " +
        "where c.TipoDocumento_ID = 2 and d.completo = 1 FOR XML PATH('')), 1, 2, '') ),',', " +
        " (SELECT STUFF((select  ', ' + c.Documento from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =  m.NumRegistro " +
        "where c.TipoDocumento_ID = 2 and d.completo = 2 FOR XML PATH('')),1,2, '') )))as docf, " +
        " (SELECT STUFF( (select  ', ' + nombre from convenio where  NumRegistro=m.NumRegistro FOR XML PATH ('')),1,2, '')) as aseg " +
        "from DatosGeneralesStarStaf as m " +
        //"inner join(select max(FechaModi)as FechaModi ,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi = m.FechaModi and b.idmedico = m.IdMedico " +
        "inner join Estatus as es on m.Estatus_ID = es.Estatus_ID " +
        "left join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
        "left join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed " +
        "where m.NumRegistro = " + id;

                            var d = FN.EjectQDt(sq);
                          //  var d = db.DatosGeneralesStarStaf.Find(id);
                        foreach (Documento dx in docs)
                        {

                            var column = "";
                            var dn = DateTime.Now;
                            var days = 0;
                            if (dx.InicioVigencia != null)
                            {
                                DateTime daux = (DateTime)dx.InicioVigencia;
                                days = dias(daux, dn);
                                if (days < 31)
                                {
                                    C3++;
                                    column = "30 Días";
                                }
                                if (days > 30 && days < 61)
                                {
                                    C6++;
                                    column = "60 Días";
                                }

                                if (days > 60 && days < 91)
                                {
                                    C9++;
                                    column = "90 Días";
                                }

                                if (days > 90 && days < 121)
                                {
                                    C120++;
                                    column = "3120 Días";
                                }

                                if (days > 120)
                                {
                                    C121++;
                                    column = "Más de 120 Días";
                                }


                            }
                            else
                            {
                                Cn++;
                                column = "Sin registro";
                            }
                            //var Esp = FN.EspecialidadesxId(id);
                            //var As = FN.AsegxId(id);
                            //var Docp = FN.DocFaltantesXid(id);
                            var aux = new lista()
                            {

                                id = Int32.Parse(d.Rows[0]["NumRegistro"].ToString()),//d.NumRegistro,
                                hini = d.Rows[0]["inicia"].ToString(),//db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                                hfin = d.Rows[0]["termina"].ToString(),//db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                                status = d.Rows[0]["estatus"].ToString(),//  db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                                priv = d.Rows[0]["ValorSAP"].ToString(),//  db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                                idMedico = d.Rows[0]["folio"].ToString(),//  d.IdMedico,
                                Medico = d.Rows[0]["nombre"].ToString(),//  d.Nombre+ " "+ d.ApellidoPaterno+" "+ d.ApellidoMaterno,
                                Especialidad = d.Rows[0]["esp"].ToString(),// Esp,
                                FechaR = d.Rows[0]["FechaRegistro"].ToString(),// d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                                FechaSap = d.Rows[0]["FechaSAP"].ToString(),//     d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                                Exp = d.Rows[0]["docf"].ToString() == "" ? "Si" : "No",
                                DocPen = d.Rows[0]["docf"].ToString(),//                    Docp,
                                Aseg = d.Rows[0]["aseg"].ToString(),//As,
                                Crede = d.Rows[0]["CredencialGenerada"].ToString() == "1" ? "Si" : "No",
                                dias = column,
                                dias1 = days + "",

                                //id = d.NumRegistro,
                                //hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                                //hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                                //status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                                //priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                                //idMedico = d.IdMedico,
                                //Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                                //Especialidad = Esp,
                                //FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                                //FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                                //Exp = Docp == "" ? "Si" : "No",
                                //DocPen = Docp,
                                //Aseg = As,
                                //Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                                //dias = column,
                                //dias1 = days + "",

                            };
                            l.Add(aux);

                        }
                    }

                }

                var result = new { r = 1, C3, C6, C9, C120, C121, Cn, l };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
            catch (Exception e)
            {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }

        public int dias(DateTime d1 , DateTime d2) {
            return (d1 - d2).Days;

        }

        public ActionResult getDatos(string [] li, int t) {
            try {

                List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++) {
                    var id = Convert.ToInt32(li[x]);
                    var d = db.DatosGeneralesStarStaf.Find(id);

                    var Esp = FN.EspecialidadesxId(id);
                    //var e = db.EspecialidadesXSolicitud.Where(y => y.NumRegistro == id).Select(y => y).ToList();                    
                    //foreach (EspecialidadesXSolicitud ex in e) {
                    //    if (Esp != "")
                    //        Esp += ", ";
                    //    Esp += ex.Especialidad.Descripcion + "";
                    //}

                    var Aseg = FN.AsegxId(id);
                    //var a = db.Convenio.Where(y => y.NumRegistro == id).Select(y => y).ToList();                    
                    //foreach (Convenio cx in a) {
                    //    if (Aseg != "")
                    //        Aseg += ", ";
                    //    Aseg += cx.Nombre;
                    //}
                    var fal = FN.DocFaltantesXid(id);
                    var ex2 = "Si";
                    if (fal != "")
                        ex2 = "No";
                    //var fal = "";
                    //var ex2 = "Si";
                    ////Documentos adm faltantes
                    //var sql = "select c.Documento, d.completo from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =" + id + " where c.TipoDocumento_ID = 2";
                    //var r2 = FN.EjectQDt(sql);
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
                    //for (var h = 0; h < r2.Rows.Count; h++) {
                    //    if (Convert.ToInt32(r2.Rows[x].ItemArray[1]) == 1){
                    //    }
                    //    else {
                    //        if (fal != "")
                    //            fal += ", ";
                    //        fal += r2.Rows[x].ItemArray[1];
                    //        ex2 = "No";

                    //    }
                    //}
                    //for (var k =0;k<ad2.Count;k++) {
                    //    if (ad2[k].completo == 1){
                    //    }
                    //    else {
                    //        if (fal != "")
                    //            fal += ", ";
                    //        fal += ad2[k].NombreDocumento;
                    //        ex2 = "No";
                    //    }
                    //}
                    

                    var aux = new lista() {
                        id = d.NumRegistro,
                        hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                        hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                        status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                        priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                        idMedico = d.IdMedico,
                        Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                        Especialidad = Esp,
                        FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                        FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                        Exp = ex2,
                        DocPen = fal,
                        Aseg = Aseg,
                        Crede = d.CredencialGenerada == 1?"Si":"No",
                        dias = "",
                    };
                    l.Add(aux);
                }

                var result = new { r = 1, t, l };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
            catch (Exception e) {
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }


        public ActionResult DashExport(string[] li, int t)
        {
            try
            {
                var Usuario = Session["UserID"].ToString();
                var nomf = "";

                if (t == 1)
                    nomf = "En vinculación Médica";
                if (t == 4)
                    nomf = "En DGO y SP";
                if (t == 8)
                    nomf = "En Service Desk";
                if (t == 9)
                    nomf = "Actualizados en SAP";

                var subPath = "~/Documentos/";
                var fname = nomf + ".xlsx";
                try
                {
                    string filePath = string.Empty;
                    string path = Server.MapPath("~/Documentos/");

                    filePath = path + Path.GetFileName(nomf + ".xlsx");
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

                using (var target = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(RFisica)))
                {
                    var ws = target.Workbook.Worksheets.Add("Hoja 1");
                    var rw = 2;
                    ExcelRange cols = ws.Cells["A:XFD"];
                    var res2 = 0;
                    
                    //////////////////////////////////

                    List<lista> l = new List<lista>();
                for (var x = 0; x < li.Length; x++)
                {
                    var id = Convert.ToInt32(li[x]);
                    var d = db.DatosGeneralesStarStaf.Find(id);

                    var Esp = FN.EspecialidadesxId(id);
                   
                    var Aseg = FN.AsegxId(id);
                   
                    var fal = FN.DocFaltantesXid(id);
                    var ex2 = "Si";
                    if (fal != "")
                        ex2 = "No";
                    

                    var aux = new lista()
                    {
                        id = d.NumRegistro,
                        hini = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                        hfin = db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.UnidadTerminoRegistro).Select(y => y.NombreUnidad).FirstOrDefault(),
                        status = db.Estatus.Where(y => y.Estatus_ID == d.Estatus_ID).Select(y => y.Descripcion).FirstOrDefault(),
                        priv = db.Jerarquia.Where(y => y.Jerarquia_ID == d.Jerarquia_ID).Select(y => y.ValorSAP).FirstOrDefault(),
                        idMedico = d.IdMedico,
                        Medico = d.Nombre + " " + d.ApellidoPaterno + " " + d.ApellidoMaterno,
                        Especialidad = Esp,
                        FechaR = d.FechaRegistro != null ? d.FechaRegistro.ToString("dd-MM-yyyy") : "",
                        FechaSap = d.FechaSAP != null ? d.FechaSAP?.ToString("dd-MM-yyyy") : "",
                        Exp = ex2,
                        DocPen = fal,
                        Aseg = Aseg,
                        Crede = d.CredencialGenerada == 1 ? "Si" : "No",
                        dias = "",

                    };
                    l.Add(aux);
                }

                    var mer = rw;
                    if (l.Count == 0)
                    {
                        rw++;
                    }
                    var h = "";
                    var count = 0;
                    var TOTAL = 0;
                    foreach (lista itm in l)
                    {

                            count = count + 1;
                        ws.SetValue(rw, 2, itm.hini);//registro
                        ws.SetValue(rw, 3, itm.hfin);//estatus
                        ws.SetValue(rw, 4, itm.status);//fecha
                        ws.SetValue(rw, 5, itm.priv);//hospital
                        ws.SetValue(rw, 6, itm.idMedico);//hospital
                        ws.SetValue(rw, 7, itm.Medico);//hospital
                        ws.SetValue(rw, 8, itm.Especialidad);//idmedico
                        ws.SetValue(rw, 9, itm.FechaR);//medico
                        ws.SetValue(rw, 10, itm.FechaSap);
                        ws.SetValue(rw, 11, itm.Exp);
                        ws.SetValue(rw, 12, itm.DocPen);
                        ws.SetValue(rw, 13, itm.Aseg);
                        ws.SetValue(rw, 14, itm.Crede);


                        rw++;
                    }

                    ws.SetValue(rw, 2, h);//hospital
               //     ws.SetValue(rw, 3, count.ToString());//hospital
                    TOTAL = TOTAL + count;
                    ws.SetValue(rw + 1, 2, "TOTAL");//hospital
                    ws.SetValue(rw + 1, 3, TOTAL.ToString());//hospital
                    res2 = rw;

                    using (var rng = ws.Cells["A" + rw + ":O" + rw])
                    {
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                    }
                    rw++;

                    ws.Cells["B1"].Value = "Inicia Registro ";
                    ws.Cells["C1"].Value = "Termina Registro";
                    ws.Cells["D1"].Value = "Estatus";
                    ws.Cells["E1"].Value = "Privilegios SAP";
                    ws.Cells["F1"].Value = "ID Médico";
                    ws.Cells["G1"].Value = "Nombre Médico";
                    ws.Cells["H1"].Value = "Especialidad";
                    ws.Cells["I1"].Value = "Fecha Registro";
                    ws.Cells["J1"].Value = "Fecha SAP";
                    ws.Cells["K1"].Value = "Expediente completo";
                    ws.Cells["L1"].Value = "Documentos Pendientes";
                    ws.Cells["M1"].Value = "Aseguradoras";
                    ws.Cells["N1"].Value = "Credencial Virtual entregada";

                    ws.View.FreezePanes(2, 1);

                    Color azulStar = System.Drawing.ColorTranslator.FromHtml("#B7B5B5");
                    using (var rng = ws.Cells["A1:O1"])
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
                    using (var rng = ws.Cells["O1:O" + res2])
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
                var result = new { r = 0, msg = e.Message };

                var RJs = Json(result, JsonRequestBehavior.AllowGet);

                return RJs;
            }
        }


       

 public ActionResult AlertExport(string[] li, int t,int a)
{
    try
    {
        var Usuario = Session["UserID"].ToString();
        var nomf = "";

        if (t == 1)
            nomf = "Certificados de Especialidad próximos a vencer";
        if (t == 2)
            nomf = "Médicos próximos a vencer sus permisos temporales en SAP";
        if (t == 3)
            nomf = "Cantidad de solicitudes con más de 30 días sin movimiento";
        if (t == 4)
            nomf = "Documentos IFE o Pasaporte próximos a vencer";

        var subPath = "~/Documentos/";
        var fname = nomf + ".xlsx";
        try
        {
            string filePath = string.Empty;
            string path = Server.MapPath("~/Documentos/");

            filePath = path + Path.GetFileName(nomf + ".xlsx");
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

        using (var target = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(RFisica)))
        {
            var ws = target.Workbook.Worksheets.Add("Hoja 1");
            var rw = 2;
            ExcelRange cols = ws.Cells["A:XFD"];
            var res2 = 0;

                    //////////////////////////////////
                    List<lista> l = new List<lista>();
                    if (t == 1)
                        l = A1(li);
                    if (t == 2)
                        l = A2(li,a);
                    if (t == 3)
                        l = A3(li);
                    if (t == 4)
                        l = A4(li);

                  

            var mer = rw;
            if (l.Count == 0)
            {
                rw++;
            }
            var h = "";
            var count = 0;
            var TOTAL = 0;
            foreach (lista itm in l)
            {

                count = count + 1;
                ws.SetValue(rw, 2, itm.hini);//registro
                ws.SetValue(rw, 3, itm.hfin);//estatus
                ws.SetValue(rw, 4, itm.status);//fecha
                ws.SetValue(rw, 5, itm.priv);//hospital
                ws.SetValue(rw, 6, itm.idMedico);//hospital
                ws.SetValue(rw, 7, itm.Medico);//hospital
                ws.SetValue(rw, 8, itm.Especialidad);//idmedico
                ws.SetValue(rw, 9, itm.FechaR);//medico
                ws.SetValue(rw, 10, itm.FechaSap);
                ws.SetValue(rw, 11, itm.Exp);
                ws.SetValue(rw, 12, itm.DocPen);
                ws.SetValue(rw, 13, itm.Aseg);
                ws.SetValue(rw, 14, itm.Crede);
                ws.SetValue(rw, 15, itm.dias);


                        rw++;
            }

            ws.SetValue(rw, 2, h);//hospital
                                  //     ws.SetValue(rw, 3, count.ToString());//hospital
            TOTAL = TOTAL + count;
            ws.SetValue(rw + 1, 2, "TOTAL");//hospital
            ws.SetValue(rw + 1, 3, TOTAL.ToString());//hospital
            res2 = rw;

            using (var rng = ws.Cells["A" + rw + ":O" + rw])
            {
                rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
            }
            rw++;
                
            ws.Cells["B1"].Value = "Hospital dónde se hace registro ";
            ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
            ws.Cells["D1"].Value = "Estatus";
            ws.Cells["E1"].Value = "Privilegios SAP";
            ws.Cells["F1"].Value = "ID Médico";
            ws.Cells["G1"].Value = "Nombre Médico";
            ws.Cells["H1"].Value = "Especialidad";
            ws.Cells["I1"].Value = "Fecha Registro";
            ws.Cells["J1"].Value = "Fecha SAP";
            ws.Cells["K1"].Value = "Expediente completo";
            ws.Cells["L1"].Value = "Documentos Pendientes";
            ws.Cells["M1"].Value = "Aseguradoras";
            ws.Cells["N1"].Value = "Credencial Virtual entregada";
            ws.Cells["O1"].Value = "Días de la solicitud";

                    ws.View.FreezePanes(2, 1);

            Color azulStar = System.Drawing.ColorTranslator.FromHtml("#B7B5B5");
            using (var rng = ws.Cells["A1:P1"])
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
            using (var rng = ws.Cells["P1:P" + res2])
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
        var result = new { r = 0, msg = e.Message };

        var RJs = Json(result, JsonRequestBehavior.AllowGet);

        return RJs;
    }
}


    }
}