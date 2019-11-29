using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SAP.Model
{
    public class OBJReturn
    {
        public string DocNumber { get; set; }
        public string Message { get; set; }
        public List<string> ErrorMsg { get; set; }
        public List<DataTable> Table { get; set; }
        public Int32 StCode { get; set; }
    }
}
