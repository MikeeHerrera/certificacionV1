using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SMStarStaff.Models
{
    public class cont
    {
        public int VIN { set; get; } = 0;
        public int DGO { set; get; } = 0;
        public int SER { set; get; } = 0;
        public int SAP { set; get; } = 0;
    }

    public class lista
    {
        public int id { set; get; }
        public string hini { set; get; }
        public string hfin { set; get; }
        public string status { set; get; }
        public string priv { set; get; }
        public string idMedico { set; get; }
        public string Medico { set; get; }
        public string Especialidad { set; get; }
        public string FechaR { set; get; }
        public string FechaSap { set; get; }
        public string Exp { set; get; }
        public string DocPen { set; get; }
        public string Aseg { set; get; }
        public string Crede { set; get; }
        public string dias { set; get; }
        public string dias1 { set; get; }
        public string ndoc { set; get; }
        public string inivig { set; get; }
        public string finvig { set; get; }
        public string correo { set; get; }
        public string telefono { set; get; }
        public string curp { set; get; }
        public string rfc { set; get; }
        public string fechanac { set; get; }

    }
}