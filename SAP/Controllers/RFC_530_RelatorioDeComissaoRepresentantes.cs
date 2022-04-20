using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mime;
using static SAP.Helpers.ConvertStringToJson;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_530_RelatorioDeComissaoRepresentantesController : ControllerBase
    {
        #region GET -- ZSDFV_RFC_RELAT_COMISSAO --> LÊ PEDIDO DO SAP
        /// <summary>
        /// *** CONSULTA O RELATÓRIO DE COMISSAO DOS REPRESENTANTES CALCULADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados      
        ///
        /// Parâmetro obrigatórios para consulta.
        /// 
        /// * IM_BUKRS	                    - Código da empresa
        /// * IM_MES	                    - Número do mês de deseja consultar
        /// * IM_ANO	                    - Número do ano de deseja consultar
        /// 
        /// Estrutura do Arquivo(PEDIDO CABEÇALHO) - E_ZSDFV_CONTR_CREDITO
        /// 
        /// * BURKS	                    - Empresa
        /// * VKBUR                     - Escritório de vendas
        /// * DTINI                     - Data Inicial
        /// * DTFIM                     - Data Fim
        /// * REPRES                    - Representante
        /// * CLIEN                     - Cliente
        /// * NOMCLI                    - Razão Social
        /// * PARCELA                   - Parcela
        /// * DOCCON                    - Duplicata
        /// * NFNUM                     - Nota Fiscal
        /// * DOCVEN                    - Doc.Venda
        /// * DTVEN                     - Vencimento
        /// * DTPGT                     - Dt. Pagamento
        /// * NFTOT                     - Total Nota Fiscal
        /// * DUPTOT                    - Total Duplicata
        /// * COMTOT                    - Comissões
        /// * VL_PERC_COMISS            - Percentual comissão
        /// * ALIQ_IRF                  - Aliquota IRRF
        /// * VALOR_IRF                 - Vr. IRRF
        /// * VALOR_LIQ                 - Comissão liquida
        /// 
        /// </remarks>
        /// <param name="IM_BUKRS">Código da empresa Ex.: BM20</param> 
        /// <param name="IM_MES">Nº do mês Ex.: 01</param> 
        /// <param name="">Nº do ano Ex.: 2019</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpGet("{IM_BUKRS}, {IM_MES}, {IM_ANO}")]
        //[HttpGet]
        public IActionResult GetRFCCliente(string IM_BUKRS, string IM_MES, string IM_ANO)
        {
            try
            {
                #region Parametes validate
                if ((string.IsNullOrWhiteSpace(IM_BUKRS)) || (string.IsNullOrWhiteSpace(IM_MES)) || (string.IsNullOrWhiteSpace(IM_ANO)))
                {
                    return BadRequest();
                }
                #endregion

                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();

                #region Código da Empresa
                if (!string.IsNullOrWhiteSpace(IM_BUKRS))
                {
                    Parametro_Campos_Obrigatorios.Add($"IM_BUKRS,{IM_BUKRS.ToUpper()}");
                }
                #endregion

                #region Nº Mês
                if (!string.IsNullOrWhiteSpace(IM_MES))
                {
                    Parametro_Campos_Obrigatorios.Add($"IM_MES,{IM_MES.PadLeft(2, '0')}");
                }
                #endregion

                #region Nº Ano
                if (!string.IsNullOrWhiteSpace(IM_ANO))
                {
                    Parametro_Campos_Obrigatorios.Add($"IM_ANO,{IM_ANO.PadLeft(4, '0')}");
                }
                #endregion

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                Parametro_Todos_Campos.Add($"IM_REPRES,{" "},   ");
                //Parametro_Todos_Campos.Add($"IM_MES,{IM_MES}, 2");
                //Parametro_Todos_Campos.Add($"IM_ANO,{IM_MES}, 4");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_RELAT_COMISSAO", "TAB_ZFCOM", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                DataSet dtMasterDateils = new DataSet();
                dtMasterDateils.Tables.Add(returnAPI.Table[0]);

                string json = JsonConvert.SerializeObject(dtMasterDateils, Formatting.Indented);

                return StatusCode(200, json);

                //return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }

        }
        #endregion


        public class RetornoPedido
        {
            public string VBELN { get; set; }
        }

        public class RetornoPedidoEliminacao
        {
            public string statuscode { get; set; }
            public string Mensage { get; set; }
        }
    }
}