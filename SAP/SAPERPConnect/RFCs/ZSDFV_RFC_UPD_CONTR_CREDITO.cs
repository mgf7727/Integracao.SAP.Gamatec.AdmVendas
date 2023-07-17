using ERPConnect;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static SAP.SAPERPConnect.RFCs.ValidaJson;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_UPD_CONTR_CREDITO
    {
        public static OBJReturn ControleDeCreditoPOST(JObject _Json)
        {
            OBJReturn msg = new OBJReturn();

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                #region Abre conexão com o SAP
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                #endregion

                #region "BAPI PARA CONSULTA RFC NO SAP - ZSDFV_RFC_UPD_CONTR_CREDITO"
                try
                {
                    List<string> ErrorMsg = new List<string>();
                    string I_KUNNR = "";
                    string I_KKBER = "";
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_UPD_CONTR_CREDITO");


                    #region HEADER
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_CONTR_CREDITO"].ToStructure();

                    var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KUNNR", 10, true, ref ErrorMsg); if (obj.Exist)
                    { I_KUNNR = obj.FieldValue; func.Exports["I_KUNNR"].ParamValue = I_KUNNR; }
                    else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    var obj1 = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KKBER", 0, true, ref ErrorMsg); if (obj.Exist)
                    { I_KKBER = obj1.FieldValue; func.Exports["I_KKBER"].ParamValue = I_KKBER; }
                    else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    //obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KKBER", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KKBER"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KLIMK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KLIMK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KNKLI", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KNKLI"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "CTLPC", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["CTLPC"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "SBGRP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["SBGRP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "GRUPP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["GRUPP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KDGRP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KDGRP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DTREV", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DTREV"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "NXTRV", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["NXTRV"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "REVDB", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["REVDB"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DBMON", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DBMON"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "CRBLB", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["CRBLB"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "SBDAT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["SBDAT"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "KRAUS", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KRAUS"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DBPAY", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DBPAY"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DBRTG", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DBRTG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DBEKR", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DBEKR"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_CONTR_CREDITO[0]", "DBWAE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["DBWAE"] = obj.FieldValue; }

                    #endregion

                    #region VERIFICA CAMPOS OBRIGATÓRIOS
                    if (ErrorMsg.Count > 0) { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    #endregion

                    //executa a function no SAP    
                    func.Execute();


                    List<DataTable> dtList = new List<DataTable>();
                    try
                    {
                        List<string> erros = new List<string>();
                        if (func.Tables["ET_MESSAGE"].ToADOTable().Rows.Count > 0)
                        {
                            var tbADO = func.Tables["ET_MESSAGE"].ToADOTable();
                            dtList.Add(tbADO);

                            //Se houver mensagem de erro preenche o numero do documento com NULL

                            foreach (DataRow tipoMensagem in dtList[0].Rows)
                            {
                                if (tipoMensagem[1].ToString() == "E")
                                {
                                    msg.DocNumber = null;
                                    msg.Table = dtList;
                                    msg.Message = $"{tipoMensagem.ItemArray[3].ToString()}";
                                    msg.ErrorMsg = null;
                                    msg.StCode = 400;
                                    return msg;
                                }
                                else
                                {
                                    erros.Add($"{tipoMensagem.ItemArray[1].ToString()}");
                                    msg.DocNumber = func.Exports[2].ToString().Trim();
                                    msg.Table = dtList;
                                    msg.Message = $"{tipoMensagem.ItemArray[3].ToString()}";
                                    msg.StCode = 200;
                                }
                            }
                        }
                        msg.ErrorMsg = erros;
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

                        if (func.Imports.Count > 0)
                        {
                            dtList.Add(func.Imports[0].ToTable().ToADOTable());
                        }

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
