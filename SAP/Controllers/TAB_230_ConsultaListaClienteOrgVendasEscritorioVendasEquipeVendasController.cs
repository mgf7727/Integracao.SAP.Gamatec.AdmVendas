using System;
using System.Collections.Generic;
using System.Data;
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
 //   [Authorize(Roles = "Administrator,System")]
    public class TAB_230_ConsultaListaClienteOrgVendasEscritorioVendasEquipeVendasController : ControllerBase
    {
        /// <summary>
        /// *** LISTA CLIENTE POR ORGANIZACAO DE VENDAS CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * KUNNR         - Código do Cliente
        /// * VKORG         - Organização vendas
        /// * VKGRP         - Equipe de vendas
        /// * VKBUR         - Escritório de vendas
        ///  
        /// 
        ///   Exemplo:  Usar a organização vendas RESP
        ///   
        ///   OBS: Usar somente as organizações de vendas ativas em cada empresa 
        /// </remarks>
        /// <param name="I_VKORG">Organização vendas</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet("{I_VKORG}")]
        public IActionResult GetTable(string I_VKORG)
        {
            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "KNVV";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("KUNNR");
                Fields.Add("VKORG");
                Fields.Add("VKGRP");
                Fields.Add("VKBUR");

                //Filters
                List<string> Filters = new List<string>();
                Filters.Add($"VKORG = '{I_VKORG}'");
                Filters.Add(" AND LOEVM <> 'X'");
                //Filters.Add("LOEVM <> 'X'");

                var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName, Fields, Filters);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    //return Ok();//200
                    //return StatusCode(HttpStatusCode.Accepted);//202
                    //return BadRequest();//400
                    //return InternalServerError(returnAPI.Message);//500
                    //return Unauthorized();//401
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                    //return StatusCode(400, returnAPI.Message); 
                }

                DataTable Tabela1json = returnAPI.Table[0];
                #endregion

                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("KUNNR", typeof(string));
                dtResult.Columns.Add("VKORG", typeof(string));
                dtResult.Columns.Add("VKGRP", typeof(string));
                dtResult.Columns.Add("VKBUR", typeof(string));

                var result = (from t1 in Tabela1json.AsEnumerable()
                              select dtResult.LoadDataRow(new object[]
                              {
                                t1.Field<string>("KUNNR"),
                                t1.Field<string>("VKORG"),
                                t1.Field<string>("VKGRP"),
                                t1.Field<string>("VKBUR")
                              }, false))
                             .OrderBy(r => r.Field<string>("VKGRP"))
                             .Distinct(DataRowComparer.Default)
                             .ToList()
                             .CopyToDataTable<DataRow>();
                #endregion

                string retornojson = JsonConvert.SerializeObject(result);

                return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }
        }
    }
}