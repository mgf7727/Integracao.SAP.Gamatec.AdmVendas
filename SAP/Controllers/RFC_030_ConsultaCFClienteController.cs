using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_030_ConsultaCFClienteController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA CLASSIFICAÇÃO FISCAL DO CLIENTE NO SAP FILTRADOS CONFORME PARAMETROS ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * TATYP             - Caterogia Imposto
        /// * TAXKD             - Calssificação Fiscal
        /// * VTEXT             - Denominação  
        /// </remarks>
        /// <param name="TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetRFCCliente()
        {
            try
            {
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CF_CLIENTE", "E_ZSDFV_CL_CLIENTE", null, null);

                //     _context.LogApi.FindAsync(id);

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(400, returnAPI.Message);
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