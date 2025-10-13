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
    //[Authorize(Roles = "Administrator,System")]
    public class TAB_280_ConsultaDomicilioFiscalController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA DOMICILIOS FISCAIS CADASTRADOS NO SAP POR FAIXA DE CEP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * COUNTRY       - Chave do país
        /// * REGION        - Região(país, estado, província, condado)
        /// * PSTCD_FROM    - Primeiro código postal do município
        /// * PSTCD_TO      - Último código postal do município
        /// * TAXJURCODE    - Código do domicílio fiscal p/cálculo brasileiro do imposto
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
                string TableName = "J_1BTREG_CITY";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("COUNTRY");
                Fields.Add("REGION");
                Fields.Add("PSTCD_FROM");
                Fields.Add("PSTCD_TO");
                Fields.Add("TAXJURCODE");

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