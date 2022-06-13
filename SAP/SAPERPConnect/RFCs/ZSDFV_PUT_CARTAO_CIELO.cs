using ERPConnect;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_PUT_CARTAO_CIELO
    {
        public static OBJReturn CartaoCieloPUT(JObject _Json)
        {
            OBJReturn msg = new OBJReturn();
            if ((_Json == null) || (_Json.Count == 0)) { msg.Message = "Json enviado no payload não pode estar vazio ou nulo."; msg.Table = null; msg.StCode = 400; return msg; }

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                #region Abre conexão com o SAP
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                #endregion

                #region BAPI PARA CONSULTA RFC NO SAP - ZSDFV_PUT_CARTAO_CIELO
                try
                {
                    List<string> ErrorMsg = new List<string>();
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_PUT_CARTAO_CIELO");

                    #region HEADER
                    // bool m;
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_FI_CIELO"].ToStructure();
                    
                    var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "BUKRS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BUKRS"] = obj.FieldValue; }// else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "VBELN", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VBELN"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "PARCELAS", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["PARCELAS"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "NSU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["NSU"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "COD_ADQUIRENTE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["COD_ADQUIRENTE"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "COD_BANDEIRA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["COD_BANDEIRA"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "DSC_BANDEIRA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DSC_BANDEIRA"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_FI_CIELO[0]", "VLR_BRUTO_NSU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VLR_BRUTO_NSU"] = obj.FieldValue; }
                    #endregion

                    #region VERIFICA CAMPOS OBRIGATÓRIOS
                    if (ErrorMsg.Count > 0) { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    #endregion

                    //executa a function no SAP    
                    func.Execute();

                    List<DataTable> dtList = new List<DataTable>();
                    try
                    {
                        DataTable dataTable = new DataTable("RetornoNumeroCliente");
                        DataColumn dataColumn = new DataColumn("NumeroClienteSAP");
                        dataColumn.DataType = System.Type.GetType("System.String");
                        dataTable.Columns.Add(dataColumn);
                        DataRow workRow = dataTable.NewRow();
                        workRow[0] = func.Imports[0].ParamValue.ToString(); //Retorno numero do cliente gravado no SAP
                        dataTable.Rows.Add(workRow);

                        dtList.Add(dataTable);
                        dtList.Add(func.Imports["E_RETURN"].ToTable().ToADOTable());
                        msg.Table = dtList;
                        if (!string.IsNullOrWhiteSpace(msg.Message)) msg.StCode = 400; else msg.StCode = 200;
                        return msg;
                    }
                    catch
                    {
                        DataTable dataTable = new DataTable("RetornoNumeroCliente");
                        DataColumn dataColumn = new DataColumn("NumeroClienteSAP");
                        dataColumn.DataType = System.Type.GetType("System.String");
                        dataTable.Columns.Add(dataColumn);
                        DataRow workRow = dataTable.NewRow();
                        workRow[0] = ""; //Retorna numero do pedido vazio
                        dataTable.Rows.Add(workRow);

                        dtList.Add(dataTable);
                        dtList.Add(func.Imports[0].ToTable().ToADOTable());

                        msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                        msg.Table = null;
                        msg.DocNumber = null;
                        msg.StCode = 200;
                        return msg;
                    }
                }
                catch (ERPException e)
                {
                    msg.Message = "Erro na RFC SAP. " + e.Message;
                    msg.Table = null;
                    msg.DocNumber = null;
                    msg.StCode = 500;
                    return msg;
                }
                catch (Exception e)
                {
                    msg.Message = "Erro na WebAPI. " + e.Message;
                    msg.Table = null;
                    msg.DocNumber = null;
                    msg.StCode = 400;
                    return msg;
                }
                #endregion
            }

        }

    }
}
