using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_070_ConsultaICMSExcecaoMaterialController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA ICMS EXCECAO POR MATERIAL CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * LAND1               - Chave do país
        /// * SHIPFROM            - Dom.Fiscal - Emissor
        /// * SHIPTO              - Dom.Fiscal - Recebedor
        /// * MATNR               - Material
        /// * VALIDFROM           - Válido Desde
        /// * VALIDTO             - Válido ate
        /// * RATE                - Aliquota_ICMS
        /// * BASE                - Base de cálculo
        /// * EXEMPT              - Outra Base
        /// * TAXLAW              - Direito Fiscal
        /// * CONVEN100           - Convenio 100
        /// * SPECF_RATE          - FCP - Rate
        /// * SPECF_BASE          - FCP - Base
        /// * PARTILHA_EXEMPT     - PARTILHA_EXEMPT
        /// * SPECF_RESALE        - FCP - Base
        ///     
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetConsultaICMSExcecaoMaterialController()
        {
            try
            {
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_ICMS_EX_MATERIAL", "E_ZSDFV_ICMS_EX_MATERIAL", null, null);

                //     _context.LogApi.FindAsync(id);

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                  return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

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