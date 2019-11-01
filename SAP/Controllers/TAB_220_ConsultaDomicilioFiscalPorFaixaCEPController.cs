using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Administrator,System")]
    public class TAB_220_ConsultaDomicilioFiscalPorFaixaCEPController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA DOMICILIOS FISCAIS POR FAIXA DE CEPS CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * COUNTRY       - Chave do país
        /// * REGION        - Região
        /// * PSTCD_FROM    - Código postal de
        /// * PSTCD_TO      - CEP até
        /// * TAXJURCODE    - Cód.domicílio fiscal
        /// * LINE_INDEX    - Entrada em tabela
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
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
                //Filters.Add("SPRAS = 'P'");

                var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName, Fields, Filters);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                  return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                DataTable Tabela1json = returnAPI.Table[0];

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