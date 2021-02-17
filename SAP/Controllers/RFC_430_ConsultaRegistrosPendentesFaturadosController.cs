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
    public class RFC_430_ConsultaRegistrosPendentesFaturadosController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA PEDIDOS PENDENTES CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * IHREZ             - Código do Pedido da Gamatec
        /// * VBELN             - Numéro Ordem de Venda
        /// * AUART             - Tipo de documento de vendas
        /// * ERDAT             - Data de criação do registro
        /// * POSNR             - Item
        /// * MATNR             - Material
        /// * DATAI             - Data Inicial Consulta
        /// * DATAF             - Data Final Consulta
        /// * PEDIDOS_ABERTO    - Pedidos não completamente faturados
        /// * KWMENG            - Quantidade
        /// * CMGST             - Informa se Possui Bloqueio por Crédito
        /// * DESC_CMGST        - Descrição Informa se Possui Bloqueio por Crédito
        /// * FKIMG             - Saldo a Faturar Quantidade
        /// * NTGEW             - Saldo a Faturar Liquido
        /// * BRGEW             - Saldo Bruto a Faturar
        /// * GBSTK             - Status do Pedido
        /// * DESC_GBSTK        - Descrição Status do Pedido
        /// * ABSTK             - Status de Recusa do Pedido
        /// * DESC_ABSTK        - Descrição Status de Recusa do Pedido
        /// * SPSTG             - Status Geral de bloqueio
        /// * DESC_SPSTG        - Descrição Status Geral de bloqueio
        /// * LIFSK             - Bloqueio de Remessa
        /// * DESC_LIFSK        - Descrição Bloqueio de Remessa
        /// * FAKSK             - Bloqueio de Faturamento
        /// * DESC_FAKSK        - Descrição Bloqueio de Faturamento
        /// * ZTERM             - Condição de Pagamento
        /// * INCO1             - Incoterms 1
        /// * INCO2             - Incoterms 2
        /// * VDATU             - Data Desejada da remessa
        /// * VKBUR             - Escritório de vendas
        /// * VKGRP             - Equipe de vendas
        /// * VKORG             - Organização de vendas
        /// * VTWEG             - Canal de distribuição
        /// * KUNNR		        - Cliente		
        /// * WERKS             - Centro
        /// * BSTKD             - Pedido Cliente
        /// * TXT_TEXTO         - Texto Nota de Cabeçalho
        /// * VR_UNIT_ITEM      - Valor unitário do item
        /// * VR_TOTAL_ITEM     - Valor total do item
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "IHREZ"              : "", 
        ///        "VBELN"              : "3748994",  
        ///        "DATAI"              : "20130601", 
        ///        "DATAF"              : "20130630", 
        ///        "PEDIDOS_ABERTO"     : "", 
        ///        "VKBUR"              : "CRFE", 
        ///        "VKGRP"              : "287", 
        ///        "AUART"              : "ZORB"   
        ///     }       
        ///     
        ///  API(s) Relacionada(s):
        ///     
        ///     - TAB_010_ConsultaEmpresa 
        ///     
        ///  NOTA: Para pesquisa nesta API é necessário verificar:
        ///     * DATAI e DATAF  => Estes campos devem ser preenchidos sempre considerando um intevalo de até 6 meses entre data inicial e final, caso seja passado um intervalo maior do que 6 meses o sistema desconsiderará as datas passadas como parâmetro.
        ///     * DATAI e DATAF  => O intervalo de 6 meses não será considerado caso o campo PEDIDOS_ABERTOS seja igual a "X", neste caso a API retornará todos os pedidos não faturados completamente.
        ///     * PEDIDOS_ABERTO => Se este parametro for igual a "X" a API retornará todos os pedidos não faturados completamente independente da DATAI e DATAF.
        ///       
        /// 
        /// </remarks>
        /// <param name="I_VKGRP">Equipe de Vendas Ex.: 287</param>
        /// <param name="I_DATAI">Data Inicial Pesquisa YYYYMMDD Ex.:20130601</param>
        /// <param name="I_DATAF">Data Final Pesquisa YYYYMMDD Ex.: 20130630</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpPost("{I_VKGRP},{I_DATAI},{I_DATAF}")]
        public IActionResult PostRFCCliente(string I_VKGRP, string I_DATAI, string I_DATAF, MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO _JsonRecebidoPostAPI)
        {
            #region Parametes validate
            if (string.IsNullOrWhiteSpace(I_DATAI))
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(I_DATAF))
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(I_VKGRP))
            {
                return BadRequest();
            }
            #endregion

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_VKGRP,{_JsonRecebidoPostAPI.VKGRP}");
                Parametro_Campos_Obrigatorios.Add($"I_DATAI,{_JsonRecebidoPostAPI.DATAI}");
                Parametro_Campos_Obrigatorios.Add($"I_DATAF,{_JsonRecebidoPostAPI.DATAF}");


                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                Parametro_Todos_Campos.Add($"I_PEDIDOS_ABERTO,{_JsonRecebidoPostAPI.PEDIDOS_ABERTO},   ");
                Parametro_Todos_Campos.Add($"I_IHREZ,{_JsonRecebidoPostAPI.IHREZ},   ");
                Parametro_Todos_Campos.Add($"I_VBELN,{_JsonRecebidoPostAPI.VBELN}, 10");
                Parametro_Todos_Campos.Add($"I_VKBUR,{_JsonRecebidoPostAPI.VKBUR},   ");
                Parametro_Todos_Campos.Add($"I_AUART,{_JsonRecebidoPostAPI.AUART},   ");
                Parametro_Todos_Campos.Add($"I_MATNR,{_JsonRecebidoPostAPI.MATNR}, 18");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_PED_PEN_FATURADO", "E_ZSDFV_PED_PEN_FATURADO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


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