using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_460_ConsultaFaturamentoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA FATURAMENTO CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * BUKRS           - Empresa
        /// * VKORG           - Organização de vendas
        /// * WERKS           - Centro
        /// * INCO1           - Incoterms
        /// * VKGRP           - Vendedor / Representante
        /// * CGC_EMIS        - CNPJ - Cliente
        /// * CPF_EMIS        - CPF - Clinte
        /// * PARID_EMIS      - Cliente
        /// * NAME1_EMIS      - Nome Cliente
        /// * ORT01_EMIS      - Municipio Cliente
        /// * ORT02_EMIS      - Bairro
        /// * REGIO_EMIS      - UF Cliente
        /// * AUBEL           - Ordem de vendas
        /// * AUPOS           - Item Ordem de vendas
        /// * AUART           - Tipo Ordem de vendas
        /// * MATNR           - Material
        /// * MAKTX           - Denominação Material
        /// * PRECO_          - UNITARIO_PORTAL   Preço Unitário Portal
        /// * LMENG           - Quantidade Ordem de vendas
        /// * MENGE           - Quantidade Faturada
        /// * MEINS           - Unidade medida
        /// * NTGEW           - Peso liquido
        /// * BRGEW           - Peso bruto
        /// * EDATU           - Primeira Data desejada Remessa
        /// * BSTKD           - Pedido do cliente
        /// * PSTDAT          - Data emissão Nota Fiscal
        /// * NFENUM          - Numero Nota Fiscal
        /// * PRECO_UNITARIO  - Preço Unitário
        /// * NFTOT           - Total Nota Fiscal
        /// * PLV             - PLV
        /// * ERDAT           - Data faturamento
        /// * STRAS           - Endereço Cliente
        /// * ZTERM           - Condição de pagamento
        /// * IHREZ           - Numero Pedido Gamatec
        /// * IPI             - Vr.IPI
        /// * ICMS            - Vr.ICMS
        /// * ST              - Vr.ICMS ST
        /// * PIS             - Vr.PIS
        /// * COFINS          - Vr. COFINS
        /// * FKART           - Tipo Documento de faturamento
        /// * VTWEG           - Canal de distribuição
        /// * VKBUR           - Escritório de vendas
        /// * DOCNUM          - Documento Nota fiscal
        /// * CFOP            - CFOP                          	             
        /// * BASE_CALC_ST    - Base de cálculo ICMS ST      	             
        /// * BASE_CALC_ICMS  - Base de cálculo ICMS      	             
        /// * ALIQ_ICMS       - Alíquota ICMS      	             
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "BUKRS"     : "BM20" ,
        ///        "WERKS"     : "ET36" ,
        ///        "VKORG"     : "RELE" ,
        ///        "VTWEG"     : "01" ,
        ///        "VKGRP"     : "002" ,
        ///        "VKBUR"     : "RJFE" ,
        ///        "KUNNR"     : "0000019622" ,
        ///        "ERDAT_DE"  : "20210130" ,
        ///        "ERDAT_ATE" : "20210131" ,
        ///        "FKART"     : "ZFNB" 
        ///     }       
        ///     
        ///  API(s) Relacionada(s):
        ///     
        /// </remarks>
        /// <param name="I_BUKRS"> Empresa Ex.: BM20</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>     
        /// 
        [HttpPost("{I_BUKRS}")]
        public IActionResult PostRFCCliente(string I_BUKRS, MODEL_ZSDFV_RFC_FATURAMENTO _JsonRecebidoPostAPI)
        {
            if (I_BUKRS.ToUpper() != _JsonRecebidoPostAPI.BUKRS.ToUpper())
            {
                return BadRequest();
            }


            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS}");
                Parametro_Campos_Obrigatorios.Add($"I_ERDAT_DE,{_JsonRecebidoPostAPI.ERDAT_DE}");
                Parametro_Campos_Obrigatorios.Add($"I_ERDAT_ATE,{_JsonRecebidoPostAPI.ERDAT_ATE}");




                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");
                //  Parametro_Todos_Campos.Add($"I_ERDAT_DE,{_JsonRecebidoPostAPI.ERDAT_DE},   ");
                //  Parametro_Todos_Campos.Add($"I_ERDAT_ATE,{_JsonRecebidoPostAPI.ERDAT_ATE},   ");


                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_FATURAMENTO", "ZESD_RFC_FATURAMENTO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                string retornojson = JsonConvert.SerializeObject(returnAPI.Table[0]);


                return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }

        }
    }
}