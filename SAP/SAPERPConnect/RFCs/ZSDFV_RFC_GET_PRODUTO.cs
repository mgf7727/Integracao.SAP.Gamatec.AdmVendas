using ERPConnect;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_GET_PRODUTO
    {
        public static OBJReturn Get_Produto(string I_BUKRS, string I_MATNR, string I_WERKS, string I_MTORG, string I_MTART, string I_PRDHA, string I_STEUC, string I_LGORT)
        {

            #region Descrição dos campos
            //*Estrutura do arquivo
            //* MATNR       - Código do Produto
            //* EAN11       - Código de Barras do Produto
            //* WERKS       - Código do Centro de Distrubuição(Fábricas)
            //* BUKRS       - Código da Empresa
            //* PRDHA       - Código da Hierarquia Família do Produto
            //* MATKL       - Código do Grupo do Produto
            //* GROES       - Medida Altura x Expessura x Largura
            //* MAKTX       - Nome do Produto
            //* VTEXT       - Nome da Família do Produto
            //* WGBEZ       - Nome do Grupo do Produto
            //* STEUC       - Numero do NCM do Produto
            //* BRGEW       - Peso Bruto do Produto
            //* NTGEW       - Peso Líquido do Produto
            //* VALORCUSTO  - Valor do Custo do Produto
            //* MEINS       - Unidade do Produto
            //* LABST       - Quantidade em Estoque
            //* TAXM1       - Classificação Fiscal
            //* MTORG       - Origem Material
            //* MTART       - Tipo Material
            //* VOLUM       - Volume
            //* VOLEH       - Unidade de Medida do Volume
            //* OWNPR       - Produção Própria
            //* MTUSE       - Utilização
            //* LGORT       - Depósito
            //* EST_DISPONIVEL - Estoque disponível
            #endregion


            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);

                #region "BAPI PARA CONSULTA DE CLIENTE"
                try
                {
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_GET_PRODUTO");
                    //parâmetros
                    if (!string.IsNullOrEmpty(I_BUKRS))
                    {
                        func.Exports["I_BUKRS"].ParamValue = I_BUKRS;    //*Empresa                    
                    }
                    else
                    {
                        OBJReturn msg = new OBJReturn();
                        msg.Message = "É obrigatório o preencimento do campo EMPRESA.";
                        msg.Table = null;
                        msg.StCode = 400;
                        return msg;
                    };

                    if (!string.IsNullOrEmpty(I_MATNR)) func.Exports["I_MATNR"].ParamValue = I_MATNR.PadLeft(18,'0');  // Código do Produto
                    if (!string.IsNullOrEmpty(I_WERKS)) func.Exports["I_WERKS"].ParamValue = I_WERKS;  // Código do Centro de Distrubuição(Fábricas)  
                    if (!string.IsNullOrEmpty(I_BUKRS)) func.Exports["I_BUKRS"].ParamValue = I_BUKRS;  // Código da Empresa  
                    if (!string.IsNullOrEmpty(I_MTORG)) func.Exports["I_MTORG"].ParamValue = I_MTORG;  // Origem Material  
                    if (!string.IsNullOrEmpty(I_MTART)) func.Exports["I_MTART"].ParamValue = I_MTART;  // Tipo Material  
                    if (!string.IsNullOrEmpty(I_PRDHA)) func.Exports["I_PRDHA"].ParamValue = I_PRDHA;  // Código da Hierarquia Família do Produto  
                    if (!string.IsNullOrEmpty(I_STEUC)) func.Exports["I_STEUC"].ParamValue = I_STEUC.PadLeft(10,'0');  // Numero do NCM do Produto  
                    if (!string.IsNullOrEmpty(I_LGORT)) func.Exports["I_LGORT"].ParamValue = I_LGORT;  // Depósito  


                    //executa a function no SAP 
                    func.Execute();

                    List<DataTable> dtList = new List<DataTable>();                   

                    if (func.Tables["E_ZSDFV_PRODUTO"].RowCount > 0)
                    {
                        dtList.Add(func.Tables["E_ZSDFV_PRODUTO"].ToADOTable());
                        OBJReturn msg = new OBJReturn();
                        msg.Message = null;
                        msg.Table = dtList; 
                        msg.StCode = 200;
                        return msg;
                    }
                    else
                    {
                        OBJReturn msg = new OBJReturn();
                        msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                        msg.Table = null;
                        msg.StCode = 200;
                        return msg;
                    }
                }
                catch (ERPException e)
                {
                    OBJReturn msg = new OBJReturn();
                    msg.Message = "Erro na RFC SAP. " + e.Message;
                    msg.Table = null;
                    msg.StCode = 500;
                    return msg;
                }
                catch (Exception e)
                {
                    OBJReturn msg = new OBJReturn();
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
