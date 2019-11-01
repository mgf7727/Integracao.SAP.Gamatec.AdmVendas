using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_050_ConsultaICMSGeralController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA ICMS GERAL CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * LAND1               - Chave do país
        /// * SHIPFROM            - Dom.Fiscal - Emissor
        /// * SHIPTO              - Dom.Fiscal - Recebedor
        /// * VALIDFROM           - Válido Desde
        /// * RATE                - Aliquota_ICMS
        /// * RATE_F              - Aliquota_ICMS_FRETE
        /// * SPECF_RATE          - FCP - Rate
        /// * SPECF_BASE          - FCP - Base
        /// * PARTILHA_EXEMPT     - SPECF_RESALE
        /// * SPECF_RESALE        - ICMS_PARTILHA_EXCEÇÃO
        ///     
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_ICMS_GERAL", "E_ZSDFV_ICMS_GERAL", null, null);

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