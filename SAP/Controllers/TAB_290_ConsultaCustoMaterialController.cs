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
    public class TAB_290_ConsultaCustoMaterialController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA CUSTO DO PRODUTO WF CASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * GJAHR         - Exercicio
        /// * MONAT         - Mes do exercicio
        /// * VALIDODESDE   - Inicio da validade do registro de condicao
        /// * BUKRS         - Empresa
        /// * WERKS         - Centro
        /// * MATNR         - No do material
        /// * CSMTP         - Custo Materia Prima
        /// * CSGGFV        - Gastos Gerais Fabr. Variavel
        /// * CSMOD         - Custo Mao de Obra
        /// * CSGGFF        - Gastos Gerais Fabr.Fixo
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
                string TableName = "ZSDWF11";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("GJAHR");
                Fields.Add("MONAT");
                Fields.Add("VALIDODESDE");
                Fields.Add("BUKRS");
                Fields.Add("WERKS");
                Fields.Add("MATNR");
                Fields.Add("CSMTP");
                Fields.Add("CSGGFV");
                Fields.Add("CSMOD");
                Fields.Add("CSGGFF");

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