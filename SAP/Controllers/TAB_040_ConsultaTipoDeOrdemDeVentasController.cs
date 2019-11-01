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
    public class TAB_040_ConsultaTipoDeOrdemDeVendasController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA COM TIPOS DE ORDEM DE VENDAS CADASTRADOS NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * AUART        - Tipo docto venda
        /// * VBTYP        - Ctg.Docto venda
        /// * BEZEI        - Denominação TVAKT
        /// * TXSDC        - Tipo imposto J_1BSDICA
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
                string TableName = "TVAK";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("AUART");
                Fields.Add("VBTYP");

                //Filters
                List<string> Filters = new List<string>();
                Filters.Add("AUART LIKE 'Z%'");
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
                Tabela1json = Tabela1json.DefaultView.ToTable(true);

                #endregion

                #region Tabela2
                //Nome da tabela
                string TableName2 = "TVAKT";

                //Fields
                List<string> Fields2 = new List<string>();
                Fields2.Add("AUART");
                Fields2.Add("BEZEI");

                //Filters
                List<string> Filters2 = new List<string>();
                Filters2.Add("AUART LIKE 'Z%'");
                Filters2.Add("AND SPRAS = 'P'");

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName2, Fields2, Filters2);


                DataTable Tabela2json = returnAPI.Table[0];

                Tabela2json = Tabela2json.DefaultView.ToTable(true);
                #endregion

                #region Tabela3
                //Nome da tabela
                string TableName3 = "J_1BSDICA";

                //Fields
                List<string> Fields3 = new List<string>();
                Fields3.Add("AUART");
                Fields3.Add("TXSDC");

                //Filters
                List<string> Filters3 = new List<string>();
                Filters3.Add("PSTYV LIKE 'Z%'");
                //Filters.Add("AND GEWEI = 'KG'");         

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName3, Fields3, Filters3);

                DataTable Tabela3json = returnAPI.Table[0];

                Tabela3json = Tabela3json.DefaultView.ToTable(true);
                //dt = dt.DefaultView.ToTable(true);
                //var dt3Result = (from r in Tabela3json.AsEnumerable() select r["AUART"]).Distinct().ToList();



                #endregion

                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("AUART", typeof(string));
                dtResult.Columns.Add("VBTYP", typeof(string));
                dtResult.Columns.Add("BEZEI", typeof(string));
                dtResult.Columns.Add("TXSDC", typeof(string));


                //var result = (from t1 in Tabela1json.AsEnumerable()
                //              join t2 in Tabela2json.AsEnumerable()
                //              on t1.Field<string>("AUART") equals t2.Field<string>("AUART")
                //              join t3 in Tabela3json.AsEnumerable()
                //              on t1.Field<string>("AUART") equals t3.Field<string>("AUART")
                //              into x
                //              select x).ToList();

                var result = (from t1 in Tabela1json.AsEnumerable()
                              join t2 in Tabela2json.AsEnumerable()
                              on t1.Field<string>("AUART") equals t2.Field<string>("AUART")
                              join t3 in Tabela3json.AsEnumerable()
                              on t2.Field<string>("AUART") equals t3.Field<string>("AUART")
                              select dtResult.LoadDataRow(new object[]
                              {
                                t1.Field<string>("AUART"),
                                t1.Field<string>("VBTYP"),
                                t2.Field<string>("BEZEI"),
                                t3.Field<string>("TXSDC")
                              }, false))
                              .OrderBy(r => r.Field<string>("AUART"))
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