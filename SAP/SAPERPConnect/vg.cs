using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace SAP.SAPERPConnect
{
    public class vg
    {       
        #region "Dados de conexão R/3"
        public static string IP { get; set; }
        public static int SN { get; set; }
        public static string User { get; set; }
        public static string Password { get; set; }
        public static string Language { get; set; }
        public static string Client { get; set; }
        public static string KeyERP { get; set; }
        public static string KeyAPI { get; set; }
        #endregion


        public static string Ambiente { get; set; }
        public static string URL { get; set; }
        public static string Titulo { get; set; }
    }
}


