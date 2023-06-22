using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles = "Administrator,System")]
    public class RFC_020_ConsultaCondicaoDePagamentoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE CONDICOES DE PAGAMENTO CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * ZTERM                 - Código da Condição de Pagamento
        /// * TEXT1                 - Nome da Condição de Pagamento
        /// * RATNR                 - Quantidade de Parcelas da Condição(SOMA DAS LINHAS)
        /// * PRAZO_MEDIO_PAGAMENTO - Prazo Médio Pagamento
        ///     
        /// </remarks>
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CONDICAOPAGTO", "E_ZSDFV_CONDICAOPAGAMENTO", null, null);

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