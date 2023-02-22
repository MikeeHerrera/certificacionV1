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
    [SecurityAuthorize]
    public class ReporteMedicosController : Controller
    {
        // GET: ReporteMedicos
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
            var doctos = db.Catalogo_Documento.Select(x => x).ToList();

            //var Aseguradoras = db.Aseguradoras.Select(x => x).ToList();
            //var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x=> x.Activo==1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            //var Perfil = db.Perfiles.ToList();

            ViewBag.Doctos = doctos;
            ViewBag.Jerarquia = jerarquia;
            //ViewBag.Aseg = Aseguradoras;
            //ViewBag.Perfil = Perfil;
            //ViewBag.TipoPersona = tipopersona;
            ViewBag.UniMed = UniMed;
            ViewBag.Esp = Esp;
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
            var Esp = db.Especialidad.OrderBy(x => x.Descripcion).ToList();
            var est = db.Estatus.ToList();
            var doctos = db.Catalogo_Documento.Select(x => x).ToList();
            //var Aseguradoras = db.Aseguradoras.Select(x => x).ToList();
            ViewBag.Doctos = doctos;
            //var tipopersona = db.TipoPersonas.OrderBy(x => x.Descripcion).ToList();
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            //var Perfil = db.Perfiles.ToList();

            //ViewBag.Aseg = Aseguradoras;
            ViewBag.Jerarquia = jerarquia;
            //ViewBag.Perfil = Perfil;
            //ViewBag.TipoPersona = tipopersona;
            ViewBag.UniMed = UniMed;
            ViewBag.Esp = Esp;
            ViewBag.Est = est;

            return PartialView("Index");
        }

        public ActionResult Consulta(int op,string h1,string h2, int es, int pSAP,string idm, string nombre,
            string esp,string FechaRegIni,string FechaRegFin,string FechaSAPIni,string FechaSAPFin, int exp,string docF,
            string aseg, string cred, int vencimiento,int yearVence, string idAseg)
        {
            try
            {

                List<lista> l = new List<lista>();
                l = Repo(op, h1, h2, es, pSAP, idm, nombre, esp, FechaRegIni, FechaRegFin, FechaSAPIni, FechaSAPFin, exp, docF,
             aseg, cred, vencimiento, yearVence,  idAseg);

                    if (l == null || l.Count == 0)
                {
                    var result = new {op, solicitudes = "" };
                    var RJs = Json(result, JsonRequestBehavior.AllowGet);
                    RJs.MaxJsonLength = 2147483644;
                    return RJs;
                }
                else
                {
                    var result = new {op, solicitudes = l };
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

        public List<lista> Repo(int op, string h1, string h2, int es, int pSAP, string idm, string nombre,
            string esp, string FechaRegIni, string FechaRegFin, string FechaSAPIni, string FechaSAPFin, int exp, string docF,
            string aseg, string cred, int vencimiento, int yearVence,string idAseg) {

            try
            {
                var Usuario = Session["UserID"].ToString();
                var jsonSerialiser = new JavaScriptSerializer();
                if (idAseg == null) {
                    idAseg = "0";
                }
                if (docF == "") {
                    docF = "0";
                }
                var Condiciones = "";

                if (cred != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " m.CredencialGenerada  = " + (cred == "1" ? "1" : "0") + " ";
                }
                if (esp != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " (select count(especialidad_Id) from EspecialidadesXSolicitud as f where Especialidad_ID in (" + esp + ") and f.NumRegistro=m.NumRegistro)>=1 ";// " exs.Especialidad_ID = " + esp + " ";
                    //Condiciones += " (select count(IdConvenio) from Convenio f where Nombre like '%" + esp+ "%' and f.NumRegistro=m.NumRegistro)>=1 ";// " exs.Especialidad_ID = " + esp + " ";
                }
                if (es > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " es.Estatus_ID  = " + es + " ";
                }
                if (es == -1)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " es.Estatus_ID  in (1,4,5,6,7,8) ";
                }
                if (pSAP > 0)
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " m.Jerarquia_ID  =  " + pSAP + " ";
                }
                if (idm != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " m.IdMedico  like '%" + idm + "%' ";
                }

                if (nombre != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " concat(m.nombre,' ',m.ApellidoPaterno,' ',m.ApellidoMaterno, m.RazonSocial)  like '%" + nombre + "%' ";
                }

                if (FechaRegIni != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, m.FechaRegistro ,23) >= '" + FechaRegIni + "'";
                }
                if (FechaRegFin != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, m.FechaRegistro ,23) <= '" + FechaRegFin + "'";
                }
                if (FechaSAPIni != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, m.FechaSAP ,23) >= '" + FechaSAPIni + "'";
                }
                if (FechaSAPFin != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " convert(varchar, m.FechaSAP ,23) <= '" + FechaSAPFin + "'";
                }

                if (h1 != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " h1.Id_UnidadMed IN (" + h1 + ")";
                }
                if (h2 != "0")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " h2.Id_UnidadMed IN (" + h2 + ")";
                }
                //if (vencimiento > 0)
                //{
                //    if (Condiciones.Length > 0) { Condiciones += " and "; }
                //    Condiciones += " h2.Id_UnidadMed IN ('" + h1 + "')";
                //}
                var w = "";
                var SelectQuery = "";
                if (op == 0)
                {
                    SelectQuery = "select CXP.Concepto as NombreDocumento, CXP.NumRegistro,CXP.NumRegistro as folio, " +
                        "LTRIM(concat(dg.Nombre, ' ', dg.ApellidoPaterno, ' ', dg.ApellidoMaterno, ' ', dg.RazonSocial)) as nombre, " +
                        "dg.TipoPersona_id, dg.folio as NumCert, dg.Jerarquia_ID,  j.ValorSAP, dg.IdMedico as especialidad, " +
                        "es.Descripcion as estatus, h1.Abreviacion as inicia, h1.Abreviacion as termina, " +
                        "CXP.FinVigencia, CXP.InicioVigencia, isnull(dg.FechaSAP, '1900-01-01')as FechaSAP, dg.FechaRegistro, " +
                        "dg.CredencialGenerada, DATEDIFF(day, GETDATE(), CXP.FinVigencia) as DiasMod, dg.RFC as RFCProv,  " +
                        "dg.IdMedico as rfc, dg.IdMedico as curp, CONCAT(dg.TelCelular, ',', dg.TelCasa) as telefono, dg.Email, dg.FechaNacimiento, " +
                        "isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id  where NumRegistro = dg.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp " +
                        "from ContratosXProveedor as CXP " +
                        "inner join DatosGeneralesStarStaf as dg on CXP.NumRegistro = dg.NumRegistro " +
                        "inner join Estatus as es on dg.Estatus_ID = es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on dg.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = dg.Jerarquia_ID " +
                        "UNION "+
                        "select CD.Documento as NombreDocumento, m.NumRegistro,m.NumRegistro as folio,LTRIM(concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno, ' ', m.RazonSocial)) as nombre,m.TipoPersona_id,m.folio as NumCert,m.Jerarquia_ID,j.ValorSAP,e.Descripcion as especialidad,es.Descripcion as estatus, " + " h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina,isnull(d.FinVigencia, '') as FinVigencia,ISNULL(d.InicioVigencia, '') AS InicioVigencia,isnull(m.FechaSAP,'') as FechaSAP,isnull(m.FechaRegistro,'') as FechaRegistro,m.CredencialGenerada, DATEDIFF(day, GETDATE(),  d.FinVigencia) as DiasMod , " +
                        " m.rfc as RFCProv, " +
                        "(select top 1 isnull(NombreDocumento,'') from documento as d1 where d1.NumRegistro=m.NumRegistro and Catalogo_Documento_ID=11 ) as rfc," +
                        "(select top 1 isnull(NombreDocumento, '') from documento as d1 where d1.NumRegistro = m.NumRegistro and Catalogo_Documento_ID = 12) as curp," +
                        " CONCAT(m.TelCelular, ',', m.TelCasa) as telefono, m.Email,m.FechaNacimiento , " +
                        " isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
                        " where NumRegistro = m.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp  " +
                        "from DatosGeneralesStarStaf as m " +
                        "inner join Estatus as es on m.Estatus_ID=es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
                        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed " +
                        "left join documento as d on d.NumRegistro = m.NumRegistro " +
                        "inner join Catalogo_Documento as CD on d.Catalogo_Documento_ID = CD.Catalogo_Documento_ID " +
                        "left join Especialidad as e on e.Especialidad_ID = d.idEspecialidad "; 
                        
                        w= " WhErE  CD.FechaInicioVig = 1 and  es.Estatus_ID NOT IN(12,15,17) AND CD.Catalogo_Documento_ID NOT IN(59,55) ";

                        // " left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro " +
                        //"inner join ( select max(FechaModi)as FechaModi ,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi=m.FechaModi and b.idmedico= m.IdMedico  " +
                        //"left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro "+
                        //"left join Especialidad as ED on ED.Especialidad_ID = EXS.Especialidad_ID ";
                        //ABS(DATEDIFF(day, getdate(),d.InicioVigencia)) >= 45 and 
                }

                if (op == 1)
                {
                    SelectQuery = " select m.NumRegistro,m.NumRegistro as folio, LTRIM(concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno, ' ', m.RazonSocial)) as nombre,m.TipoPersona_id,m.Jerarquia_ID,j.ValorSAP," +
                        // +"e.Descripcion as especialidad,"+
                        " m.rfc as RFCProv, " +
                        " m.folio as NumCert, " +
                            "es.Descripcion as estatus, " +
                        " h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina," +
                        //"isnull(d.FinVigencia, '') as FinVigencia,isnull(d.NombreDocumento, '') as NombreDocumento,"+
                        "isnull(m.FechaSAP,'') as FechaSAP,isnull(m.FechaRegistro,'') as FechaRegistro,m.CredencialGenerada,DATEDIFF(day,m.FechaModi, getdate() ) as DiasMod, " +
                        " ''as NombreDocumento,''as  InicioVigencia,'' as FinVigencia , " +
                        "(select top 1 isnull(NombreDocumento,'') from documento as d1 where d1.NumRegistro=m.NumRegistro and Catalogo_Documento_ID=11 ) as rfc," +
                        "(select top 1 isnull(NombreDocumento, '') from documento as d1 where d1.NumRegistro = m.NumRegistro and Catalogo_Documento_ID = 12) as curp," +
                        " CONCAT(m.TelCelular, ',', m.TelCasa) as telefono, m.Email,m.FechaNacimiento  , " +
                        " isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
                        " where NumRegistro = m.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp  " +
                        "from DatosGeneralesStarStaf as m " +
                        "inner join ( select max(FechaModi)as FechaModi ,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi=m.FechaModi and b.idmedico= m.IdMedico  " +
                        "inner join Estatus as es on m.Estatus_ID=es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
                        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed "+
                        "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro "+
                        "left join Especialidad as ED on ED.Especialidad_ID = EXS.Especialidad_ID ";// +
                                                                                                        //"left join documento as d on d.NumRegistro = m.NumRegistro  " +
                                                                                                        //   "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro ";// +
                                                                                                        //"left join Especialidad as e on e.Especialidad_ID = d.idEspecialidad "+
                                                                                                        //       " where DATEDIFF(day,FechaModi, getdate() )>=30 ";

                }
                if (op == 2)
                {
                    SelectQuery = " select m.NumRegistro,m.NumRegistro as folio,m.TipoPersona_id,concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno, ' ', m.RazonSocial) as nombre,m.Jerarquia_ID,j.ValorSAP," +
                        //"e.Descripcion as especialidad,"+
                        " m.rfc as RFCProv, exs.ProveedorSAP_ID, ED.CuentaAsociada, " +
                        " m.folio as NumCert, " +
                            "es.Descripcion as estatus, " +
                        " h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina," +
                        //"isnull(d.FinVigencia, '') as FinVigencia,isnull(d.NombreDocumento, '') as NombreDocumento,"+
                        "isnull(m.FechaSAP,'') as FechaSAP,isnull(m.FechaRegistro,'') as FechaRegistro,m.CredencialGenerada,DATEDIFF(day,m.FechaModi, getdate() ) as DiasMod, " +
                        " ''as NombreDocumento,''as  InicioVigencia,'' as FinVigencia, " +
                        "(select top 1 isnull(NombreDocumento,'') from documento as d1 where d1.NumRegistro=m.NumRegistro and Catalogo_Documento_ID=11 ) as rfc," +
                        "(select top 1 isnull(NombreDocumento, '') from documento as d1 where d1.NumRegistro = m.NumRegistro and Catalogo_Documento_ID = 12) as curp," +
                        " CONCAT(m.TelCelular, ',', m.TelCasa) as telefono, m.Email,m.FechaNacimiento , " +
                        " isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
                        " where NumRegistro = m.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp  " +
                        "from DatosGeneralesStarStaf as m " +
                        //"inner join ( select max(FechaModi)as FechaModi,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi=m.FechaModi and b.idmedico= m.IdMedico  " +
                        "inner join Estatus as es on m.Estatus_ID=es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
                        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed "+
                        "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro "+
                        "left join Especialidad as ED on ED.Especialidad_ID = EXS.Especialidad_ID ";
                    
                    //  "left join documento as d on d.NumRegistro = m.NumRegistro  " +
                    // "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro " + 
                    //"left join Especialidad as e on e.Especialidad_ID = d.idEspecialidad"+
                    w = " WhErE DATEDIFF(day,m.FechaModi, getdate() )>=30 and (m.Estatus_ID != 17 and m.Estatus_ID != 13) "; //No se muestran las solicitures en estado de alta y certificación dentro de las solicitudes con mas de 30 dias de inactividad

                }
                if (op == 3)
                {
                    SelectQuery = " select m.NumRegistro,m.NumRegistro as folio,m.TipoPersona_id,concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno, ' ', m.RazonSocial) as nombre,m.Jerarquia_ID,j.ValorSAP,e.Descripcion as especialidad,es.Descripcion as estatus, " +
                        " h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina,isnull(d.InicioVigencia, '') as FinVigencia,isnull(d.NombreDocumento, '') as NombreDocumento,isnull(m.FechaSAP,'') as FechaSAP,isnull(m.FechaRegistro,'') as FechaRegistro,m.CredencialGenerada ,DATEDIFF(day, getdate(),isnull(d.InicioVigencia,getdate()) ) as DiasMod, " +
                        " m.rfc as RFCProv, exs.ProveedorSAP_ID, ED.CuentaAsociada, " +
                        " m.folio as NumCert, " +
                        " ''as  InicioVigencia, " +
                        " ''as NombreDocumento,''as  InicioVigencia,'' as FinVigencia , " +
                        "(select top 1 isnull(NombreDocumento,'') from documento as d1 where d1.NumRegistro=m.NumRegistro and Catalogo_Documento_ID=11 ) as rfc," +
                        "(select top 1 isnull(NombreDocumento, '') from documento as d1 where d1.NumRegistro = m.NumRegistro and Catalogo_Documento_ID = 12) as curp," +
                        " CONCAT(m.TelCelular, ',', m.TelCasa) as telefono, m.Email,m.FechaNacimiento , " +
                        " isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id " +
                        " where NumRegistro = m.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp  " +
                        "from DatosGeneralesStarStaf as m " +
                        "inner join ( select max(FechaModi)as FechaModi ,idmedico from DatosGeneralesStarStaf group by idmedico) as b on b.FechaModi=m.FechaModi and b.idmedico= m.IdMedico  " +
                        "inner join Estatus as es on m.Estatus_ID=es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
                        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed " +
                        "left join documento as d on d.NumRegistro = m.NumRegistro " +
                        "left join Especialidad as e on e.Especialidad_ID = d.idEspecialidad  ";
                        // "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro " + 
                        w=" WhErE d.NombreOriginal!=''  and year(d.InicioVigencia)!=1900  ";

                }
                if (op == 4)
                {
                    SelectQuery = " select m.NumRegistro,m.NumRegistro as folio,m.TipoPersona_id,concat(m.Nombre, ' ', m.ApellidoPaterno, ' ', m.ApellidoMaterno, ' ', m.RazonSocial) as nombre,m.Jerarquia_ID,j.ValorSAP," +
                        //"e.Descripcion as especialidad,"+
                        " m.folio as NumCert, exs.ProveedorSAP_ID, ED.CuentaAsociada, " +
                        " m.rfc as RFCProv, " +
                        "es.Descripcion as estatus, " +
                        " h1.Abreviacion as inicia, isnull(h2.Abreviacion, '') as termina," +
                        //"isnull(d.InicioVigencia, '') as FinVigencia,isnull(d.NombreDocumento, '') as NombreDocumento,"+
                        "isnull(m.FechaSAP,'') as FechaSAP,isnull(m.FechaRegistro,'') as FechaRegistro,m.CredencialGenerada ,DATEDIFF(day, getdate(),isnull(m.FechaModi,getdate()) ) as DiasMod, " +
                        "''as NombreDocumento,''as  InicioVigencia,'' as FinVigencia, " +
                        "(select top 1 isnull(NombreDocumento,'') from documento as d1 where d1.NumRegistro=m.NumRegistro and Catalogo_Documento_ID=11 ) as rfc,"+
                        "(select top 1 isnull(NombreDocumento, '') from documento as d1 where d1.NumRegistro = m.NumRegistro and Catalogo_Documento_ID = 12) as curp,"+
                        " CONCAT(m.TelCelular, ',', m.TelCasa) as telefono, m.Email,m.FechaNacimiento, " +
                        " isnull(( SELECT STUFF( (select  ', ' + descripcion from EspecialidadesXSolicitud as a  inner join especialidad as b on a.especialidad_id = b.especialidad_id "+
                        " where NumRegistro = m.NumRegistro FOR XML PATH('')),1,2, '')),'') as esp  " +
                        " from DatosGeneralesStarStaf as m " +
                    "inner join ( select max(FechaModi)as FechaModi ,NumRegistro from DatosGeneralesStarStaf group by NumRegistro) as b on b.FechaModi=m.FechaModi and b.NumRegistro= m.NumRegistro " +
                    "inner join Estatus as es on m.Estatus_ID=es.Estatus_ID " +
                        "inner join UnidadesMedicas as h1 on m.Id_UnidadMed = h1.Id_UnidadMed " +
                        "inner join Jerarquia as j on j.Jerarquia_ID = m.Jerarquia_ID " +
                        "left join UnidadesMedicas as h2 on m.UnidadTerminoRegistro = h2.Id_UnidadMed "+
                        "left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro "+
                        "left join Especialidad as ED on ED.Especialidad_ID = EXS.Especialidad_ID ";// +
                                                                                                  //    "left join documento as d on d.NumRegistro = m.NumRegistro and d.Catalogo_Documento_ID = 10 " +
                                                                                                  //     "left join Especialidad as e on e.Especialidad_ID = d.idEspecialidad  ";
                                                                                                  // " left join EspecialidadesXSolicitud exs on exs.NumRegistro = m.NumRegistro ";

                }


                if (Condiciones.Length > 0)
                {
                    if (w!="")
                    {
                        w += " and ";
                    }
                    else
                    {
                        w += " where";
                    }
                }
                var Query = " ep.Codigo";
                Query = SelectQuery+w + Condiciones + "  order by termina, Nombre "; 

                var solicitudes = fn.EjectQDt(Query);
                var solicitudes2 = new DataTable();

                if (exp > 0)
                {
                    for (int i = solicitudes.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = solicitudes.Rows[i];
                        if (fn.DocFaltantesXid(Int32.Parse(dr[0].ToString())) != "" && exp == 2)
                        {
                            dr.Delete();
                          //  solicitudes.Rows.Remove(r);
                        }
                        if (fn.DocFaltantesXid(Int32.Parse(dr[0].ToString())) != "" && exp == 1)
                        {
                            dr.Delete();
                            //solicitudes.Rows.Remove(r);
                        }
                    }
                    solicitudes.AcceptChanges();
                }

                if (docF != "0")
                {
                   
                    for (int i = solicitudes.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = solicitudes.Rows[i];
                        var faltantes = fn.DocFaltantesXid(Int32.Parse(dr[0].ToString()));
                       
                        if (faltantes == "")
                        {
                            //solicitudes.Rows.Remove(r);
                            dr.Delete();
                        }
                        else
                        {
                            var docs = docF.Split(',');
                            var contiene = false;
                            foreach (string d in docs) {
                                
                                var idDoc = Convert.ToInt32(d);
                                var doc = db.Catalogo_Documento.Where(x => x.Catalogo_Documento_ID == idDoc).Select(x => x.Documento).FirstOrDefault();
                                if (doc != null)
                                 {
                                   if (faltantes.Contains(doc))
                                      {
                                        //solicitudes.Rows.Remove(dr);
                                        contiene = true;
                                        //dr.Delete();
                                     }
                                 }
                            }
                            if (!contiene) {
                                dr.Delete();
                            }
                        }

                    }
                }
                solicitudes.AcceptChanges();
                //solicitudes = solicitudes2;
            List<lista> l = new List<lista>();
            foreach (DataRow r in solicitudes.Rows)
            {
                    //var sql = "select c.Documento, d.completo, c.TipoDocumento_ID from Catalogo_Documento c left join Documento d on d.Catalogo_Documento_ID = c.Catalogo_Documento_ID and d.NumRegistro =" + id + " ";

                    //var ad1 = fn.EjectQJson(sql);



                    var fal = fn.DocFaltantesXid(Int32.Parse(r["NumRegistro"].ToString()));
                    var idaux = Int32.Parse(r["NumRegistro"].ToString());
                    //var dg = db.DatosGeneralesStarStaf.Find(idaux);
                    //var telefono = "";
                    //telefono = telefono + dg.TelCasa;
                    //if (telefono.Length > 0) { telefono = telefono + ", "; }
                    //telefono = telefono + dg.TelCelular;
                    //if (telefono.Length > 0) { telefono = telefono + ", "; }
                    //telefono = telefono + dg.TelConsultorio1;
                    //if (telefono.Length > 0) { telefono = telefono + ", "; }
                    //telefono = telefono + dg.TelConsultorio2;

                    var ex2 = "Si";
                if (fal != "")
                    ex2 = "No";

                    //string idt = DateTime.Now.ToString("dd") + "/" + DateTime.Now.ToString("MM") + "/" + DateTime.Now.ToString("yyyy") + " 00:00:00";
                    var dh = DateTime.Now;
                    //var dh = Convert.ToDateTime(idt);
                    DateTime daux = Convert.ToDateTime(r["FechaSAP"].ToString());
                    //var ay = yearVence + 1;
                    var dn = daux.AddDays(yearVence);

                    var df = Convert.ToInt32(dias(dn, dh));
                    var final = df + "";

                    //if (df == 0)
                    //{
                    //    final = "Vence hoy";
                    //}
                    //if (df < 0)
                    //{
                    //    final = "Vencidos";
                    //}



                    var Aseg = fn.AsegxId(Int32.Parse(r["NumRegistro"].ToString()));
                    if (vencimiento > 0) {
                        var agrega = false;
                        switch (vencimiento) {
                            case 1:
                                if (Int32.Parse(r["DiasMod"].ToString()) <= 30) {
                                    agrega = true;
                                }
                                break;
                            case 2:
                                if (Int32.Parse(r["DiasMod"].ToString()) >= 31 && Int32.Parse(r["DiasMod"].ToString()) <= 60)
                                {
                                    agrega = true;
                                }
                                break;
                            case 3:
                                if (Int32.Parse(r["DiasMod"].ToString()) >= 61 && Int32.Parse(r["DiasMod"].ToString()) <= 90)
                                {
                                    agrega = true;
                                }
                                break;
                            case 4:
                                if (Int32.Parse(r["DiasMod"].ToString()) >= 91 && Int32.Parse(r["DiasMod"].ToString()) <= 120)
                                {
                                    agrega = true;
                                }
                                break;
                            case 5:
                                if (Int32.Parse(r["DiasMod"].ToString()) >= 120)
                                {
                                    agrega = true;
                                }
                                break;
                            case 6:
                                if (r["DiasMod"].ToString() == "") {
                                    agrega = true;
                                }
                                break;
                            case 7:
                                if (Int32.Parse(r["DiasMod"].ToString()) < 0)
                                {
                                    agrega = true;
                                }
                                break;
                        }

                        

                        if (agrega) {
                            var aux = new lista()
                            {
                                id = Int32.Parse(r["NumRegistro"].ToString()),
                                hini = r["inicia"].ToString(),// db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                                hfin = r["termina"].ToString(),
                                status = r["estatus"].ToString(),
                                NumCertificacion = r["NumCert"].ToString(),
                                TipoPersona = r["TipoPersona_id"].ToString() == "1" ? "FISICA" : "MORAL",
                                priv = r["ValorSAP"].ToString(),
                                idMedico = r["folio"].ToString(),
                                Medico = r["nombre"].ToString(),
                                Especialidad = r["esp"].ToString(),//   fn.EspecialidadesxId(Int32.Parse(r[0].ToString())),
                                FechaR = r["FechaRegistro"].ToString().Substring(0, 10),
                                FechaSap = (r["FechaSAP"].ToString().Substring(0, 10) != "01/01/1900" ? r["FechaSAP"].ToString().Substring(0, 10) : ""),
                                Exp = ex2,
                                DocPen = fal,
                                Aseg = Aseg,
                                Crede = Int32.Parse(r["CredencialGenerada"].ToString()) == 1 ? "Si" : "No",
                                dias = r["DiasMod"].ToString(),//(Int32.Parse(r["DiasMod"].ToString()) < 0 ? "vencido" : r["DiasMod"].ToString()),
                                dias1 = final,
                                ndoc = r["NombreDocumento"].ToString(),
                                inivig = (r["InicioVigencia"].ToString().Length > 0 ? r["InicioVigencia"].ToString().Substring(0, 10) : ""),
                                finvig = (r["FinVigencia"].ToString().Length > 0 ? r["FinVigencia"].ToString().Substring(0, 10) : ""),
                                correo = r["Email"].ToString(),
                                telefono = r["telefono"].ToString().TrimEnd(','),
                                rfc = r["RFCProv"].ToString(),// db.Documento.Where(k=> k.NumRegistro == idaux && k.Catalogo_Documento_ID== 11).Select( k => k.NombreDocumento).FirstOrDefault(),
                                curp = r["curp"].ToString(),//     db.Documento.Where(k => k.NumRegistro == idaux && k.Catalogo_Documento_ID == 12).Select(k => k.NombreDocumento).FirstOrDefault(),
                                fechanac = r["FechaNacimiento"].ToString(),
                                ProveedorSAP_ID = r["ProveedorSAP_ID"].ToString(),
                                CuentaAsociada = r["CuentaAsociada"].ToString(),
                            };
                            l.Add(aux);
                        }
                    } else
                    if (idAseg!="0") {
                        //var ase = db.Aseguradoras.Where(x => x.NumAseguradora == idAseg).Select(x => x.Nombre).FirstOrDefault();
                        if ( Aseg.Contains(aseg)) {
                            var aux = new lista()
                            {
                                id = Int32.Parse(r["NumRegistro"].ToString()),
                                hini = r["inicia"].ToString(),// db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                                hfin = r["termina"].ToString(),
                                status = r["estatus"].ToString(),
                                NumCertificacion = r["NumCert"].ToString(),
                                TipoPersona = r["TipoPersona_id"].ToString() == "1" ? "FISICA" : "MORAL",
                                priv = r["ValorSAP"].ToString(),
                                idMedico = r["folio"].ToString(),
                                Medico = r["nombre"].ToString(),
                                Especialidad = r["esp"].ToString(),//   fn.EspecialidadesxId(Int32.Parse(r[0].ToString())),
                                FechaR = r["FechaRegistro"].ToString().Substring(0, 10),
                                FechaSap = (r["FechaSAP"].ToString().Substring(0, 10) != "01/01/1900" ? r["FechaSAP"].ToString().Substring(0, 10) : ""),
                                Exp = ex2,
                                DocPen = fal,
                                Aseg = Aseg,
                                Crede = Int32.Parse(r["CredencialGenerada"].ToString()) == 1 ? "Si" : "No",
                                dias = r["DiasMod"].ToString(),// (Int32.Parse(r["DiasMod"].ToString()) < 0 ? "vencido" : r["DiasMod"].ToString()),
                                dias1 = final,
                                ndoc = r["NombreDocumento"].ToString(),
                                inivig = (r["InicioVigencia"].ToString().Length > 0 ? r["InicioVigencia"].ToString().Substring(0, 10) : ""),
                                finvig = (r["FinVigencia"].ToString().Length > 0 ? r["FinVigencia"].ToString().Substring(0, 10) : ""),
                                correo = r["Email"].ToString(),
                                telefono = r["telefono"].ToString().TrimEnd(','),
                                rfc = r["RFCProv"].ToString(),// db.Documento.Where(k=> k.NumRegistro == idaux && k.Catalogo_Documento_ID== 11).Select( k => k.NombreDocumento).FirstOrDefault(),
                                curp = r["curp"].ToString(),//     db.Documento.Where(k => k.NumRegistro == idaux && k.Catalogo_Documento_ID == 12).Select(k => k.NombreDocumento).FirstOrDefault(),
                                fechanac = r["FechaNacimiento"].ToString(),
                                ProveedorSAP_ID = r["ProveedorSAP_ID"].ToString(),
                                CuentaAsociada = r["CuentaAsociada"].ToString(),
                            };
                            l.Add(aux);
                        }
                    }
                    else {
                        var aux = new lista()
                        {
                            id = Int32.Parse(r["NumRegistro"].ToString()),
                            hini = r["inicia"].ToString(),// db.UnidadesMedicas.Where(y => y.Id_UnidadMed == d.Id_UnidadMed).Select(y => y.NombreUnidad).FirstOrDefault(),
                            hfin = r["termina"].ToString(),
                            status = r["estatus"].ToString(),
                            NumCertificacion = r["NumCert"].ToString(),
                            TipoPersona = r["TipoPersona_id"].ToString() == "1" ? "FISICA" : "MORAL",
                            priv = r["ValorSAP"].ToString(),
                            idMedico = r["folio"].ToString(),
                            Medico = r["nombre"].ToString(),
                            Especialidad = r["esp"].ToString(),//   fn.EspecialidadesxId(Int32.Parse(r[0].ToString())),
                            FechaR = r["FechaRegistro"].ToString().Substring(0, 10),
                            FechaSap = (r["FechaSAP"].ToString().Substring(0, 10) != "01/01/1900" ? r["FechaSAP"].ToString().Substring(0, 10) : ""),
                            Exp = ex2,
                            DocPen = fal,
                            Aseg = Aseg,
                            Crede = Int32.Parse(r["CredencialGenerada"].ToString()) == 1 ? "Si" : "No",
                            dias = r["DiasMod"].ToString(),//(Int32.Parse(r["DiasMod"].ToString()) < 0 ? "vencido" : r["DiasMod"].ToString()),
                            dias1 = final,
                            ndoc = r["NombreDocumento"].ToString(),
                            inivig = (r["InicioVigencia"].ToString().Length > 0 ? r["InicioVigencia"].ToString().Substring(0, 10) : ""),
                            finvig = (r["FinVigencia"].ToString().Length > 0 ? r["FinVigencia"].ToString().Substring(0, 10) : ""),
                            correo = r["Email"].ToString(),
                            telefono = r["telefono"].ToString().TrimEnd(','),
                            rfc = r["RFCProv"].ToString(),// db.Documento.Where(k=> k.NumRegistro == idaux && k.Catalogo_Documento_ID== 11).Select( k => k.NombreDocumento).FirstOrDefault(),
                            curp = r["curp"].ToString(),//     db.Documento.Where(k => k.NumRegistro == idaux && k.Catalogo_Documento_ID == 12).Select(k => k.NombreDocumento).FirstOrDefault(),
                            fechanac = r["FechaNacimiento"].ToString(),
                        };

                        try {
                            aux.ProveedorSAP_ID = (r["ProveedorSAP_ID"] != null && r["ProveedorSAP_ID"].ToString() != "undefined") ? r["ProveedorSAP_ID"].ToString() : "";
                            aux.CuentaAsociada = r["CuentaAsociada"].ToString();
                        }
                        catch (Exception) {
                            aux.ProveedorSAP_ID = "";
                            aux.CuentaAsociada = "";
                        }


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

        public ActionResult generaXcel(int op, string h1, string h2, int es, int pSAP, string idm, string nombre,
            string esp, string FechaRegIni, string FechaRegFin, string FechaSAPIni, string FechaSAPFin, int exp, string docF,
            string aseg, string cred, int vencimiento, int yearVence, string idAseg)
        {

            try
            {
                var name = "";

                if (op == 0) { name = "Documentos próximos a vencer"; }
                else if (op == 1) { name = "Médicos próximos a vencer sus permisos temporales en SAP"; }
                else if (op == 2) { name = "Solicitudes con más de 30 días sin movimiento"; }
                else if (op == 3) { name = "Documentos IFE o Pasaporte próximos a vencer"; }
                else if (op == 4) { name = "Reporte Medicos - Filtros"; }

                var Usuario = Session["UserID"].ToString();
                var subPath = "~/Documentos/";
                var fname = name + ".xlsx";
                try
                {
                    string filePath = string.Empty;
                    string path = Server.MapPath("~/Documentos/");

                    filePath = path + Path.GetFileName(name + ".xlsx");
                    System.IO.File.Delete(filePath);
                }
                catch (Exception er)
                {
                    Console.WriteLine("No existe el archivo");
                }
                System.IO.Directory.CreateDirectory(Server.MapPath(subPath));
                var RFisica = Path.Combine(Server.MapPath(subPath), fname);

                var returl = subPath.Replace("~", "..") + fname;
                Color azulStar2 = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");

                using (var target = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(RFisica)))
                {
                    var ws = target.Workbook.Worksheets.Add("Hoja 1");
                    var rw = 2;
                    ExcelRange cols = ws.Cells["A:XFD"];
                    var res2 = 0;

                    List<lista> res = new List<lista>();
                    res = Repo(op, h1, h2, es, pSAP, idm, nombre, esp, FechaRegIni, FechaRegFin, FechaSAPIni, FechaSAPFin, exp, docF, aseg, cred, vencimiento, yearVence, idAseg);

                    //var res = 1;// fn.ConsultaReporte(Usuario, nombre, hospital, folio, noregistroIni, noregistroFin, FechaIni, FechaFin, orden);
                    var mer = rw;
                    if (res.Count() == 0)
                    {
                        rw++;
                    }
                    var h = "";
                    var count = 0;
                    var TOTAL = 0;
                    var hac = "";
                    foreach (lista itm in res)
                    {
                        
                        if (hac == "") {
                            hac = itm.hfin;
                        }
                        if (hac!= itm.hfin) {
                            ws.SetValue(rw, 2, "Total "+ hac);
                            ws.SetValue(rw, 3, count);
                            hac = itm.hfin;
                            count = 0;
                            rw = rw + 1;
                        }
                        TOTAL = TOTAL + 1;
                        count = count + 1;
                        if (op == 0) {

                            //string Opinion = "OPINIÓN DE CUMPLIMIENTO DE OBLIGACIONES FISCALES (NO MAYOR A 1 MES)";
                            //int OpiDays = 30;

                            //string Comprobante = "COMPROBANTE DE DOMICILIO FISCAL (NO MAYOR A TRES MESES)";
                            //int ComDays = 90;

                            //string Edo = "ESTADO DE CUENTA BANCARIO, DONDE SE VISUALICE CUENTA Y CLABE (NO MAYOR A 3 MESES)";
                            //int EdoDays = 90;

                            //if (itm.ndoc.Equals(Opinion))
                            //{
                            //    itm.dias = (OpiDays - Convert.ToInt32(itm.dias)).ToString();
                            //}

                            //else if (itm.ndoc.Equals(Comprobante))
                            //{
                            //    itm.dias = (ComDays - Convert.ToInt32(itm.dias)).ToString();

                            //}

                            //else if (itm.ndoc.Equals(Edo))
                            //{
                            //    itm.dias = (EdoDays - Convert.ToInt32(itm.dias)).ToString();

                            //}

                            //else {
                            //    itm.dias = (90 - Convert.ToInt32(itm.dias)).ToString();
                            //}



                            if (Convert.ToInt32(itm.dias) < 0) {
                                itm.dias = "0";
                            }

                            ws.SetValue(rw, 2, itm.hini);
                            ws.SetValue(rw, 3, itm.status);
                            ws.SetValue(rw, 4, itm.Medico);
                            ws.SetValue(rw, 5, itm.Especialidad);
                            ws.SetValue(rw, 6, itm.ndoc);
                            ws.SetValue(rw, 7, itm.inivig);
                            ws.SetValue(rw, 8, itm.dias);
                            //ws.SetValue(rw, 9, itm.ndoc.TrimEnd(','));
                            //ws.SetValue(rw, 10, itm.inivig);
                            //ws.SetValue(rw, 11, itm.finvig);
                            //ws.SetValue(rw, 12, itm.FechaR);
                            //ws.SetValue(rw, 13, itm.FechaSap);
                            //ws.SetValue(rw, 14, itm.Crede);                            
                            //ws.SetValue(rw, 15, itm.dias);
                        }
                       
                        if (op == 1)
                        {
                            string idt = DateTime.Now.ToString("dd") + "/" + DateTime.Now.ToString("MM") + "/" + DateTime.Now.ToString("yyyy") + " 00:00:00";
                            //var dh = DateTime.Now;
                            var dh = Convert.ToDateTime(idt);
                            DateTime daux = Convert.ToDateTime(itm.FechaSap + " 23:59:59") ;
                            var dn = daux.AddDays(yearVence);

                            var df = Convert.ToInt32(dias(dn, dh));
                            var final = df + "";
                            if (df < 0)
                                final = "Vencidos";
                            ws.SetValue(rw, 2, itm.hini);
                            ws.SetValue(rw, 3, itm.hfin);
                            ws.SetValue(rw, 4, itm.status);
                            ws.SetValue(rw, 5, itm.priv);
                            ws.SetValue(rw, 6, itm.idMedico);
                            ws.SetValue(rw, 7, itm.Medico);
                            ws.SetValue(rw, 8, itm.Especialidad);
                            ws.SetValue(rw, 9, itm.FechaR);
                            ws.SetValue(rw, 10, itm.FechaSap);
                            ws.SetValue(rw, 11, itm.Crede);
                            ws.SetValue(rw, 12, itm.DocPen);
                            ws.SetValue(rw, 13, itm.Aseg);
                            ws.SetValue(rw, 14, final);
                        }

                        if (op == 2)
                        {
                            ws.SetValue(rw, 2, itm.NumCertificacion);
                            ws.SetValue(rw, 3, itm.hini);
                            //ws.SetValue(rw, 3, itm.hfin);
                            ws.SetValue(rw, 4, itm.status);
                            //ws.SetValue(rw, 5, itm.priv);
                            //ws.SetValue(rw, 6, itm.idMedico);
                            ws.SetValue(rw, 5, itm.Medico);
                            ws.SetValue(rw, 6, itm.Especialidad);
                            ws.SetValue(rw, 7, itm.ProveedorSAP_ID);
                            ws.SetValue(rw, 8, itm.CuentaAsociada);
                            ws.SetValue(rw, 9, itm.FechaR);
                            //ws.SetValue(rw, 10, itm.FechaSap);
                            //ws.SetValue(rw, 11, itm.Crede);
                            ws.SetValue(rw, 10, itm.correo);
                            ws.SetValue(rw, 11, itm.dias);
                            ws.SetValue(rw, 12, itm.DocPen);


                        }

                      
                        if (op == 3)
                        {
                            ws.SetValue(rw, 2, itm.hini);
                            ws.SetValue(rw, 3, itm.hfin);
                            ws.SetValue(rw, 4, itm.status);
                            ws.SetValue(rw, 5, itm.priv);
                            ws.SetValue(rw, 6, itm.idMedico);
                            ws.SetValue(rw, 7, itm.Medico.TrimStart());
                            ws.SetValue(rw, 8, itm.Especialidad);
                            ws.SetValue(rw, 9, itm.FechaR);
                            ws.SetValue(rw, 10, itm.FechaSap);
                            ws.SetValue(rw, 11, itm.Crede);
                            ws.SetValue(rw, 12, itm.DocPen);
                            ws.SetValue(rw, 13, itm.Aseg);
                            ws.SetValue(rw, 14, itm.dias);
                        }
                        if (op == 4)
                        {
                            ws.SetValue(rw, 2, itm.NumCertificacion);
                            ws.SetValue(rw, 3, itm.hini);
                            ws.SetValue(rw, 4, itm.status);
                            ws.SetValue(rw, 5, itm.Medico.TrimStart());
                            ws.SetValue(rw, 6, itm.Especialidad);
                            ws.SetValue(rw, 7, itm.ProveedorSAP_ID);
                            ws.SetValue(rw, 8, itm.CuentaAsociada);
                            ws.SetValue(rw, 9, itm.FechaR);
                            ws.SetValue(rw, 10, itm.correo);
                            ws.SetValue(rw, 11, itm.telefono);                            
                            ws.SetValue(rw, 12, itm.rfc);
                            ws.SetValue(rw, 13, itm.TipoPersona);
                            ws.SetValue(rw, 14, itm.DocPen);

                            //ws.SetValue(rw, 6, itm.idMedico);
                            //ws.SetValue(rw, 14, itm.telefono);
                            //ws.SetValue(rw, 15, itm.rfc);
                            //ws.SetValue(rw, 16, itm.curp);
                            //ws.SetValue(rw, 17, itm.fechanac.Substring(0,10));
                            //ws.SetValue(rw, 18, itm.Aseg);
                            //ws.SetValue(rw, 13, itm.dias);
                        }
                        rw++;
                    }
                    ws.SetValue(rw, 2, "Total " + hac);
                    ws.SetValue(rw, 3, count);
                    rw++;
                    //ws.SetValue(rw, 2, h);//hospital
                    //ws.SetValue(rw, 3, count.ToString());//hospital
                    TOTAL = TOTAL ;
                    ws.SetValue(rw, 2, "TOTAL DE SOLICITUDES");//hospital
                    ws.SetValue(rw , 3, TOTAL.ToString());//hospital
                    res2 = rw;


                    //   ws.InsertRow(rw, 1);

                    if (op > 0 && op < 4 && op !=2)
                    {
                        using (var rng = ws.Cells["A" + rw + ":N" + rw])
                        {
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                            rng.Style.Font.Color.SetColor(Color.White);
                        }
                    }
                    else if (op == 4)
                    {
                        using (var rng = ws.Cells["A" + rw + ":L" + rw])
                        {
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                        }
                    }

                    else if (op == 2)
                    {
                        using (var rng = ws.Cells["A" + rw + ":J" + rw])
                        {
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                        }
                    }
                    else if (op == 0)
                    {
                        using (var rng = ws.Cells["A" + rw + ":H" + rw])
                        {
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                        }
                    }
                    else {
                        using (var rng = ws.Cells["A" + rw + ":O" + rw])
                        {
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar2);
                        }
                    }
                    
                    rw++;

                    //Write the headers and style them
                

                    if (op == 0) {
                        ws.Cells["B1"].Value = "Centro de registro";
                        ws.Cells["C1"].Value = "Estatus";
                        ws.Cells["D1"].Value = "Proveedor";
                        ws.Cells["E1"].Value = "Tipo de Proveedor";
                        ws.Cells["F1"].Value = "Documento";
                        ws.Cells["G1"].Value = "Fin Vigencia";
                        ws.Cells["H1"].Value = "Días para vencer";
                        //ws.Cells["I1"].Value = "Certificado";
                        //ws.Cells["J1"].Value = "Inicio vigencia";
                        //ws.Cells["K1"].Value = "Término vigencia";
                        //ws.Cells["L1"].Value = "Fecha Registro";
                        //ws.Cells["M1"].Value = "Fecha SAP";
                        //ws.Cells["N1"].Value = "Cred Virtual Entragada";                        
                        //ws.Cells["O1"].Value = "Días";
                    }
                    if (op == 1)
                    {
                        ws.Cells["B1"].Value = "Hospital dónde se hace registro";
                        ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
                        ws.Cells["D1"].Value = "Estatus";
                        ws.Cells["E1"].Value = "Privilegios SAP";
                        ws.Cells["F1"].Value = "Id Medico";
                        ws.Cells["G1"].Value = "Medico";
                        ws.Cells["H1"].Value = "Especialidad";
                        ws.Cells["I1"].Value = "Fecha Registro";
                        ws.Cells["J1"].Value = "Fecha SAP";
                        ws.Cells["K1"].Value = "Cred Virtual Entragada";
                        ws.Cells["L1"].Value = "Documentos Pendientes";
                        ws.Cells["M1"].Value = "Aseguradora";
                        ws.Cells["N1"].Value = "Días";
                    }
                    if (op == 2)
                    {
                        ws.Cells["B1"].Value = "Número de certificación";
                        ws.Cells["C1"].Value = "Hospital dónde se hace registro";
                        ws.Cells["D1"].Value = "Estatus";
                        ws.Cells["E1"].Value = "Proveedor";
                        ws.Cells["F1"].Value = "Tipo Proveedor";

                        ws.Cells["G1"].Value = "Proveedor SAP ID";
                        ws.Cells["H1"].Value = "Cuenta Asociada";

                        ws.Cells["I1"].Value = "Fecha Registro";
                        ws.Cells["J1"].Value = "Correo";
                        ws.Cells["K1"].Value = "Dias sin Movimiento";
                        ws.Cells["L1"].Value = "Documentos Pendientes";


                        //ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
                        //ws.Cells["E1"].Value = "Privilegios SAP";
                        //ws.Cells["F1"].Value = "Id Medico";
                        //ws.Cells["J1"].Value = "Fecha SAP";
                        //ws.Cells["K1"].Value = "Cred Virtual Entragada";
                    }
                    if (op == 3)
                    {
                        ws.Cells["B1"].Value = "Hospital dónde se hace registro";
                        ws.Cells["C1"].Value = "Hospital dónde se terminó registro";
                        ws.Cells["D1"].Value = "Estatus";
                        ws.Cells["E1"].Value = "Privilegios SAP";
                        ws.Cells["F1"].Value = "Id Medico";
                        ws.Cells["G1"].Value = "Medico";
                        ws.Cells["H1"].Value = "Especialidad";
                        ws.Cells["I1"].Value = "Fecha Registro";
                        ws.Cells["J1"].Value = "Fecha SAP";
                        ws.Cells["K1"].Value = "Cred Virtual Entragada";
                        ws.Cells["L1"].Value = "Documentos Pendientes";
                        ws.Cells["M1"].Value = "Aseguradora";
                        ws.Cells["N1"].Value = "Días";
                    }
                    if (op == 4)
                    {
                        ws.Cells["B1"].Value = "Número de Certificación";
                        ws.Cells["C1"].Value = "Centro de registro";
                        ws.Cells["D1"].Value = "Estatus";
                        ws.Cells["E1"].Value = "Proveedor";
                        //ws.Cells["F1"].Value = "Id Proveedor";
                        ws.Cells["F1"].Value = "Tipo de Proveedor";
                        ws.Cells["G1"].Value = "Proveedor SAP ID";
                        ws.Cells["H1"].Value = "Cuenta Asociada";

                        ws.Cells["I1"].Value = "Fecha Registro";
                        ws.Cells["J1"].Value = "Correo";
                        ws.Cells["K1"].Value = "Teléfonos";
                        ws.Cells["L1"].Value = "RFC";
                        ws.Cells["M1"].Value = "Tipo Persona";
                        ws.Cells["N1"].Value = "Documentos pendientes";
                        ws.Column(9).Width = 200;
                        //ws.Cells["N1"].Value = "Telefonos";
                        //ws.Cells["O1"].Value = "CURP";
                        //ws.Cells["P1"].Value = "RFC";
                        //ws.Cells["Q1"].Value = "Fecha de nacimiento";
                        //ws.Cells["R1"].Value = "Aseguradora";
                        //ws.Cells["M1"].Value = "Dias sin Movimiento";
                    }


                    ws.View.FreezePanes(2, 1);

                    if (op > 0 && op < 4 && op != 2)
                    {
                        Color azulStar = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");
                        using (var rng = ws.Cells["A1:N1"])
                        {
                            rng.Style.Font.Bold = true;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                        }
                    }
                    else if (op == 4) {
                        Color azulStar = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");
                        using (var rng = ws.Cells["A1:N1"])
                        {
                            rng.Style.Font.Bold = true;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                        }
                    }
                    else if (op == 0)
                    {
                        Color azulStar = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");
                        using (var rng = ws.Cells["A1:H1"])
                        {
                            rng.Style.Font.Bold = true;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                        }
                    }
                    else if (op == 2)
                    {
                        Color azulStar = System.Drawing.ColorTranslator.FromHtml("#1a9cdc");
                        using (var rng = ws.Cells["A1:J1"])
                        {
                            rng.Style.Font.Bold = true;
                            rng.Style.Font.Color.SetColor(Color.White);
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                        }
                    }
                    else
                    {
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
                    }
                    
                    //using (var rng = ws.Cells["A1:A" + res2])
                    //{
                    //    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //    rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                    //}
                    //using (var rng = ws.Cells["I1:I" + res2])
                    //{
                    //    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //    rng.Style.Fill.BackgroundColor.SetColor(azulStar);
                    //}

                    //Console.WriteLine("{0:HH.mm.ss}
                    ws.Cells[1, 1, res2, 12].AutoFitColumns(30); //Autofit columns and lock and format cells...", DateTime.Now);
                    if (op == 4)
                    {
                        //ws.Column(12).Width = 150;

                    }
                    var ro = res2 + 1;
                    //ws.Column(1).Width = 5;
                    //ws.Column(2).Width = 20;
                    //ws.Column(12).Width = 70;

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

        public int dias(DateTime d1, DateTime d2)
        {
            return (d1 - d2).Days;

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


    }
}
