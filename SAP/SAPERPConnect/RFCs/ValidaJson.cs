using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.SAPERPConnect.RFCs
{
    public class ValidaJson
    {
        public static objVld DataFildValidate(JObject _Json, string _GroupName, string _FieldName, int _PadLeft, bool _RequiredField, ref List<string> ErrorMsg)
        {
            objVld obj = new objVld();
            if (_RequiredField) { obj.MessageError = $"O preenchimento do campo {_FieldName} é obrigatório."; }
            obj.Exist = false;
            var GetField = _Json.SelectToken(_GroupName).SelectToken(_FieldName);
            if (GetField != null)
            {
                if (GetField.ToString().Trim() != "")
                {
                    obj.Exist = true;
                    obj.FieldName = _FieldName;
                    obj.FieldValue = (_PadLeft > 0) ? GetField.ToString().Trim().PadLeft(_PadLeft, '0') : GetField.ToString();
                    obj.MessageError = null;
                }
            }
            if (obj.MessageError != null) ErrorMsg.Add(obj.MessageError);
            return obj;
        }

        public class objVld
        {
            public bool Exist { get; set; }
            public string FieldName { get; set; }
            public string FieldValue { get; set; }
            public string MessageError { get; set; }
        }
    }
}
