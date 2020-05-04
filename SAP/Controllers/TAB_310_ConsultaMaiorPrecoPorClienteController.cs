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
    public class TAB_310_ConsultaMaiorPrecoPorClienteController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA MAIOR PRECO POR CLIENTE WF CASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        ///         
        /// * MATNR	            - Nº do material
        /// * RAIZ_CNPJ         - Nº CNPJ
        /// * CPF               - Nº CPF
        /// * MPR_CLI_ANO_ATU   - Maior Pr.Cliente Pai - Ano Atual
        /// * MPR_CLI_ANO_ANT   - Maior Pr.Cliente Pai - Ano Anterior
        /// * ULT_PRECO_CLI     - Último preço do cliente
        /// * DT_ATUALIZ        - Data última atualização
        /// * ULT_DESCTO_ADIC	- Ultimo Desconto Adicional
        /// * ULT_PR_SEM_TAXA	    - Último Preço Sem Taxa
        /// * NUM_OV_ULT_PRECO    - Documento de vendas
        /// * ITEM_OV             - Item do documento de vendas
        /// 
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
                string TableName = "ZSDWF13";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("MATNR");
                Fields.Add("RAIZ_CNPJ");
                Fields.Add("CPF");
                Fields.Add("MPR_CLI_ANO_ATU");
                Fields.Add("MPR_CLI_ANO_ANT");
                Fields.Add("ULT_PRECO_CLI");
                Fields.Add("DT_ATUALIZ");
                Fields.Add("ULT_DESCTO_ADIC");
                Fields.Add("ULT_PR_SEM_TAXA");
                Fields.Add("NUM_OV_ULT_PRECO");
                Fields.Add("ITEM_OV");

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