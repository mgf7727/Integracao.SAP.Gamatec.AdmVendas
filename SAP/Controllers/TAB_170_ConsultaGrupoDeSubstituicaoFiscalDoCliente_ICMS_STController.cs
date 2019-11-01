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
    public class TAB_170_ConsultaGrupoDeSubstituicaoFiscalDoCliente_ICMS_STController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA GRUPO DE SUBSTITUICAO FISCAL DO CLIENTE (ICMS ST) CADASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * J_1BTXSTG-STGRP       - Grp. Cliente Grp Sub.Fiscal
        /// * J_1BTXSTG-EXEMPT      - Isento
        /// * J_1BTXSTGT-DESCRIP    - Denominação 
        ///     
        /// </remarks>
        /// <param name="I_TATYP">Caterogia Imposto</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>      
        [HttpGet()]
        public IActionResult GetTable()
        {

            try
            {
                #region Tabela1
                //Nome da tabela
                string TableName = "J_1BTXSTG";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("STGRP");
                Fields.Add("EXEMPT");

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
                string TableName2 = "J_1BTXSTGT";

                //Fields
                List<string> Fields2 = new List<string>();
                Fields2.Add("DESCRIP");

                //Filters
                List<string> Filters2 = new List<string>();
                Filters2.Add("LANGU = 'P'");

                returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General(TableName2, Fields2, Filters2);


                DataTable Tabela2json = returnAPI.Table[0];

                #endregion             

                #region JOIN DataTable
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("STGRP", typeof(string));
                dtResult.Columns.Add("EXEMPT", typeof(string));
                dtResult.Columns.Add("DESCRIP", typeof(string));

                var result = (from t1 in Tabela1json.AsEnumerable()
                              join t2 in Tabela2json.AsEnumerable()
                              on t1.Field<string>("STGRP") equals t2.Field<string>("STGRP")
                              select dtResult.LoadDataRow(new object[]
                              {
                                t1.Field<string>("STGRP"),
                                t1.Field<string>("EXEMPT"),
                                t2.Field<string>("DESCRIP")
                              }, false))
                              .OrderBy(r => r.Field<string>("STGRP"))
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