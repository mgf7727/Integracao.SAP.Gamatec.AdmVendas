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
    public class RFC_130_ConsultaIPIMaterialController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA IPI POR MATERIAL CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * MATNR Material
        /// * VALIDFROM Válido Desde
        /// * RATE                  aliquota
        /// * BASE                  Base de cálculo
        /// * EXEMPT                Outra_base
        /// * TAXLAW                Direito Fiscal
        /// * AMOUNT Taxa IPI por unidade
        /// * FACTOR                Núm.unidades IPI
        /// * UNIT Unid_referencia
        /// * WAERS Moeda
        /// * MINPRICE_AMOUNT PreçoMinimo
        /// * MINPRICE_CURRENCY MINPRICE_CURRENCY
        /// * MINPRICE_QUANTITY Preço minimo Quantidade
        /// * MINPRICE_UOM MINPRICE_UOM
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_IPI_MATERIAL", "E_ZSDFV_IPI_MATERIAL", null, null);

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