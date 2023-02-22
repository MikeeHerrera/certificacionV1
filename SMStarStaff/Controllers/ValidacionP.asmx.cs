using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SMStarStaff.Controllers
{
    /// <summary>
    /// Descripción breve de ValidacionP
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    //[System.Web.Script.Services.ScriptService]
    public class ValidacionP : System.Web.Services.WebService
    {
        public ValidacionProveedores VP = new ValidacionProveedores();

        [WebMethod]
        public string ConsultaListaNegra(string RFC)
        {
            return VP.ConsultaListaNegra(RFC);
        }

        [WebMethod]
        public string ConsultaOpinion(string RFC)
        {
            return VP.ConsultaOpinion(RFC);
        }

        [WebMethod]
        public string ConsultaREPSE(string RFC)
        {
            return VP.ConsultaREPSE(RFC);
        }
    }
}
