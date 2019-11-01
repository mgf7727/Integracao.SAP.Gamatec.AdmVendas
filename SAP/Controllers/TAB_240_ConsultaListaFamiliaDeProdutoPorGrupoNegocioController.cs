using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_240_ConsultaListaFamiliaDeProdutoPorGrupoNegocioController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA FAMILIA DE PRODUTOS POR GRUPO DE NEGOCIO CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * ZGRANDE_FAMILIA     -  Grande Família
        /// * MATKL               -  Grupo de mercadorias
        /// * GRND_FAMILIA        -  Denominação do grupo de Grande Família
        /// * GRP_PRODUTO         -  Denominação do Grupo de Produtos
        /// * UM                  -  UM
        /// * UMP                 -  Unidade Medida de Planejamento
        /// * Z_MOLDADO           -  Moldado
        /// * Z_GDFAM_CART        -  Grande Familia Relat Carteira
        /// * Z_GRP_NEGOCIO       -  Grupo de Negócios
        /// * LINE_INDEX          -  Entrada em tabela
        ///     
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetTable()
        {

            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "ZCOCOMPFAM";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("ZGRANDE_FAMILIA");
                Fields.Add("MATKL");
                Fields.Add("GRND_FAMILIA");
                Fields.Add("GRP_PRODUTO");
                Fields.Add("UM");
                Fields.Add("UMP");
                Fields.Add("Z_MOLDADO");
                Fields.Add("Z_GDFAM_CART");
                Fields.Add("Z_GRP_NEGOCIO"); 

                //Filters
                List<string> Filters = new List<string>();
                //  Filters.Add("BUKRS LIKE 'BM2%'");
                //  Filters.Add("OR BUKRS LIKE 'BM3%'");         

                var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName, Fields, Filters);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                var Tabela1json = returnAPI.Table[0];

                #endregion


                string retornojson = JsonConvert.SerializeObject(Tabela1json);
                return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }
        }
    }
}