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
    public class ZSDFV_RFC_PUT_PEDIDO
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
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_PUT_PEDIDO");

                    #region HEADER
                    //  bool m;
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_PEDIDO"].ToStructure();

                    var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "IHREZ", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["IHREZ"] = obj.FieldValue; } else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "KUNNR", 10, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["KUNNR"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "WERKS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["WERKS"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUART", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUART"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VTWEG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VTWEG"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKORG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKORG"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKGRP", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKGRP"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "SPART", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["SPART"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VDATU", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VDATU"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO1", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO1"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO2", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO2"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "ZTERM", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["ZTERM"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUGRU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUGRU"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUTLF", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUTLF"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "LIFSK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["LIFSK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "FAKSK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["FAKSK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTNK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTNK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTDK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTDK"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "LEAD", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["LEAD"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_TEXTO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_TEXTO"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_ID_NOTA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_ID_NOTA"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_CARREGAMENTO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_CARREGAMENTO"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "KTEXT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KTEXT"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "ATUALIZ_REPR", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["ATUALIZ_REPR"] = obj.FieldValue; } //else { ErrorMsg.Add(obj.MessageError); };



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
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "WERKS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["WERKS"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "LGORT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["LGORT"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "EDATU", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["EDATU"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "KWMENG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["KWMENG"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YPPO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["YPPO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YPAL", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["YPAL"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YPR0", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["YPR0"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDRE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDRE"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDCA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDCA"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDFP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDFP"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDIM", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDIM"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDCP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDCP"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDNI", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDNI"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDXP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDXP"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDNA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDNA"] = obj.FieldValue; }
                            //obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_VENDAS_MATERIAL", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_VENDAS_MATERIAL"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_NOTA_ITEM", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_NOTA_ITEM"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_REMESSA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_REMESSA"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_PEDIDO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_PEDIDO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_PRODUCAO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_PRODUCAO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_ITEM_NOTA_FISCAL", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_ITEM_NOTA_FISCAL"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "ACAO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["ACAO"] = obj.FieldValue; }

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

