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
    public class TAB_250_ConsultaListaMaterialOrgVendasCanalDistribuicaoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA PRODUTO COM ORGANIZAÇÃO DE VENDAS E CANAL DE DISTRIBUIÇÃO CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * MATNR     -  Material
        /// * VKORG     -  Organização vendas
        /// * VTWEG     -  Canal distribuição
        ///     
        /// </remarks>
        /// <param name="I_VKORG">Organização vendas</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet("{I_VKORG}")]
        public IActionResult GetTable(string I_VKORG)
        {

            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "MVKE";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("MATNR");
                Fields.Add("VKORG");
                Fields.Add("VTWEG");

                //Filters
                List<string> Filters = new List<string>();
                Filters.Add("LVORM <> 'X'");
                Filters.Add($"AND VKORG = '{I_VKORG}'");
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