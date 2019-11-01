using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class TAB_300_ConsultaHistoricoDePrecoPorUFController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA HISTÓRICO DE PREÇO WF POR UF CASTRADO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados - retorno API
        /// 
        /// * REGIO             - Região(país, estado, província, condado)
        /// * MATNR             - Nº do material
        /// * KDGRP             - Grupo de clientes
        /// * PRM_UF_ANO_ATU    - Preço Médio(UF) Ano Atual
        /// * PRM_UF_ANO_ANT    - Preço Médio(UF) Ano Anterior
        /// * DT_ATUALIZ        - Data última atualização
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
                string TableName = "ZSDWF12";

                //Fields
                List<string> Fields = new List<string>();
                Fields.Add("REGIO");
                Fields.Add("MATNR");
                Fields.Add("KDGRP");
                Fields.Add("PRM_UF_ANO_ATU");
                Fields.Add("PRM_UF_ANO_ANT");
                Fields.Add("DT_ATUALIZ");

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