using System;
using System.Data;
using System.Linq;

namespace M7A7.Model
{
    public class OBJReturn
    {
        public string Message { get; set; }
        public DataTable Table { get; set; }
        public Int32 StCode { get; set; }
    }
}
