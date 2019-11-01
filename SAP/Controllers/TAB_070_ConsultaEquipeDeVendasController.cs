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
    public class TAB_070_ConsultaEquipeDeVendasController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA EQUIPE DE VENDAS CADASTRADA NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * TVKGR-VKGRP   - Equipe de vendas
        /// * TVGRT-BEZEI   - Denominação 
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
                string TableName = "TVKGR";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("VKGRP");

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
                string TableName2 = "TVGRT";

                //Fields
                List<string> Fields2 = new List<string>();
                Fields2.Add("VKGRP");
                Fields2.Add("BEZEI");

                //Filters
                List<string> Filters2 = new List<string>();
                Filters2.Add("SPRAS = 'P'");
                //Filters.Add("AUART LIKE 'Z%'");
                //Filters.Add("AND GEWEI = 'KG'");         

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName2, Fields2, Filters2);


                DataTable Tabela2json = returnAPI.Table[0];

                #endregion


                #region Tabela3
                ////Nome da tabela
                //string TableName3 = "J_1BSDICA";

                ////Fields
                //List<string> Fields3 = new List<string>();
                //Fields.Add("AUART");
                //Fields.Add("TXSDC");

                ////Filters
                //List<string> Filters3 = new List<string>();
                //Filters.Add("PSTYV LIKE 'Z%'");
                ////Filters.Add("AND GEWEI = 'KG'");         

                //returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName3, Fields3, Filters3);

                //DataTable Tabela3json = returnAPI.Table;

                #endregion


                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("VKGRP", typeof(string));
                dtResult.Columns.Add("BEZEI", typeof(string));


                //var result = (from t1 in Tabela1json.AsEnumerable()
                //              join t2 in Tabela2json.AsEnumerable()
                //              on t1.Field<string>("AUART") equals t2.Field<string>("AUART")
                //              join t3 in Tabela3json.AsEnumerable()
                //              on t1.Field<string>("AUART") equals t3.Field<string>("AUART")
                //              into x
                //              select x).ToList();

                var result = (from t1 in Tabela1json.AsEnumerable()
                              join t2 in Tabela2json.AsEnumerable()
                              on t1.Field<string>("VKGRP") equals t2.Field<string>("VKGRP")
                              //join t3 in Tabela3json.AsEnumerable()
                              //on t2.Field<string>("AUART") equals t3.Field<string>("AUART")
                              select dtResult.LoadDataRow(new object[]
                              {
                                t1.Field<string>("VKGRP"),
                                t2.Field<string>("BEZEI")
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