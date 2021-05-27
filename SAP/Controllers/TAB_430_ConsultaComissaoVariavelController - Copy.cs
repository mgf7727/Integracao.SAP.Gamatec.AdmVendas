using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_430_ConsultaComissaoVariavelController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA COMISSAO VARIAVEL CADASTRADA NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * BUKRS             - Empresa
        /// * VKGRP             - Equipe de vendas
        /// * PERC_DA_DE        - % DA De
        /// * PERC_DA_ATE       - % DA Até
        /// * VALIDO_DE         - Data no formato AAAAMMDD como carac.(8)
        /// * VALIDO_ATE        - Data no formato AAAAMMDD como carac.(8)
        /// * PERC_COM_ADIC     - % Comissão Adicional
        /// 
        /// </remarks>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibided</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetTable()
        {

            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "ZSDCOM_VAR";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("BUKRS");
                Fields.Add("VKGRP");
                Fields.Add("PERC_DA_DE");
                Fields.Add("PERC_DA_ATE");
                Fields.Add("VALIDO_DE");
                Fields.Add("VALIDO_ATE");
                Fields.Add("PERC_COM_ADIC");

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

                // var Tabela1json = returnAPI.Table[0];

                #endregion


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