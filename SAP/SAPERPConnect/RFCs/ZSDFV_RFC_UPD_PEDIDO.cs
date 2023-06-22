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
    public class ZSDFV_RFC_UPD_PEDIDO
    {
        public static OBJReturn PedidoPOST(JObject _Json)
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
                    //List<string> ErrorMsg = new List<string>();
                    List<string> ErrorMsg = new List<string>();
                    string I_VBELN = "";
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_UPD_PEDIDO");


                    #region HEADER
                    // Fill header structure
                    RFCStructure RFCHeader = func.Exports["I_ZSDFV_PEDIDO"].ToStructure();

                    var obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VBELN", 10, true, ref ErrorMsg); if (obj.Exist) { I_VBELN = obj.FieldValue; func.Exports["I_VBELN"].ParamValue = I_VBELN; RFCHeader["VBELN"] = I_VBELN; } else { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VTWEG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VTWEG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO1", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO1"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "INCO2", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["INCO2"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "ZTERM", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["ZTERM"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "SPART", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["SPART"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VDATU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["VDATU"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUGRU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUGRU"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "AUTLF", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["AUTLF"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "LIFSK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["LIFSK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "FAKSK", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["FAKSK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTNK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTNK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "BSTDK", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["BSTDK"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "LEAD", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["LEAD"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_TEXTO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_TEXTO"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_ID_NOTA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_ID_NOTA"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "TXT_CARREGAMENTO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["TXT_CARREGAMENTO"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKORG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKORG"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKGRP", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKGRP"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "VKBUR", 0, true, ref ErrorMsg); if (obj.Exist) { RFCHeader["VKBUR"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "KTEXT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["KTEXT"] = obj.FieldValue; }
                    obj = ValidaJson.DataFildValidate(_Json, "I_ZSDFV_PEDIDO[0]", "ATUALIZ_REPR", 0, false, ref ErrorMsg); if (obj.Exist) { RFCHeader["ATUALIZ_REPR"] = obj.FieldValue; }


                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN") != null)
                    //{
                    //    func.Exports["I_VBELN"].ParamValue = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString().PadLeft(10, '0');
                    //    RFCHeader["VBELN"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString().PadLeft(10, '0');
                    //}
                    //else { ErrorMsg.Add("O preenchimento do campo VBELN é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VTWEG") != null) { RFCHeader["VTWEG"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VTWEG"); } else { ErrorMsg.Add("O preenchimento do campo VTWEG é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("INCO1") != null) { RFCHeader["INCO1"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("INCO1"); } else { ErrorMsg.Add("O preenchimento do campo INCO1 é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("INCO2") != null) { RFCHeader["INCO2"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("INCO2"); } else { ErrorMsg.Add("O preenchimento do campo INCO2 é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("ZTERM") != null) { RFCHeader["ZTERM"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("ZTERM"); } else { ErrorMsg.Add("O preenchimento do campo ZTERM é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("SPART") != null) { RFCHeader["SPART"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("SPART"); } else { ErrorMsg.Add("O preenchimento do campo SPART é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VDATU") != null) { RFCHeader["VDATU"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VDATU"); }// else { ErrorMsg.Add("O preenchimento do campo VDATU é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("AUGRU") != null) { RFCHeader["AUGRU"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("AUGRU"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("AUTLF") != null) { RFCHeader["AUTLF"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("AUTLF"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("LIFSK") != null) { RFCHeader["LIFSK"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("LIFSK"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("FAKSK") != null) { RFCHeader["FAKSK"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("FAKSK"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("BSTNK") != null) { RFCHeader["BSTNK"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("BSTNK"); } else { ErrorMsg.Add("O preenchimento do campo BSTNK é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("BSTDK") != null) { RFCHeader["BSTDK"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("BSTDK"); } else { ErrorMsg.Add("O preenchimento do campo BSTDK é obrigatório."); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("LEAD") != null) { RFCHeader["LEAD"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("LEAD"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_TEXTO") != null) { RFCHeader["TXT_TEXTO"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_TEXTO"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_ID_NOTA") != null) { RFCHeader["TXT_ID_NOTA"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_ID_NOTA"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_CARREGAMENTO") != null) { RFCHeader["TXT_CARREGAMENTO"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("TXT_CARREGAMENTO"); }
                    //if (_Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VKORG") != null) { RFCHeader["VKORG"] = _Json.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VKORG"); } else { ErrorMsg.Add("O preenchimento do campo VKORG é obrigatório."); }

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

                            RFCIten["VBELN"] = I_VBELN;

                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "POSNR", 6, true, ref ErrorMsg); if (obj.Exist) { RFCIten["POSNR"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "MATNR", 18, true, ref ErrorMsg); if (obj.Exist) { RFCIten["MATNR"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "WERKS", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["WERKS"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "LGORT", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["LGORT"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "EDATU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["EDATU"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "KWMENG", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["KWMENG"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YPPO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["YPPO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YPR0", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YPR0"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDRE", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDRE"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDCA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDCA"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDFP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDFP"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDIM", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDIM"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDCP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDCP"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDNI", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDNI"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDXP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDXP"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "YDNA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["YDNA"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_VENDAS_MATERIAL", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_VENDAS_MATERIAL"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_NOTA_ITEM", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_NOTA_ITEM"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_REMESSA", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_REMESSA"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_PEDIDO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_PEDIDO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_PRODUCAO", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_PRODUCAO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "TXT_ITEM_NOTA_FISCAL", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["TXT_ITEM_NOTA_FISCAL"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "LPRIO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["LPRIO"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "ABGRU", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["ABGRU"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "LIFSP", 0, false, ref ErrorMsg); if (obj.Exist) { RFCIten["LIFSP"] = obj.FieldValue; }
                            obj = ValidaJson.DataFildValidate(_Json, $"I_ZSDFV_ITEM_DO_PEDIDO[{i}]", "ACAO", 0, true, ref ErrorMsg); if (obj.Exist) { RFCIten["ACAO"] = obj.FieldValue; }

                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("VBELN") != null) { RFCIten["VBELN"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("VBELN").ToString().PadLeft(10, '0'); } else { ErrorMsg.Add("O preenchimento do campo VBELN no item do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("POSNR") != null) { RFCIten["POSNR"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("POSNR").ToString().PadLeft(6, '0'); } else { ErrorMsg.Add("O preenchimento do campo POSNR no item do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("MATNR") != null) { RFCIten["MATNR"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("MATNR").ToString().PadLeft(18, '0'); } else { ErrorMsg.Add($"O preenchimento do campo MATNR no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("WERKS") != null) { RFCIten["WERKS"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("WERKS"); } else { ErrorMsg.Add($"O preenchimento do campo WERKS no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("EDATU") != null) { RFCIten["EDATU"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("EDATU"); } // else { ErrorMsg.Add($"O preenchimento do campo EDATU no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("KWMENG") != null) { RFCIten["KWMENG"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("KWMENG"); } else { ErrorMsg.Add($"O preenchimento do campo KWMENG no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("YPPO") != null) { RFCIten["YPPO"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("YPPO"); } else { ErrorMsg.Add($"O preenchimento do campo YPPO no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_VENDAS_MATERIAL") != null) { RFCIten["TXT_VENDAS_MATERIAL"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_VENDAS_MATERIAL"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_NOTA_ITEM") != null) { RFCIten["TXT_NOTA_ITEM"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_NOTA_ITEM"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_REMESSA") != null) { RFCIten["TXT_REMESSA"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_REMESSA"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_PEDIDO") != null) { RFCIten["TXT_PEDIDO"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_PEDIDO"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_PRODUCAO") != null) { RFCIten["TXT_PRODUCAO"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_PRODUCAO"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_ITEM_NOTA_FISCAL") != null) { RFCIten["TXT_ITEM_NOTA_FISCAL"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("TXT_ITEM_NOTA_FISCAL"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("LPRIO") != null) { RFCIten["LPRIO"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("LPRIO"); } else { ErrorMsg.Add($"O preenchimento do campo LPRIO no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("ABGRU") != null) { RFCIten["ABGRU"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("ABGRU"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("LIFSP") != null) { RFCIten["LIFSP"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("LIFSP"); }
                            //if (_Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("ACAO") != null) { RFCIten["ACAO"] = _Json.SelectToken($"I_ZSDFV_ITEM_DO_PEDIDO[{i}]").SelectToken("ACAO"); } else { ErrorMsg.Add($"O preenchimento do campo ACAO no item {RFCIten["POSNR"]} do pedido é obrigatório."); }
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

                        List<string> erros = new List<string>();
                        //Se houver mensagem de erro preenche o numero do documento com NULL
                        foreach (DataRow tipoMensagem in dtList[0].Rows)
                        {
                            if (tipoMensagem[0].ToString() == "E")
                            {
                                msg.DocNumber = null;
                                msg.Table = dtList;
                                msg.Message = $"{tipoMensagem.ItemArray[1].ToString()}";
                                msg.ErrorMsg = null;
                                msg.StCode = 400;
                                return msg;
                            }
                            else
                            {
                                erros.Add($"{tipoMensagem.ItemArray[1].ToString()}");
                                msg.DocNumber = func.Exports[0].ToString().Trim();
                                msg.Table = dtList;
                                msg.Message = null;
                                msg.StCode = 200;
                            }
                        }
                        msg.ErrorMsg = erros;
                        return msg;



                        //msg.Table = dtList;
                        //if (!string.IsNullOrWhiteSpace(msg.Message)) msg.StCode = 400; else msg.StCode = 200;
                        //return msg;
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
