using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_010_ConsultaGrupoDinamicoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA GRUPO DIMAMICO DO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * GRUOP                     - Alíquota de ICMS Externa
        /// * FIELD                     - Campo 1
        /// * FIELD2                    - Campo 2
        /// * FIELD3                    - Campo 3
        /// * CALLER                    - Aplicação
        /// * ACTIVIC                   - ICMS
        /// * ACTIVIP                   - IPI
        /// * ACTIVIS                   - ISS
        /// * ACTIVST                   - ICMS_ST
        /// * ACTIVPI                   - PIS
        /// * ACTIVCO                   - COFINS
        /// * ACTIVWT                   - IMPOSTO_RETIDO      
        /// </remarks>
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_GRP_DINAMICO", "E_ZSDFV_GRP_DINAMICO", null, null);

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
            catch (Exception e)
            {
                string x = e.Message;
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde."); 
            }          
        }
    }
}