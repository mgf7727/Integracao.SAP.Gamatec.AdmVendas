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
    public class RFC_150_ConsultaPercentuaisDeComissaoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE PERCENTUAIS DE COMISSÃO CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * KOLNR         - Seqüência de acesso - acesso
        /// * AUART_SD      - Tipo de documento de vendas
        /// * KUNNR         - Nº cliente
        /// * MATKL         - Grupo de mercadorias
        /// * VKORG         - Organização de vendas
        /// * VTWEG         - Canal de distribuição
        /// * SPART         - Setor de atividade
        /// * VKGRP         - Equipe de vendas
        /// * MATNR         - Nº do material
        /// * DATAB         - Início da validade do registro de condição
        /// * DATBI         - Fim da validade do registro de condição
        /// * PERCENTUAL    - Montante ou porcentagem da condição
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
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_PERC_COMISSOES", "E_ZSDFV_PERCENTUAL_COMISSOES", null, null);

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