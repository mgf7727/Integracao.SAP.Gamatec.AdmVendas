using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json; 

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_390_ConsultaPercentuaisDeComissaoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE PERCENTUAIS DE COMISSÃO CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * KOLNR         - Seqüência de acesso - acesso
        /// * AUART_SD      - Tipo de documento de vendas
        /// * KUNNR         - Nº cliente
        /// * MATKL         - Grupo de mercadorias
        /// * VKORG         - Organização de vendas
        /// * VTWEG         - Canal de distribuição
        /// * SPART         - Setor de atividade
        /// * VKGRP         - Equipe de vendas
        /// * MATNR         - Nº do material 
        /// * WERKS         - Centro
        /// * INCO1         - Incoterms parte 1
        /// * PERCENTUAL    - Montante ou porcentagem da condição
        /// * VALIDADE_DE   - Início da validade do registro de condição tratada para Gamatec  10 posicoes
        /// * VALIDADE_ATE    - Fim da validade do registro de condição tratada para Gamatec 10 posicoes
        ///     
        /// NOTA: Está API lê da tabela ZSD_PERC_COMISS que é alimentada pela programa ZSDFV_RFC_GET_PERC_COMISSOES 
        /// que é executado diáriamente as 02h e 13h pelo job 02_DD_SD_ZSDFV_RFC_GET_PERC_COMISSOES no SAP.  
        /// </remarks>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>        
        [HttpGet()]
        public IActionResult GetTable()
        {

            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "ZSD_PERC_COMISS";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("KOLNR");
                Fields.Add("AUART_SD");
                Fields.Add("KUNNR");
                Fields.Add("MATKL");
                Fields.Add("VKORG");
                Fields.Add("VTWEG");
                Fields.Add("SPART");
                Fields.Add("VKGRP");
                Fields.Add("MATNR");
                Fields.Add("WERKS");
                Fields.Add("INCO1");
                // Fields.Add("DATAB");
                // Fields.Add("DATBI");
                Fields.Add("PERCENTUAL");
                Fields.Add("VALIDADE_DE");
                Fields.Add("VALIDADE_ATE"); 

                //Filters
                List<string> Filters = new List<string>();
                //  Filters.Add("BUKRS LIKE 'BM2%'");
                //  Filters.Add("OR BUKRS LIKE 'BM3%'");         

                var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName, Fields, Filters);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                var Tabela1json = returnAPI.Table[0];

                #endregion


                string retornojson = JsonConvert.SerializeObject(Tabela1json);
                return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }
        }
    }
}