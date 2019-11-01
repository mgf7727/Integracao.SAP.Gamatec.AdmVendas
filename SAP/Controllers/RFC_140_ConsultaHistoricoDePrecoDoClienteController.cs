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
    public class RFC_140_ConsultaHistoricoDePrecoDoClienteController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA HISTORICO DE PRECO DO CLIENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * GRUOP             - Alíquota de ICMS Externa
        /// * MATNR             - Nº do material
        /// * RAIZ_CNPJ         - Nº CNPJ
        /// * CPF               - Nº CPF
        /// * MPR_CLI_ANO_ATU   - Maior Pr.Cliente Pai - Ano Atual
        /// * MPR_CLI_ANO_ANT   - Maior Pr.Cliente Pai - Ano Anterior
        /// * ULT_PRECO_CLI     - Último preço do cliente
        /// * DT_ATUALIZ        - Data última atualização
        /// 
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetRFCCliente()
        {
            try
            {
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_HISTORICO_PRECO", " E_ZSDFV_HISTORICO_PRECO", null, null);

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