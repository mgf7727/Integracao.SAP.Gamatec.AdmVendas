using System;
using System.Collections.Generic;
using System.Linq;

namespace SAP.Model
{
    public class RFCMap
    {
        public string RFCName { get; set; }
        public string TableOrStructure { get; set; }    // T - Table / S - Structure
        public string InputOutput { get; set; }         // I - Input / O - Output
        public string TableNameOrStructure { get; set; }
        public string fieldName { get; set; }
        public bool fieldRequred { get; set; }
        public int LenghtZeroLPad { get; set; }
    }
    public class RFCCampoValor
    {
        public string RowNumber { get; set; }
        public string TableNameOrStructure { get; set; }
        public string Field { get; set; }
        public string Value { get; set; }
    }
}
