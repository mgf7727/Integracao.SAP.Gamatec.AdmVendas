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
    public class RFC_060_ConsultaICMSExcecaoDinamicaController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA ICMS EXCECAO DINAMICA CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * LAND1             - Chave do país
        /// * SHIPFROM          - Dom.Fiscal - Emissor
        /// * SHIPTO            - Dom.Fiscal - Recebedor
        /// * GRUOP             - Grupo
        /// * VALUE             - Value1
        /// * VALUE2            - Value2
        /// * VALUE3            - Value3
        /// * VALIDFROM         - Válido Desde
        /// * VALIDTO           - Válido ate
        /// * RATE              - Aliquota_ICMS
        /// * BASE              - Base de cálculo
        /// * EXEMPT            - Sem cálculo ICMS - outra base
        /// * TAXLAW            - Direito fiscal: ICMS
        /// * CONVEN100         - CONVEN100
        /// * SPECF_RATE        - FCP - Rate
        /// * SPECF_BASE        - FCP - Base
        /// * PARTILHA_EXEMPT   - PARTILHA_EXEMPT
        /// * SPECF_RESALE      - SPECF_RESALE
        ///     
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetRFC()
        {
            try
            {
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_ICMS_EX_DINAMICA", "E_ZSDFV_ICMS_EX_DINAMICA", null, null);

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