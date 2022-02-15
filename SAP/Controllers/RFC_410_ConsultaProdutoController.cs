using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAP.Model;
using System;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_410_ConsultaProdutoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE PRODUTOS SAP FILTRADOS CONFORME PARAMETROS ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        ///  * MATNR       - Código do Produto
        ///  * EAN11       - Código de Barras do Produto
        ///  * WERKS       - Código do Centro de Distrubuição(Fábricas)
        ///  * BUKRS       - Código da Empresa
        ///  * PRDHA       - Código da Família do Produto
        ///  * MATKL       - Código do Grupo do Produto
        ///  * GROES       - Medida Altura x Expessura x Largura
        ///  * MAKTX       - Nome do Produto
        ///  * VTEXT       - Nome da Família do Produto
        ///  * WGBEZ       - Nome do Grupo do Produto
        ///  * STEUC       - Numero do NCM do Produto
        ///  * BRGEW       - Peso Bruto do Produto
        ///  * NTGEW       - Peso Líquido do Produto
        ///  * VALORCUSTO  - Valor do Custo do Produto
        ///  * MEINS       - Unidade do Produto
        ///  * LABST       - Quantidade em Estoque
        ///  * TAXM1       - Classificação Fiscal
        ///  * MTORG       - Origem Material
        ///  * DESC_MTORG  - Descrição da Origem Material
        ///  * MTART       - Tipo Material
        ///  * VOLUM       - Volume
        ///  * VOLEH       - Unidade de Medida do Volume
        ///  * OWNPR       - Produção Própria
        ///  * MTUSE       - Utilização
        ///  * DESC_MTUSE  - Descrição da Utilização
        ///  * LGORT       - Depósito       
        ///  * EST_DISPONIVEL - Estoque disponível    
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "BUKRS"    : "BM20", 
        ///        "MATNR"    : "310042445",  
        ///        "WERKS"    : "ET33",
        ///        "MTORG"    : "0", 
        ///        "MTART"    : "ZFER",
        ///        "PRDHA"    : "PO21000010",
        ///        "STEUC"    : "0068118200",
        ///        "LGORT"    : "ACAB" 
        ///     }  
        ///     
        ///  API(s) Relacionada(s):
        ///     
        ///     - TAB_010_ConsultaEmpresa
        ///     - TAB_020_ConsultaCentro
        ///     - TAB_100_ConsultaTipoDeMaterial
        ///     
        /// </remarks>
        /// <param name="I_BUKRS">Código da empresa BM20</param>
        /// <param name="I_WERKS">Código do centro "Unidade Fabril" ET33</param>
        /// <param name="I_MTART">Tipo do matérial ZFER</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>   
        [HttpPost("{I_BUKRS}")]
        public IActionResult PostRFCProduto(string I_BUKRS, string I_WERKS, string I_MTART, MODEL_ZSDFV_RFC_GET_PRODUTO _JsonRecebidoPostAPI)
        {
            if (I_BUKRS != _JsonRecebidoPostAPI.BUKRS) { return BadRequest(); }
            if (I_WERKS != _JsonRecebidoPostAPI.WERKS) { return BadRequest(); }
            if (I_MTART != _JsonRecebidoPostAPI.MTART) { return BadRequest(); }
            if ((_JsonRecebidoPostAPI.LGORT != "ACAB") && (_JsonRecebidoPostAPI.LGORT != "ECOM")) { return BadRequest(); }

            try
            {
                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GET_PRODUTO.Get_Produto(_JsonRecebidoPostAPI.BUKRS, _JsonRecebidoPostAPI.MATNR, _JsonRecebidoPostAPI.WERKS, _JsonRecebidoPostAPI.MTORG, _JsonRecebidoPostAPI.MTART, _JsonRecebidoPostAPI.PRDHA, _JsonRecebidoPostAPI.STEUC, _JsonRecebidoPostAPI.LGORT);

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