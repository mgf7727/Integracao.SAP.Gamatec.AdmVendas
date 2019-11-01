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
    public class RFC_120_ConsultaIPIDinamicaController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA IPI DINAMICA CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * GRUOP                 - Grupo
        /// * VALUE                 - Value1
        /// * VALUE2                - Value2
        /// * VALUE3                - Value3
        /// * VALIDFROM             - Válido Desde
        /// * RATE                  - Aliquota
        /// * BASE                  - Base de cálculo
        /// * EXEMPT                - Outra_base
        /// * TAXLAW                - Direito Fiscal
        /// * AMOUNT                - Taxa IPI por unidade
        /// * FACTOR                - Núm.unidades IPI
        /// * UNIT                  - Unid_referencia
        /// * WAERS                 - Moeda
        /// * MINPRICE_AMOUNT       - PreçoMinimo
        /// * MINPRICE_CURRENCY     - Moeda
        /// * MINPRICE_QUANTITY     - Preço minimo Quantidade
        /// * MINPRICE_UOM          - Unidade de Medida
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_IPI_DINAMICA", "E_ZSDFV_IPI_DINAMICA", null, null);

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