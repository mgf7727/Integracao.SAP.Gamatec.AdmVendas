using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_360_ConsultaDocumentoDeFaturamentoController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA DOCUMENTO DE FATURAMENTO CASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        ///         
        /// * FAKSP     - Bloqueio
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
                string TableName = "TVFS";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("FAKSP");

                //Filters
                List<string> Filters = new List<string>();
                // Filters.Add("LANGU = 'P'");       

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
                string TableName2 = "TVFST";

                //Fields
                List<string> Fields2 = new List<string>();
                Fields2.Add("FAKSP");
                Fields2.Add("VTEXT");

                //Filters
                List<string> Filters2 = new List<string>();
                Filters2.Add("SPRAS = 'P'");

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName2, Fields2, Filters2);


                DataTable Tabela2json = returnAPI.Table[0];

                #endregion             

                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("FAKSP", typeof(string));
                dtResult.Columns.Add("VTEXT", typeof(string));

                var result = (from t1 in Tabela1json.AsEnumerable()
                              join t2 in Tabela2json.AsEnumerable()
                              on t1.Field<string>("FAKSP") equals t2.Field<string>("FAKSP")
                              select dtResult.LoadDataRow(new object[]
                              {
                                //t1.Field<string>("LIFSP1"),
                                t2.Field<string>("FAKSP"),
                                t2.Field<string>("VTEXT")
                              }, false))
                              .OrderBy(r => r.Field<string>("FAKSP"))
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