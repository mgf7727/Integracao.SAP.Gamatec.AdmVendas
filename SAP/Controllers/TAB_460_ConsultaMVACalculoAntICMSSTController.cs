using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_460_ConsultaMVACalculoAntICMSSTController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA TABELA MVA CÁLCULO ANT. ICMS ST SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        ///| Campo          | Denominação                                                   | Tipo  | Tamanho   | Decimais  |
        ///| -------------- | --------------------------------------------------------------|-------|-----------|-----------|
        ///| BUKRS          | Empresa                                                       | CHAR  | 4         | 0         | 
        ///| BRANCH         | Filial                                                        | CHAR  | 4         | 0         | 
        ///| TXJCD          | Domícilio Fiscal Destino                                      | CHAR  | 3         | 0         | 
        ///| ZCOD_NCM       | Código de controle p/imposto seletivo em comércio exterior    | CHAR  | 16        | 0         |
        ///| ZALIQ_MERC_REG | Alíquota Mercado regional                                     | NUMC	| 5	        | 0         |
        ///| MTORG          | Origem do material                                            | CHAR	| 1	        | 0         |
        ///| ZVAL_DESDE     | Validade DE                                                   | DATS	| 8	        | 0         |
        ///| ZVAL_ATE       | Validade Até                                                  | DATS	| 8	        | 0         |
        ///| ZMVA_SEM_FRETE | MVA do produto                                                | DEC	| 6	        | 2         |
        ///| ZMVA_COM_FRETE | MVA do Frete                                                  | DEC	| 6	        | 2         |
        ///| ZALIQ_ICMS     | Alíquota ICMS                                                 | DEC	| 6	        | 2         |
        ///| ZALIQ_FECOEP   | Alíquota FECOEP                                               | DEC	| 6	        | 2         |
        ///| Z_NDEDICMS     | Não deduz ICMS normal                                         | CHAR	| 1	        | 0         |
        ///| ICMSBASER      | Redução ICMS p/sub.fiscal(em %)	                            | DEC	| 6	        | 2         |
        /// 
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
                string TableName = "ZMVAST";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("BUKRS");
                Fields.Add("BRANCH");
                Fields.Add("TXJCD");
                Fields.Add("ZCOD_NCM");
                Fields.Add("ZALIQ_MERC_REG");
                Fields.Add("MTORG");
                Fields.Add("ZVAL_DESDE");
                Fields.Add("ZVAL_ATE");
                Fields.Add("ZMVA_SEM_FRETE");
                Fields.Add("ZMVA_COM_FRETE");
                Fields.Add("ZALIQ_ICMS");
                Fields.Add("ZALIQ_FECOEP");
                Fields.Add("Z_NDEDICMS");
                Fields.Add("ICMSBASER");
             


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