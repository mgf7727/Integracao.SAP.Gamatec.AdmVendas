using ERPConnect;
using SAP.Model;
using System;
using System.Linq;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_GET_CLIENTE
    {
        public static OBJReturn Get_Client(string I_BUKRS, string I_CNPJ_CPF, string I_KUNNR, string I_VTWEG, string I_VKGRP, string I_SPART, string I_VKORG, string I_REGIO)
        {

            #region Descrição dos campos
            //* Estrutura do Arquivo
            //* ORT02           - Bairro do Endereço Principal do Cliente
            //* TELFX           - Número do Telefone Celular
            //* PSTLZ           - CEP do Endereço Principal do Cliente
            //* CNPJ_CPF        - CNPJ / CPF do Cliente
            //* KUNNR           - Código do Cliente
            //* VTWEG           - Código do Canal de Distribuição
            //* VWERK           - Código do Centro de Distribuição
            //* TAXJURCODE      - Código da Cidade
            //* TXJCD           - Código do Domicílio Fiscal
            //* BUKRS           - Código da Empresa
            //* KALKS           - Esquema do Cliente
            //* KDGRP           - Código do Grupo do Cliente
            //* VERSG           - Grupo Estatístico do Cliente
            //* KONDA           - Código do Grupo de Preços do Cliente
            //* PLTYP           - Código da Lista de Preços
            //* KTORN           - Código da Rede
            //* VKGRP           - Código do Representante
            //* SPART           - Código do Setor de Atividade
            //* VKORG           - Organização de Vendas
            //* SMTP_SRCH       - E-mail Comercial do Cliente
            //* SMTP_ADDR       - E-mail do XML do Cliente
            //* MC_STREET       - Endereço Principal do Cliente
            //* TELF1           - Telefone do Cliente
            //* STCD3           - IE / RG do Cliente
            //* NOME            - Nome do Cliente
            //* ORT01           - Nome da Cidade do Cliente
            //* SORTL           - Nome Fantasia do Cliente
            //* HOUSE_NUM1      - Número do Endereço do Cliente
            //* KLIMK           - Valor Limite de Crédito do Cliente Total
            //* LIMITECREDITO   - Valor do Limite do Crédito do Cliente Disponível
            //* KTOKD           - Tipo de Pessoal
            //* REGIO           - UF do Endereço Principal do Cliente
            //* KUNN2           - Recebedor da Mercadoria
            //* XSUBT           - Grupo SubFiscal
            #endregion

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);

                #region "BAPI PARA CONSULTA DE CLIENTE"
                try
                {
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_GET_CLIENTE");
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
                    if (!string.IsNullOrEmpty(I_CNPJ_CPF)) func.Exports["I_CNPJ_CPF"].ParamValue = I_CNPJ_CPF.PadLeft(14, '0'); // CPF OU CNPJ
                    if (!string.IsNullOrEmpty(I_KUNNR)) func.Exports["I_KUNNR"].ParamValue = I_KUNNR.PadLeft(10, '0');          // Código do Cliente
                    if (!string.IsNullOrEmpty(I_VTWEG)) func.Exports["I_VTWEG"].ParamValue = I_VTWEG.PadLeft(02, '0');          // Código do Canal de Distribuição
                    if (!string.IsNullOrEmpty(I_VKGRP)) func.Exports["I_VKGRP"].ParamValue = I_VKGRP;                           // Código do Representante
                    if (!string.IsNullOrEmpty(I_SPART)) func.Exports["I_SPART"].ParamValue = I_SPART.PadLeft(02, '0');          // Código do Setor de Atividade
                    if (!string.IsNullOrEmpty(I_VKORG)) func.Exports["I_VKORG"].ParamValue = I_VKORG;                           // Organização de Vendas
                    if (!string.IsNullOrEmpty(I_REGIO)) func.Exports["I_REGIO"].ParamValue = I_REGIO;                           // Estado
                    //executa a function no SAP 
                    func.Execute();

                    if (func.Tables["E_ZSDFV_CLIENTE"].RowCount > 0)
                    {
                        OBJReturn msg = new OBJReturn();
                        msg.Message = null;
                        msg.Table[0] = func.Tables["E_ZSDFV_CLIENTE"].ToADOTable();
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
