using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // [Authorize(Roles = "Administrator,System")]
    public class RFC_470_ConsultadDuplicataMovimentoDiaController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA DUPLICATAS EM ABERTO POR CLIENTE CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * BUKRS             - Código da Empresa
        /// * BELNR             - Nº documento de um documento contábil
        /// * KUNNR             - Código do Cliente
        /// * BLDAT             - Data de Emissao do Título
        /// * ZFBDT             - + BSID-ZBD1T Data de Vencimento do Título
        /// * XREF3             - Nosso Número
        /// * XBLNR             - Numero da NF em que o Título está vinculado
        /// * BUZEI             - Numero da Parcela do Título
        /// * DMBTR             - Valor do Saldo
        /// * BANKL             - obter os 3 primeiros dígitos - Código do Banco
        /// * NAME1             - Razão Social do Cliente
        /// * UMSKZ             - Código RZE
        /// * LTEXT             - Denonimação RZE
        /// * VR_TOTAL_TITULO   - Valor Total do Título
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "BLDAT"    : "20210130" 
        ///     }       
        ///     
        ///  API(s) Relacionada(s):
        ///     
        /// </remarks>
        /// <param name="I_DATA">Ex.: 20210130</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpPost("{I_DATA}")]
        public IActionResult PostRFCCliente(string I_DATA,  MODEL_ZSDFV_RFC_GET_DUPL_MOVTO_DIA _JsonRecebidoPostAPI)
        {
            if (I_DATA != _JsonRecebidoPostAPI.BLDAT)
            {
                return BadRequest();
            } 

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_DATA,{_JsonRecebidoPostAPI.BLDAT}");
                //Parametro_Campos_Obrigatorios.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}");

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                //Parametro_Todos_Campos.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS},   ");
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_DUPL_MOVTO_DIA", "T_DUPL_MOVTO_DIA", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);

               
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