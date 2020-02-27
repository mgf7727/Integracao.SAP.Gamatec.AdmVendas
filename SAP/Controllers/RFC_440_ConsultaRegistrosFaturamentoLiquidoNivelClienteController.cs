using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAP.Model;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_440_ConsultaRegistrosFaturamentoLiquidoNivelClienteController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA REGISTROS FATURAMENTO LÍQUIDO (Nível do Cliente) CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * KUNNR             - Código do Cliente
        /// * BUKRS             - Código da Empresa
        /// * VKORG             - Organização de vendas
        /// * VTWEG             - Canal de Distribuição
        /// * SPART             - Setor de Atividade
        /// * VKBUR             - Escritório de venda
        /// * KONDA             - Grupo de preço
        /// * KUNN2             - Código da Rede
        /// * VKGRP             - Código do Representante
        /// * FATLIQATUA        - Valor de Faturamento do Mês Anterior
        /// * NAME1             - Nome do Cliente
        /// * KDGRP             - Nome do Grupo do Cliente
        /// * VALORAFATURAR     - Valor a ser faturado para mudar nível
        /// * DATAATUA          - Data última atualização
        /// * DATAPROX          - Data Próxima verificação
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///         "BUKRS" : "BM20",
        ///         "VKORG" : "RESS",
        ///         "KUNNR" : "",
        ///         "VTWEG" : "",
        ///         "SPART" : ""
        ///     }       
        ///     
        ///  API(s) Relacionada(s):
        ///     
        ///     - TAB_010_ConsultaEmpresa 
        ///     - TAB_050_ConsultaOrganizacaoDeVendas 
        ///     
        ///  NOTA:  
        /// 
        /// </remarks>
        /// <param name="I_BUKRS">Código da Empresa Ex.: BM20</param>
        /// <param name="I_VKORG">Organização de vendas Ex.: RESS</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpPost("{I_BUKRS},{I_VKORG}")]
        public IActionResult PostRFCCliente(string I_BUKRS, string I_VKORG,  MODEL_ZSDFV_RFC_GET_FATURAM_LIQUIDO _JsonRecebidoPostAPI)
        {
            #region Parametes validate
            if (I_BUKRS != _JsonRecebidoPostAPI.BUKRS)
            {
                return BadRequest();
            }
            if (I_VKORG != _JsonRecebidoPostAPI.VKORG)
            {
                return BadRequest();
            }

            #endregion

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS}");
                Parametro_Campos_Obrigatorios.Add($"I_VKORG,{_JsonRecebidoPostAPI.VKORG}");
               

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR},   ");
                Parametro_Todos_Campos.Add($"I_VTWEG,{_JsonRecebidoPostAPI.VTWEG},   ");
                Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   "); 
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");
                                 
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_FATURAM_LIQUIDO", "E_ZSDFV_FATURAMENTO_LIQUIDO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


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