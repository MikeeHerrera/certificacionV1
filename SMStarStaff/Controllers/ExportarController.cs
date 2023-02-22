using SMStarStaff.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class ExportarController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public FuncionesGenericas FN = new FuncionesGenericas();
        // GET: Exportar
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
            var jerarquia = db.Jerarquia.Where(x => x.Activo == 1).OrderBy(x => x.Descripcion_Jerarquia).ToList();
            ViewBag.Jerarquia = jerarquia;
            ViewBag.UniMed = UniMed;

            ViewBag.Est = est;
            return PartialView("Index");
        }

        public ActionResult Consulta(string nombre, string hospital, string noregistroIni, string noregistroFin, string FechaIni,
                                    string FechaFin, string orden, string hospitalT, int permisos,string folio)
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

                Condiciones += " d.Estatus_ID = 8 ";

                if (folio != "")
                {
                    if (Condiciones.Length > 0) { Condiciones += " and "; }
                    Condiciones += " d.IdMedico  like  '" + folio + "' ";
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
                    if (orden == "1") orderby = " order by um.Codigo,NumRegistro   ";
                    if (orden == "2") orderby = " order by NumRegistro ";
                    if (orden == "3") orderby = " order by  d.Nombre ";
                    if (orden == "4") orderby = " order by NumRegistro ";
                    //if (orden == 4) orderby = "order by d.FechaRegistro";
                }

                    var sql = " select d.IdMedico, es.Descripcion, um.NombreUnidad, " +
                                " CONCAT(d.Nombre,' ', d.ApellidoPaterno,+' '+d.ApellidoMaterno) as nombre, " +
                                " isnull( STUFF((SELECT ', ' + NombreDocumento from documento  where NumRegistro=d.NumRegistro and Catalogo_Documento_ID=1 FOR XML PATH ('')),1,2, ''),'') as tit " +
                                " , d.NumRegistro," +
                                " (select count(d1.Documento_ID)as total from documento d1 inner join Catalogo_Documento cd on cd.Catalogo_Documento_ID = d1.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro and cd.TipoDocumento_ID in (2) and d1.completo = 1) as completosAdm, " +
                                " (select count(d1.Documento_ID)as total from documento d1 inner join Catalogo_Documento cd on cd.Catalogo_Documento_ID = d1.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro and cd.TipoDocumento_ID in (1) and d1.completo = 0) as completosLeg, " +
                                " (select count(d1.Documento_ID)as total from documento d1 inner join Catalogo_Documento cd on cd.Catalogo_Documento_ID = d1.Catalogo_Documento_ID where d1.NumRegistro = d.NumRegistro and d1.QuienVerifica is not null) as vof" +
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
                        /*var ad1 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro ==numRegistro
                                   && dc.TipoDocumento_ID == 2
                                   && ad.completo == 1
                                   select ad.NombreDocumento).ToList();*/

                        //sacamos el numero de documentos legales faltantes
                        /*var ad2 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro == numRegistro
                                   && dc.TipoDocumento_ID == 1
                                   && ad.completo == 0
                                   select ad).ToList();*/

                        /*var ad3 = (from ad in db.Documento
                                   join dc in db.Catalogo_Documento
                                   on ad.Catalogo_Documento_ID equals dc.Catalogo_Documento_ID
                                   where ad.NumRegistro == numRegistro
                                   && ad.QuienVerifica != null
                                   select ad).ToList();*/
                        /*var sqlad3 = "select * from Documento d inner join Catalogo_Documento cd on d.Catalogo_Documento_ID = cd.Catalogo_Documento_ID where d.NumRegistro="+numRegistro+" and d.QuienVerifica is not null";
                        var r3 = FN.EjectQDt(sqlad3);*/

                        var status = "En Trámite";

                        SolMed s1 = new SolMed();
                        s1.IdMed = result.Rows[x].ItemArray[0].ToString();

                        s1.Unidad = result.Rows[x].ItemArray[2].ToString();
                        s1.Nombre = result.Rows[x].ItemArray[3].ToString();
                        s1.Titulos = result.Rows[x].ItemArray[4].ToString();
                        //s1.DocAdm = 8 - ad1.Count();
                        s1.DocAdm = 8 - Convert.ToInt32(result.Rows[x].ItemArray[6].ToString());
                        //s1.DocLeg = ad2.Count();
                        s1.DocLeg = Convert.ToInt32(result.Rows[x].ItemArray[7].ToString());
                        if (s1.DocAdm == 0 && s1.DocLeg == 0)
                            status = "Completa";
                        s1.Status = status;
                        //s1.Vof = ad3.Count();
                        //s1.Vof = r3.Rows.Count;
                        s1.Vof = Convert.ToInt32(result.Rows[x].ItemArray[8].ToString());
                        s1.Reg = numRegistro;
                        s1.NombreUnidadT = result.Rows[x].ItemArray[9].ToString();
                        s1.DescripcionJerarquia= result.Rows[x].ItemArray[10].ToString();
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

        public ActionResult CreaLayout(int[] ids, int tipo)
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
                    if (tipo == 1)
                    {// 0 es de test, 1 se actualiza el status del registro a 9 actualizado en SAP y clona a la tabla nueva medicos credencializados
                        var d = db.DatosGeneralesStarStaf.Find(x);
                        d.Estatus_ID = 9;
                        //Guardamos la fecha en que se asigna el status 9 (asi lo quiere xavi)
                        d.FechaSAP = DateTime.Now;
                        db.Entry(d).State = EntityState.Modified;
                        db.SaveChanges();

                        FN.Bitacora(3, d.NumRegistro, Session["UserID"].ToString(), d, db);


                        var cuerpoMail = FN.GeneraCuerpoMail(9, d.NumRegistro);
                        var correos = FN.GetCorreos(d.NumRegistro);

                        FN.SendMail(cuerpoMail + " <br>Comentario:<br>Actualizado en SAP<br><br> GRACIAS.", correos, "", "Portal de Credencialización solicitud:" + d.folio, "");


                        var Usuario = Session["UserID"].ToString();
                        var c = new Bitcomentarios();
                        c.NumRegsitro = d.NumRegistro;
                        c.UserID = Usuario;
                        c.Comentario = "Cambio de status a Actualizado en SAP por exportacion de archivo.";

                        c.NumRegsitro = d.NumRegistro;
                        c.JerarquiaID = d.Jerarquia_ID;
                        c.status = d.Estatus_ID;


                        c.Fecha = DateTime.Now;
                        db.Bitcomentarios.Add(c);
                        db.SaveChanges();

                        try
                        {
                            ClonaDg(x);
                        }
                        catch (Exception e)
                        {
                            var err = e;
                            Console.Write(e);
                        }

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

            aux = traerEspecialidad(d.NumRegistro);
            if(aux.Length > 15)
            {
                aux = aux.Substring(0,15);
            }

            line = line + aux.ToUpper() + "\t";//9-especialidad, dice que va solo el tab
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

            line = line + d.Jerarquia.idSAP.ToString()+ "\t"; //"Z1\t";//30- Jer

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

        private string traerEspecialidad(int numRegistro)
        {
            string especialidad;
            string sql;
            int totalItems;

            especialidad = "";
            sql = "SELECT t3.DescripcionCorta " +
                "FROM dbo.DatosGeneralesStarStaf t1 " +
                "JOIN dbo.EspecialidadesXSolicitud t2 ON t1.NumRegistro = t2.NumRegistro " +
                "JOIN dbo.Especialidad t3 ON t2.Especialidad_ID = t3.Especialidad_ID " +
                "WHERE t1.NumRegistro = " + numRegistro +
                " ORDER BY t2.EspecialidadesXSolicitud_ID";

            var result = FN.EjectQDt(sql);

            totalItems = result.Rows.Count;
            if (totalItems > 0)
            {
                for (int i = 0; i < totalItems; i++)
                {
                    // Valida si es especialidad o profesión
                    if (!esProfesion(result.Rows[i].ItemArray[0].ToString())) 
                    {
                        especialidad = result.Rows[i].ItemArray[0].ToString();
                        break;
                    }
                    else
                    {
                        if(totalItems == 1)
                        {
                            //validación si es unica especialidad
                            especialidad = result.Rows[0].ItemArray[0].ToString();
                        }
                    }
                   
                }

            }

            return especialidad;
        }

        private bool esProfesion(string especialidad)
        {
            bool esProfesion;
            
            
            string[] arrayProfesiones = {"Médico Cirujano",
                "Médico Cirujano y Partero",
                "Médico General",
                "Lic. en Administración de Hospitales",
                "Lic. en Psicología"};

            esProfesion = false;

            foreach (string profesion in arrayProfesiones)
            {
                if (profesion.Equals(especialidad))
                {
                    esProfesion = true;
                    break;
                }
            }

            return esProfesion;
        }

        public void ClonaDg(int id)
        {
            //clonamos el objeto de datos generales en MedicosCreden,
            //primero buscamos si ya existe alguno con el mismo idMedico

            var d = db.DatosGeneralesStarStaf.Find(id);
            var m1 = (from m2 in db.GetMedicosCreden where m2.IdMedico == d.IdMedico select m2).FirstOrDefault();

            if (m1 != null)
            {//ya existe uno, solo se actualiza 
                var m = db.GetMedicosCreden.Find(m1.NumRegistro);
                m.FechaRegistro = d.FechaRegistro;
                m.Nombre = d.Nombre;
                m.ApellidoPaterno = d.ApellidoPaterno;
                m.ApellidoMaterno = d.ApellidoMaterno;
                m.FechaNacimiento = d.FechaNacimiento;
                m.Direccion = d.Direccion;
                m.Colonia = d.Colonia;
                m.NoExt = d.NoExt;
                m.NoInt = d.NoInt;
                m.Ciudad = d.Ciudad;
                m.Estado_ID = d.Estado_ID;
                m.Municipio_ID = d.Municipio_ID;
                m.CodigoPostal = d.CodigoPostal;
                m.TelCelular = d.TelCelular;
                m.TelCasa = d.TelCasa;
                m.TelConsultorio1 = d.TelConsultorio1;
                m.TelConsultorio2 = d.TelConsultorio2;
                m.Email = d.Email;
                m.Sexo = d.Sexo;
                m.RFC = d.RFC;
                m.CURP = d.CURP;
                m.TipoPersona_ID = d.TipoPersona_ID;
                m.PermisosEnHospital = d.PermisosEnHospital;
                m.Comentarios = d.Comentarios;
                m.Id_UnidadMed = d.Id_UnidadMed;
                m.Jerarquia_ID = d.Jerarquia_ID;
                m.Perfil_ID = d.Perfil_ID;
                m.Estatus_ID = d.Estatus_ID;
                m.Nacionalidad = d.Nacionalidad;
                m.folio = d.folio;
                m.IdMedico = d.IdMedico;
                m.CredencialGenerada = d.CredencialGenerada;
                m.RegistroVigente = d.NumRegistro;
                m.FechaModi = DateTime.Now;
                m.FechaPermisos = d.FechaPermisos;
                m.FechaRegistro = d.FechaRegistro;
                m.FechaSAP = d.FechaSAP;
                m.UnidadTerminoRegistro = d.UnidadTerminoRegistro;
                db.Entry(m).State = EntityState.Modified;
                db.SaveChanges();

            }
            else
            {//Se da de alta desde 0
                MedicosCreden m = new MedicosCreden();

                m.FechaRegistro = d.FechaRegistro;
                m.Nombre = d.Nombre;
                m.ApellidoPaterno = d.ApellidoPaterno;
                m.ApellidoMaterno = d.ApellidoMaterno;
                m.FechaNacimiento = d.FechaNacimiento;
                m.Direccion = d.Direccion;
                m.Colonia = d.Colonia;
                m.NoExt = d.NoExt;
                m.NoInt = d.NoInt;
                m.Ciudad = d.Ciudad;
                m.Estado_ID = d.Estado_ID;
                m.Municipio_ID = d.Municipio_ID;
                m.CodigoPostal = d.CodigoPostal;
                m.TelCelular = d.TelCelular;
                m.TelCasa = d.TelCasa;
                m.TelConsultorio1 = d.TelConsultorio1;
                m.TelConsultorio2 = d.TelConsultorio2;
                m.Email = d.Email;
                m.Sexo = d.Sexo;
                m.RFC = d.RFC;
                m.CURP = d.CURP;
                m.TipoPersona_ID = d.TipoPersona_ID;
                m.PermisosEnHospital = d.PermisosEnHospital;
                m.Comentarios = d.Comentarios;
                m.Id_UnidadMed = d.Id_UnidadMed;
                m.Jerarquia_ID = d.Jerarquia_ID;
                m.Perfil_ID = d.Perfil_ID;
                m.Estatus_ID = d.Estatus_ID;
                m.Nacionalidad = d.Nacionalidad;
                m.folio = d.folio;
                m.IdMedico = d.IdMedico;
                m.CredencialGenerada = d.CredencialGenerada;
                m.RegistroVigente = d.NumRegistro;
                m.FechaModi = DateTime.Now;
                m.FechaPermisos = d.FechaPermisos;
                m.FechaRegistro = d.FechaRegistro;
                m.FechaSAP = d.FechaSAP;
                m.UnidadTerminoRegistro = d.UnidadTerminoRegistro;
                db.GetMedicosCreden.Add(m);
                db.SaveChanges();
            }


            //db.MedicosCreden.Add(m);
            //db.SaveChanges();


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


    }
}