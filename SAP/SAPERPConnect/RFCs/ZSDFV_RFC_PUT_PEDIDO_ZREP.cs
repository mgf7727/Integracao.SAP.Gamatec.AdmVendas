using ERPConnect;
using Microsoft.CodeAnalysis.Differencing;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_PUT_PEDIDO_ZREP
    {
        public static OBJReturn PedidoPUT(JObject _Json)
        {
            OBJReturn msg = new OBJReturn();
            if ((_Json == null) || (_Json.Count == 0)) { msg.Message = "Json enviado no payload não pode estar vazio ou nulo."; msg.Table = null; msg.StCode = 400; return msg; }

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                #region Abre conexão com o SAP
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                #endregion

                #region BAPI PARA CONSULTA RFC NO SAP - ZSDFV_RFC_PUT_PEDIDO
                try
                {
                    List<string> ErrorMsg = new List<string>();
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_PUT_RVT_ZREP");

                    #region HEADER
                    //  bool m;
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_PEDIDO"].ToStructure();

                var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VTWEG", 2, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VTWEG"] = obj.FieldValue; } else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "WERKS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["WERKS"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BUKRS_VF", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BUKRS_VF"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "KUNNR", 10, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["KUNNR"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "ZTERM", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["ZTERM"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "KUNNR_R", 10, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["KUNNR_R"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "SPART", 2, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["SPART"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUART", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUART"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTDK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTDK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "DATA_PEDIDO_CONV", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["DATA_PEDIDO_CONV"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VDATU", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VDATU"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "DATA_REMESS_CONV", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["DATA_REMESS_CONV"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_TEXTO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_TEXTO"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_ID_NOTA", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_ID_NOTA"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKORG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKORG"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKGRP", 3, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKGRP"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKBUR", 0, true,  ref ErrorMsg); if (obj.Exist) { RFCHeader["VKBUR"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO1", 0, true,  ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO1"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUGRU", 3, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUGRU"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTNK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTNK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO2", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO2"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };

                    #endregion

                    #region ITENS
                    // Create and fill ITENS
                    RFCTable RFCItens = func.Exports["I_ZSDFV_ITEM_DO_PEDIDO"].ToTable();

                    var itens = _Json.SelectToken("I_ZSDFV_ITEM_DO_PEDIDO");
                    int count = itens.Count();

                    if (itens.HasValues && count >= 0)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            // string x = ERPConnect.ConversionUtils.NetDate2SAPDate(DateTime.Now);
                            RFCStructure RFCIten = RFCItens.AddRow();

                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "POSNR", 6, true, ref ErrorMsg); if (obj.Exist) { RFCIten["POSNR"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "MATNR", 18, true, ref ErrorMsg); if (obj.Exist) { RFCIten["MATNR"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "EDATU", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["EDATU"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "DATA_REMESS_CONV", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["DATA_REMESS_CONV"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "WERKS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["WERKS"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "KWMENG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["KWMENG"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "ZD07", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["ZD07"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "ZPR0", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["ZD07"] = obj.FieldValue; }
                        }
                    }
                    #endregion

                    #region VERIFICA CAMPOS OBRIGATÓRIOS
                    if (ErrorMsg.Count > 0) { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    #endregion

                    //executa a function no SAP    
                    func.Execute();

                    List<DataTable> dtList = new List<DataTable>();
                    try
                    {
                        DataTable dataTable = new DataTable("RetornoNumeroPedido");
                        DataColumn dataColumn = new DataColumn("NumeroPedidoSAP");
                        dataColumn.DataType = System.Type.GetType("System.String");
                        dataTable.Columns.Add(dataColumn);
                        DataRow workRow = dataTable.NewRow();
                        workRow[0] = func.Imports["E_VBELN"].ParamValue.ToString(); //Retorno numero do pedido gravado no SAP
                        dataTable.Rows.Add(workRow);

                        dtList.Add(dataTable);
                        dtList.Add(func.Imports[0].ToTable().ToADOTable());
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
                #endregion
            }

        }

    }
}



      