using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_050_ConsultaOrganizacaoDeVendasController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE ORGANIZAÇÕES DE VENDAS CADASTRADAS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * BUKRS     - Empresa
        /// * VKORG     - Organização de venda
        /// * VTEXT     - Denominação    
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
                string TableName = "TVKO";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("BUKRS");
                Fields.Add("VKORG");

                //Filters
                List<string> Filters = new List<string>();
                //Filters.Add("AUART LIKE 'Z%'");
                //Filters.Add("AND GEWEI = 'KG'");         

                var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName, Fields, Filters);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                  return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                DataTable Tabela1json = returnAPI.Table[0];

                #endregion

                #region Tabela2
                //Nome da tabela
                string TableName2 = "TVKOT";

                //Fields
                List<string> Fields2 = new List<string>();
                Fields2.Add("VKORG");
                Fields2.Add("VTEXT");

                //Filters
                List<string> Filters2 = new List<string>();
                Filters2.Add("SPRAS = 'PT'");      

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName2, Fields2, Filters2);


                DataTable Tabela2json = returnAPI.Table[0];

                #endregion
                

                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("BUKRS", typeof(string));
                dtResult.Columns.Add("VKORG", typeof(string));
                dtResult.Columns.Add("VTEXT", typeof(string));
                               
                var result = (from t2 in Tabela1json.AsEnumerable()
                              join t1 in Tabela2json.AsEnumerable()
                              on t2.Field<string>("VKORG") equals t1.Field<string>("VKORG")
                              //join t3 in Tabela3json.AsEnumerable()
                              //on t2.Field<string>("AUART") equals t3.Field<string>("AUART")
                              select dtResult.LoadDataRow(new object[]
                              {
                                t2.Field<string>("BUKRS"),
                                t2.Field<string>("VKORG"),
                                t1.Field<string>("VTEXT")
                              }, false))
                              .OrderBy(r => r.Field<string>("VKORG"))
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