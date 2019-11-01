using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_320_ConsultaCondicaoPagamentoOrgOVController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA CONDIÇÃO DE PAGAMENTO x ORG. x ORDEM DE VENDAS CASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        ///         
        /// * AUART     - Tipo de documento de vendas
        /// * VKORG     - Organização de vendas
        /// * KUNNR     - Nº cliente
        /// * ZTERM     - Chave de condições de pagamento
        /// * BEGDA     - Início da validade
        /// * ENDDA     - Fim da validade
        /// 
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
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
                string TableName = "ZSDCPOV";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("AUART");
                Fields.Add("VKORG");
                Fields.Add("KUNNR");
                Fields.Add("ZTERM");
                Fields.Add("BEGDA");
                Fields.Add("ENDDA"); 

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