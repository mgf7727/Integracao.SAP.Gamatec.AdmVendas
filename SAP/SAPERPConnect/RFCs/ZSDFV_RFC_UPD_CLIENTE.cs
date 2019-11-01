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
    public class ZSDFV_RFC_UPD_CLIENTE
    {
        public static OBJReturn ClientePOST(JObject _Json)
        {
            OBJReturn msg = new OBJReturn();

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                #region Abre conexão com o SAP
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                #endregion

                #region "BAPI PARA CONSULTA RFC NO SAP - ZSDFV_RFC_UPD_PEDIDO"
                try
                {
                    List<string> ErrorMsg = new List<string>();
                    string I_VBELN = "";
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_UPD_CLIENTE");


                    #region HEADER
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_CLIENTE"].ToStructure();

                    var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "KUNNR", 10, true, ref ErrorMsg); if (obj.Exist) { I_VBELN = obj.FieldValue; func.Exports["I_KUNNR"].ParamValue = I_VBELN; } else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VKORG", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKORG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VTWEG", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VTWEG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "SPART", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["SPART"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "BZIRK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["BZIRK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VKBUR", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKBUR"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VKGRP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKGRP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "KDGRP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KDGRP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VERSG", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VERSG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "ORT01", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["ORT01"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "MC_STREET", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["MC_STREET"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "TELF1", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TELF1"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "EMAIL_CONTATO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["EMAIL_CONTATO"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "NOME", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["NOME"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "SORTL", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["SORTL"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "REGIO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["REGIO"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "TAXJURCODE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TAXJURCODE"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "PSTLZ", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["PSTLZ"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "ORT02", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["ORT02"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "HOUSE_NUM1", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["HOUSE_NUM1"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "VWERK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VWERK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "TELFX", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TELFX"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "SMTP_SRCH", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["SMTP_SRCH"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "COUNTRY", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["COUNTRY"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "TRANSPZONE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TRANSPZONE"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "GBDAT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["GBDAT"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CLIENTE[0]", "NAME1", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["NAME1"] = obj.FieldValue; } 

                    #endregion

                    #region VERIFICA CAMPOS OBRIGATÓRIOS
                    if (ErrorMsg.Count > 0) { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    #endregion

                    //executa a function no SAP    
                    func.Execute();


                    List<DataTable> dtList = new List<DataTable>();
                    try
                    {
                        //DataTable dataTable = new DataTable("RetornoNumeroPedido");
                        //DataColumn dataColumn = new DataColumn("NumeroPedidoSAP");
                        //dataColumn.DataType = System.Type.GetType("System.String");
                        //dataTable.Columns.Add(dataColumn);
                        //DataRow workRow = dataTable.NewRow();
                        //workRow[0] = func.Imports["E_VBELN"].ParamValue.ToString(); //Retorno numero do pedido gravado no SAP
                        //dataTable.Rows.Add(workRow);

                        //dtList.Add(dataTable);
                        //dtList.Add(func.Imports[0].ToTable().ToADOTable());

                        dtList.Add(func.Imports["E_RETURN"].ToTable().ToADOTable());

                        msg.Table = dtList;
                        if (!string.IsNullOrWhiteSpace(msg.Message)) msg.StCode = 400; else msg.StCode = 200;
                        return msg;
                    }
                    catch
                    {
                        DataTable dataTable = new DataTable("RetornoNumeroPedido");
                        DataColumn dataColumn = new DataColumn("NumeroPedidoSAP");
                        dataColumn.DataType = System.Type.GetType("System.String");
                        dataTable.Columns.Add(dataColumn);
                        DataRow workRow = dataTable.NewRow();
                        workRow[0] = ""; //Retorna numero do pedido vazio
                        dataTable.Rows.Add(workRow);

                        dtList.Add(dataTable);
                        dtList.Add(func.Imports[0].ToTable().ToADOTable());

                        msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                        msg.Table = null;
                        msg.StCode = 200;
                        return msg;
                    }
                }
                catch (ERPException e)
                {
                    msg.Message = "Erro na RFC SAP. " + e.Message;
                    msg.Table = null;
                    msg.StCode = 500;
                    return msg;
                }
                catch (Exception e)
                {
                    msg.Message = "Erro na WebAPI. " + e.Message;
                    msg.Table = null;
                    msg.StCode = 400;
                    return msg;
                }
                finally
                {
                    _con.Close();
                }
                #endregion

            }
        }
    }
}
