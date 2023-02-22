using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SMStarStaff.Models;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Dynamic;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Data.Entity;
using System.Data;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class ValidacionProveedores : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [HttpPost]
        public string ConsultaREPSE(string RFC)
        {
            try
            {
                var proveedor = (from p in db.DatosGeneralesStarStaf
                                 where p.RFC == RFC
                                 select p).FirstOrDefault();

                if (proveedor == null)
                {
                    return string.Concat("No se encontro el RFC: ", RFC, " en la base de datos");
                }

                var REPSE = (from d in db.Documento
                             where d.Catalogo_Documento_ID == 59 && d.NumRegistro == proveedor.NumRegistro
                             select d).FirstOrDefault();

                string Respuesta = "";

                if (REPSE.Validacion && REPSE.NombreDocumento == "SI")
                {
                    Respuesta = "Correcto";
                }
                else if (!REPSE.Validacion && REPSE.NombreDocumento == "SI")
                {
                    Respuesta = "Incorrecto";
                }
                else if (REPSE.NombreDocumento == "NO")
                {
                    Respuesta = "No necesario";
                }

                if (Respuesta == "")
                {
                    string docnombre = (from cd in db.Catalogo_Documento
                                        where cd.Catalogo_Documento_ID == 59
                                        select cd.Documento).FirstOrDefault();
                    Respuesta = string.Concat("No se encontro REPSE relacionado con el RFC: ", RFC);
                }

                return Respuesta;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        [HttpPost]
        public string ConsultaOpinion(string RFC)
        {
            try
            {
                var proveedor = (from p in db.DatosGeneralesStarStaf
                                 where p.RFC == RFC
                                 select p).FirstOrDefault();

                if (proveedor == null)
                {
                    return string.Concat("No se encontro el RFC: ", RFC, " en la base de datos");
                }

                var REPSE = (from d in db.Documento
                             where d.Catalogo_Documento_ID == 43 && d.NumRegistro == proveedor.NumRegistro
                             select d).FirstOrDefault();

                string Respuesta = "";

                if (REPSE.Validacion && REPSE.NumeroDocumento == "POSITIVO")
                {
                    Respuesta = "Correcto";
                }
                else if (!REPSE.Validacion && REPSE.NumeroDocumento == "NEGATIVO")
                {
                    Respuesta = "Incorrecto";
                }
                else if (REPSE.NombreDocumento == "NO")
                {
                    Respuesta = "No necesario";
                }

                if (Respuesta == "")
                {
                    string docnombre = (from cd in db.Catalogo_Documento
                                        where cd.Catalogo_Documento_ID == 59
                                        select cd.Documento).FirstOrDefault();
                    Respuesta = string.Concat("No se encontro Opinion de cumplimineto relacionado con el RFC: ", RFC);
                }

                return Respuesta;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        [HttpPost]
        public string ConsultaListaNegra(String RFC) {
            try {
                var proveedor = (from p in db.DatosGeneralesStarStaf
                                 where p.RFC == RFC
                                 select p).FirstOrDefault();

                if (proveedor == null)
                {
                    return string.Concat("No se encontro el RFC: ", RFC, " en la base de datos");
                }

                string Respesta = "";

                if (proveedor.ListaNegra)
                    Respesta = "VALIDADO";
                
                else 
                    Respesta = "RECHAZADO";                
                

                return Respesta;
            }
            catch (Exception e) {
                return e.Message;
            }
        }

        //[HttpPost]
        //public DatosGeneralesStarStaf Proveedor(int NumReg)
        //{
        //    try { 
        //        DatosGeneralesStarStaf Proveedor = new DatosGeneralesStarStaf();
        //        Proveedor = db.DatosGeneralesStarStaf.Find(NumReg);
        //        return Proveedor;
        //    }
        //    catch (Exception)
        //    {
        //        DatosGeneralesStarStaf Proveedor = new DatosGeneralesStarStaf();
        //        return Proveedor;
        //    }
        //}


        [HttpPost]
        public string ConsultaDocumento(string RFC, string Catalogo_ID)
        {
            try
            {
                var proveedor = (from p in db.DatosGeneralesStarStaf
                                 where p.RFC == RFC
                                 select p).FirstOrDefault();

                if (proveedor == null) {
                    return string.Concat("No se encontro el RFC: ", RFC," en la base de datos");
                }

                var documento = (from d in db.Documento
                                    where d.Catalogo_Documento_ID.ToString() == Catalogo_ID && d.NumRegistro == proveedor.NumRegistro
                                    select d).FirstOrDefault();

                string Respuesta = "";

                if (documento != null) { 
                    if (documento.Validacion && (documento.NombreDocumento == "SI"))
                    {
                        Respuesta = "Correcto";
                    }
                    else if (!documento.Validacion && documento.NombreDocumento == "SI")
                    {
                        Respuesta = "Incorrecto";
                    }
                    else if (documento.NombreDocumento == "NO")
                    {
                        Respuesta = "No necesario";
                    }
                }

                if (Respuesta == "")
                {
                    string docnombre = (from cd in db.Catalogo_Documento
                                        where cd.Catalogo_Documento_ID.ToString() == Catalogo_ID
                                        select cd.Documento).FirstOrDefault();
                    Respuesta = string.Concat("No se encontro ", docnombre, " relacionado con el RFC: ", RFC);
                }

                return Respuesta;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}