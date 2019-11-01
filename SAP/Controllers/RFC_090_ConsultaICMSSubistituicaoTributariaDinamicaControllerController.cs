using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Administrator,System")]
    public class RFC_090_ConsultaICMSSubistituicaoTributariaDinamicaController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA ICMS COM SUBISTITUICAO TRIBUTARIA DINAMICA CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * LAND1             - Pais
        /// * SHIPFROM          - Dom_fiscal_emissor
        /// * SHIPTO            - Dom_fiscal_recebedor
        /// * GRUOP             - Grupo
        /// * VALUE             - Value1
        /// * VALUE2            - Value2
        /// * VALUE3            - Value3
        /// * STGRP             - Grupo SubFiscal
        /// * VALIDFROM         - Valido_desde
        /// * VALIDTO           - Valido_Ate
        /// * SUR_TYPE          - Regra de Cálculo
        /// * DESC_SUR_TYPE     - Descrição Regra de Cálculo
        /// * RATE              - MVA
        /// * PRICE             - Preço fixo
        /// * FACTOR            - Num_unidades
        /// * UNIT              - Unit
        /// * BASERED1          - Base Red. 1
        /// * BASERED2          - Base Red. 2
        /// * ICMSBASER         - Reduz_ICMS
        /// * MINPRICE          - Preço mínimo
        /// * WAERS             - Moeda
        /// * MINFACT           - Fator prç.mín
        /// * SURCHIN           - Sem sobretaça
        /// * FCP_BASERED1      - Base Red. 1 for FCP
        /// * FCP_BASERED1      - Base Red. 2 for FCP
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_ICMS_ST_DINAMICA", "E_ZSDFV_ICMS_ST_EX_DINAMICA", null, null);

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