using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Model;
using static SAP.Helpers.ConvertStringToJson;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_540_CartaoCieloController : ControllerBase
    {
        #region GET -- ZSDFV_GET_CARTAO_CIELO --> LÊ CLIENTE DO SAP
        /// <summary>
        /// *** CONSULTA DADOS CARTÃO CIELO EXISTENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados     
        /// 
        /// * BUKRS           - Empresa		
        /// * VBELN           - Nº documento de vendas e distribuição
        /// * PARCELAS        - Número de Parcelas
        /// * NSU             - NSU
        /// * COD_ADQUIRENTE  - Cód.Adquirente
        /// * COD_BANDEIRA    - Cód.Bandeira
        /// * DSC_BANDEIRA    - Denominação Bandeira
        /// * VLR_BRUTO_NSU   - Valor Bruto NSU
        /// 
        /// </remarks>
        /// <param name="I_BUKRS">Código da Empresa Ex.: BM20</param> 
        /// <param name="I_VBELN">Número do pedido/ordem de vendas Ex.: 4364257</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpGet("{I_BUKRS},{I_VBELN}")]

        public IActionResult GetRFCCartaoCielo(string I_BUKRS, string I_VBELN) //, MODEL_ZSDFV_RFC_GET_PEDIDO _JsonRecebidoPostAPI)
        {
            #region Parametes validate
            if (string.IsNullOrWhiteSpace(I_BUKRS))
            {
                return StatusCode(400, "Propriedade BUKRS é obrigatório.");
            }
            #endregion
            #region Parametes validate
            if (string.IsNullOrWhiteSpace(I_VBELN))
            {
                return StatusCode(400, "Propriedade VBELN é obrigatório.");
            }
            #endregion

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{I_BUKRS}");
                Parametro_Campos_Obrigatorios.Add($"I_VBELN,{I_VBELN.PadLeft(10, '0')}");
                // Parametro_Campos_Obrigatorios.Add($"I_KUNNR,{_JsonRecebidoPostAPI.VKORG}");


                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                //Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   ");
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_GET_CARTAO_CIELO", "E_ZSDFV_FI_CIELO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                DataSet dtMasterDateils = new DataSet();
                dtMasterDateils.Tables.Add(returnAPI.Table[0]); // Tabela Master
                //dtMasterDateils.Tables.Add(returnAPI.Table[1]); // Tabela Details
                dtMasterDateils.Tables[0].TableName = "E_ZSDFV_FI_CIELO";
                //dtMasterDateils.Tables[1].TableName = "I_ZSDFV_ITEM_DO_PEDIDO";
                //dtMasterDateils.Relations.Add("r1",
                //                    dtMasterDateils.Tables["I_ZSDFV_PEDIDO"].Columns["VBELN"],
                //                    dtMasterDateils.Tables["I_ZSDFV_ITEM_DO_PEDIDO"].Columns["VBELN"], false);

                string json = JsonConvert.SerializeObject(dtMasterDateils, Formatting.Indented);

                return StatusCode(200, json);

                //return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde.");
            }

        }
        #endregion

        #region POST -- ZSDFV_UPD_CARTAO_CIELO --> MODIFICA DADOS CARTÃO CIELO NO SAP
        /// <summary>
        /// *** MODIFICAR DADOS CARTÃO CIELO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_FI_CIELO
        /// 
        /// * BUKRS           - Empresa		
        /// * VBELN           - Nº documento de vendas e distribuição
        /// * PARCELAS        - Número de Parcelas
        /// * NSU             - NSU
        /// * COD_ADQUIRENTE  - Cód.Adquirente
        /// * COD_BANDEIRA    - Cód.Bandeira
        /// * DSC_BANDEIRA    - Denominação Bandeira
        /// * VLR_BRUTO_NSU   - Valor Bruto NSU
        /// 
        /// LEGENDA: 
        ///  * [BUKRS] - É um campo obrigatório e não pode é modificavel
        ///  * [VBELN] - É um campo obrigatório e pode ser modificado por um novo valor
        /// 
        ///  Exemplo:     POST / Body
        ///   
        ///     {
        ///       "I_ZSDFV_FI_CIELO": [
        ///         {
        ///           "MANDT": "550",
        ///           "BUKRS": "BM20",
        ///           "VBELN": "0004364257",
        ///           "PARCELAS": "099",
        ///           "NSU": "NSU1234567890",
        ///           "COD_ADQUIRENTE": "ADQUIRENTE",
        ///           "COD_BANDEIRA": "03",
        ///           "DSC_BANDEIRA": "American Express",
        ///           "VLR_BRUTO_NSU": "1250,32"
        ///         }
        ///       ]
        ///     }   
        /// </remarks>
        /// <param name="I_VBELN">Número do pedido / ordem de vendas Ex.: 4364257</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        /// 
        [HttpPost("{I_VBELN}")]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PostRFCCartaoCielo([FromBody] object jsonbody, string I_VBELN)
        {
            #region DOCUMETAÇÃO RFCS
            //ZSDFV_RFC_UPD_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I 
            //	I_ZSDFV_PEDIDO		T	I	
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            //	E_RETURN		S	O
            //		- ID
            //		- MSG          
            #endregion

            #region SetUp
            JObject _JsonO;
            OBJReturn returnAPI;
            #endregion

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());

                #region Checagem dos parâmetros
                if (string.IsNullOrWhiteSpace(I_VBELN)) { return StatusCode(400, "É necessário enviar na URL o parâmentro VBELN. Obrigatório!"); }
                if (string.IsNullOrWhiteSpace(_JsonO.SelectToken("I_ZSDFV_FI_CIELO[0]").SelectToken("VBELN").ToString())) return StatusCode(400, "Propriedade VBELN no Json passado no payload é obrigatório.");
                if (I_VBELN != _JsonO.SelectToken("I_ZSDFV_FI_CIELO[0]").SelectToken("VBELN").ToString()) return StatusCode(400, "Parâmetro I_VBELN enviado na URL é diferente da propriedade VBELN enviada no Json payload.");
                if ((_JsonO == null) || (_JsonO.Count == 0)) return StatusCode(400, "Json enviado no payload não pode estar vazio ou nulo.");
                #endregion

                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_UPD_CARTAO_CIELO.CartaoCieloPOST(_JsonO);

                try
                {
                    List<string> Lista = new();
                    var tipo = returnAPI.Table[1].Rows[0].ItemArray[0].ToString().Trim();
                    var ret = returnAPI.Table[1].Rows[0].ItemArray[1].ToString().Trim().TrimStart('0');
                    Lista.Add(ret);
                    return StatusCode(200, ListToJson(tipo, Lista));
                }
                catch
                {
                }


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
                }

                if (returnAPI.ErrorMsg != null)
                {
                    try
                    {
                        var x = returnAPI.ErrorMsg[0];
                    }
                    catch
                    {
                        return StatusCode(200, ListToJson(returnAPI.ErrorMsg));
                    }
                    return StatusCode(400, ListToJson(returnAPI.ErrorMsg));
                }

                if (returnAPI.Table.Count > 0)
                {
                    if (returnAPI.Table[0].TableName == "E_RETURN")
                    {

                        if (returnAPI.Table[0].Rows.Count > 0)
                        {
                            if (returnAPI.DocNumber == null)
                            {
                                return StatusCode(400, TableToJson(returnAPI.Table[0]));
                            }
                            else
                            {
                                return Ok(TableToJson(returnAPI.Table[0]));
                            }
                        }

                    }
                }

                // return StatusCode(400, "Erro no Json passado no body como parâmetro.");
                return StatusCode(returnAPI.StCode, StringToJson("E", "Erro no Json passado no body como parâmetro."));
            }
            catch (Exception e)
            {
                var msg = e.Message;
                //return StatusCode(400, "Erro no Json passado no body como parâmetro.");
                return StatusCode(400, StringToJson("E", "Erro no Json passado no body como parâmetro."));
            }
            #endregion

        }
        #endregion

        #region PUT -- ZSDFV_PUT_CARTAO_CIELO --> CRIA DADOS CARTÃO CIELO NO SAP
        /// <summary>
        /// *** CRIA DADOS CARTÃO CIELO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///       
        /// Campos para entrada(CABEÇALHO) -  I_ZSDFV_FI_CIELO 
        ///  
        /// * BUKRS           - Empresa		
        /// * VBELN           - Nº documento de vendas e distribuição
        /// * PARCELAS        - Número de Parcelas
        /// * NSU             - NSU
        /// * COD_ADQUIRENTE  - Cód.Adquirente
        /// * COD_BANDEIRA    - Cód.Bandeira
        /// * DSC_BANDEIRA    - Denominação Bandeira
        /// * VLR_BRUTO_NSU   - Valor Bruto NSU
        /// 
        /// LEGENDA: 
        ///  * [BUKRS] - É um campo obrigatório e não pode é modificavel
        ///  * [VBELN] - É um campo obrigatório e pode ser modificado por um novo valor
        /// 
        ///  Exemplo:     POST / Body
        ///   
        ///     {
        ///       "I_ZSDFV_FI_CIELO": [
        ///         {
        ///           "MANDT": "550",
        ///           "BUKRS": "BM20",
        ///           "VBELN": "0004364257",
        ///           "PARCELAS": "099",
        ///           "NSU": "NSU1234567890",
        ///           "COD_ADQUIRENTE": "ADQUIRENTE",
        ///           "COD_BANDEIRA": "03",
        ///           "DSC_BANDEIRA": "American Express",
        ///           "VLR_BRUTO_NSU": "1250,32"
        ///         }
        ///       ]
        ///     }   
        /// </remarks>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpPut]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PutRFCCartaoCielo([FromBody] object jsonbody)
        {

            #region DOCUMETAÇÃO RFCS


            //ZSDFV_RFC_GET_CLIENTE
            //	I_CNPJ			C	I
            //	I_CPF			C	I
            //	I_KUNNR			C	I	*
            //	I_BUKRS			C	I	*
            //	I_VTWEG			C	I
            //	I_VKGRP			C	I
            //	I_SPART			C	I
            //	I_VKORG			C	I
            //	I_REGIO			C	I
            //	E_ZSDFV_CLIENTE		S	O

            //ZSDFV_RFC_PUT_CLIENTE	
            //	I_ZSDFV_CLIENTE	T	I
            //	E_RETURN		S	O
            //		- ID
            //		- MS

            //ZSDFV_RFC_UPD_CLIENTE	
            //	I_ZSDFV_CLIENTE		T	I 
            //	I_KUNNR			C	I
            //	E_RETURN		S	O
            //		- ID
            //		- MS
            #endregion

            #region SetUp
            JObject _JsonO;
            OBJReturn returnAPI;
            #endregion

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());
                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_PUT_CARTAO_CIELO.CartaoCieloPUT(_JsonO);

                try
                {
                    List<string> Lista = new();
                    var tipo = returnAPI.Table[1].Rows[0].ItemArray[0].ToString().Trim();
                    var ret = returnAPI.Table[1].Rows[0].ItemArray[1].ToString().Trim().TrimStart('0');
                    Lista.Add(ret);
                    return StatusCode(200, ListToJson(tipo, Lista));
                }
                catch
                {
                }

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    // return StatusCode(returnAPI.StCode, returnAPI.Message);
                    return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
                }

                if (returnAPI.ErrorMsg != null)
                {
                    // return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
                    return StatusCode(400, ListToJson(returnAPI.ErrorMsg));
                }

                //if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                //{
                //    return StatusCode(200, returnAPI.Table[0].Rows[0][0]);
                //}

                if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                {

                    RetornoCliente cl = new RetornoCliente { KUNNR = returnAPI.Table[0].Rows[0][0].ToString() };
                    return Ok(cl);
                }

                //string json2 = JsonConvert.SerializeObject(returnAPI.Table[1]);
                //return StatusCode(400, json2);
                return BadRequest(TableToJson(returnAPI.Table[1]));

            }
            catch (Exception e)
            {
                var msg = e.Message;
                return BadRequest("Erro no Json passado no body como parâmetro.");
                // return StatusCode(400, "Erro no Json passado no body como parâmetro.");
            }
            #endregion


        }
        #endregion

        public class RetornoCliente
        {
            public string KUNNR { get; set; }
        }
    }
}