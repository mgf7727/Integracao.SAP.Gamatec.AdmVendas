using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Net.Mime;
using static SAP.Helpers.ConvertStringToJson;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_550_PedidoRVTController : ControllerBase
    {
        #region PUT -- ZSDFV_RFC_PUT_RVT_ZREP --> CRIA PEDIDO DO TIPO ZREP (REPOSIÇÃO) NO SAP
        /// <summary>
        /// *** CRIA PEDIDO DO TIPO ZREP NO SAP ***
        /// </summary>
        /// <remarks>
        /// 
        ///  Descrição dos campos do JSON 
        ///  
        /// * VTWEG              - CanalDistribuicao
        /// * WERKS              - Centro
        /// * BUKRS              - Empresa
        /// * KUNNR              - Código Cliente
        /// * ZTERM              - Condição de pagamento
        /// * KUNNR_R            - Recebedor da mercadoria
        /// * SPART              - Setor de atividade
        /// * AUART              - Tipo de ordem
        /// * BSTDK              - Data do pedido do cliente
        /// * DATA_PEDIDO_CONV   - Data do pedido do cliente
        /// * VDATU              - Data remessa desejada
        /// * DATA_REMESS_CONV   - Data remessa desejada
        /// * TXT_TEXTO          - Texto cabeçalho nota fiscal
        /// * TXT_ID_NOTA        - Texto item nota fiscal
        /// * VKORG              - Organização de vendas
        /// * VKGRP              - Equipe de vendas
        /// * VKBUR              - Escritório de vendas
        /// * INCO1              - Incoterms 1
        /// * AUGRU              - Motivo da ordem
        /// * BSTNK              - Número do pedido do cliente
        /// * INCO2              - Incoterms parte 2
        /// * POSNR              - Item da ordem de vendas
        /// * MATNR              - código do material
        /// * EDATU              - Data desejada da remessa
        /// * DATA_REMESS_CONV   - Data desejada da remessa
        /// * WERKS              - Centro
        /// * KWMENG             - Quantidade
        /// * ZD07               - Desconto especial
        /// 
        /// 
        /// Segue abaixo os elementos do JSON que deverão ser enviados no endpoint
        /// 
        ///  Exemplo:
        ///     
        ///  PUT / Body
        /// 
        ///     {
        ///       "I_ZSDFV_PEDIDO": [
        ///         {
        ///           "VTWEG": "01",
        ///           "WERKS": "ET33",
        ///           "BUKRS_VF": "BM20",
        ///           "KUNNR": "19622",
        ///           "ZTERM": "E081",
        ///           "KUNNR_R": "19622",
        ///           "SPART": "01",
        ///           "AUART": "ZREP",
        ///           "BSTDK": "20230713",
        ///           "DATA_PEDIDO_CONV": "20230713",
        ///           "VDATU": "20230713",
        ///           "DATA_REMESS_CONV": "20230713",
        ///           "TXT_TEXTO": "PEDIDO 48272",
        ///           "TXT_ID_NOTA": "TXT ID NOTA",
        ///           "VKORG": "RELE",
        ///           "VKGRP": "032",
        ///           "VKBUR": "RJFE",
        ///           "INCO1": "R01",
        ///           "AUGRU": "012",
        ///           "BSTNK": "123456",
        ///           "INCO2": "São Paulo"
        ///         }
        ///       ],
        ///       "I_ZSDFV_ITEM_DO_PEDIDO": [
        ///         {
        ///           "POSNR": "000001",
        ///           "MATNR": "310042445",
        ///           "EDATU": "20230713",
        ///           "DATA_REMESS_CONV": "20230713",
        ///           "WERKS": "ET33",
        ///           "KWMENG": "2.000",
        ///           "ZD07": "1.000"
        ///         }
        ///       ]
        ///     }
        /// 
        /// </remarks>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>   

        [Route("CriarPedidoZREP")]
        [HttpPut]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PutCriarPedidoZREP([FromBody] object jsonbody) //MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO _JsonRecebidoPostAPI)
        {

            #region DOCUMETAÇÃO RFCS

            //ZSDFV_RFC_GET_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	E_ZSDFV_PEDIDO		S	O	
            //	E_ZSDFV_ITEM_DO_PEDIDO	S	O

            //ZSDFV_RFC_PUT_PEDIDO	
            //	I_ZSDFV_PEDIDO		T	I
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            // 	E_VBELN			C	O
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG

            //ZSDFV_RFC_UPD_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	I_POSNR			C	I
            //	I_ZSDFV_PEDIDO		T	I	
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            //	E_RETURN		S	O
            //		- ID
            //		- MSG

            //ZSDFV_RFC_DEL_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	I_POSNR			C	I
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG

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

            //ZSDFV_RFC_PUT_PEDIDO	
            //	I_ZSDFV_PEDIDO		T	I
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            // 	E_VBELN			C	O
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG
            #endregion

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());
                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_PUT_PEDIDO_ZREP.PedidoPUT(_JsonO);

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
                    //return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
                    return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
                }

                if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                {
                    RetornoPedido pd = new RetornoPedido { VBELN = returnAPI.Table[0].Rows[0][0].ToString() };
                    return Ok(pd);
                }

                //string json2 = JsonConvert.SerializeObject(returnAPI.Table[1]);
                //return StatusCode(400, json2);

                return BadRequest(TableToJson(returnAPI.Table[1]));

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

        #region PUT -- ZSDFV_RFC_PUT_RVT_ZCSN --> CRIA PEDIDO DO TIPO ZCSN (CRÉDITO) NO SAP
        /// <summary>
        /// *** CRIA PEDIDO DO TIPO ZCSN NO SAP ***
        /// </summary>
        /// <remarks>
        ///  Descrição dos campos do JSON 
        /// 
        /// * VBELN              - Número ordem de vendas - SAP
        /// * IHREZ              - Núemro ordem de vendas - Gamatec
        /// * VTWEG              - Canal de distribuição
        /// * WERKS              - Centro
        /// * BUKRS              - Empresa
        /// * KUNNR              - Cliente
        /// * ZTERM              - Condição de pagamento
        /// * KUNNR_R            - Recebedor da mercadoria
        /// * SPART              - Setor de atividade
        /// * AUART              - Tipo da ordem de vendas
        /// * BSTDK              - Data do pedido do cliente
        /// * DATA_CONV          - Data do pedido do cliente
        /// * INCO2              - Incoterms parte 2
        /// * BSTNK              - Número do pedido do cliente
        /// * TXT_TEXTO          - Texto cabeçalho nota fiscal
        /// * TXT_ID_NOTA        - Texto item da nota fiscal
        /// * VKORG              - Organização de vendas
        /// * VKGRP              - Equipe de vendas
        /// * VKBUR              - Escritório de vendas
        /// * INCO1              - Incoterms parte 1
        /// * AUGRU              - Motivo da ordem
        /// * FKDAT              - Data do faturamento
        /// * DATA_FATUR_CONV    - Data do faturamento
        /// * VBELN              - Número documento de vendas
        /// * POSNR              - Item da ordem de vendas
        /// * MATNR              - Material
        /// * WERKS              - Centro
        /// * ZMENG              - Quantidade
        /// * ZPR2               - Valor unitário
        ///       
        /// Segue abaixo os elementos do JSON que deverão ser enviados no endpoint
        /// 
        ///  Exemplo:
        ///     
        ///  PUT / Body
        ///  
        ///     {
        ///       "I_ZSDFV_PEDIDO": [
        ///         {
        ///           "VBELN" : "",
        ///           "IHREZ" : "",
        ///           "VTWEG" : "01",
        ///           "WERKS" : "ET33",
        ///           "BUKRS_VF" : "BM20",
        ///           "KUNNR" : "19622",
        ///           "ZTERM" : "E999",
        ///           "KUNNR_R" : "19622",
        ///           "SPART" : "01",
        ///           "AUART" : "ZCSN",
        ///           "BSTDK" : "20230712",
        ///           "DATA_PEDIDO_CONV" : "20230712",
        ///           "INCO2" : "SÃO PAULO",
        ///           "BSTNK" : "123456",
        ///           "TXT_TEXTO" : "TESTE TEXTO",
        ///           "TXT_ID_NOTA" : "TEXTO ID NOTA",
        ///           "VKORG" : "RELE",
        ///           "VKGRP" : "032",
        ///           "VKBUR" : "RJFE",
        ///           "INCO1" : "R01",
        ///           "AUGRU" : "012",
        ///           "FKDAT" : "12.07.2023",
        ///           "DATA_FATUR_CONV" : "20230712"
        ///         }
        ///       ],
        ///       "I_ZSDFV_ITEM_DO_PEDIDO": [
        ///         {          
        ///           "VBELN": "310042445",
        ///           "POSNR": "10",
        ///           "MATNR": "310042445",
        ///           "WERKS": "ET33",
        ///           "ZMENG": "1,000",
        ///           "ZPR2": "12,00"
        ///         },
        ///         {
        ///         "VBELN": "346105027",
        ///           "POSNR": "20",
        ///           "MATNR": "346105027",
        ///           "WERKS": "ET33",
        ///           "ZMENG": "1,000",
        ///           "ZPR2": "12,00"
        ///         }
        ///       ]
        ///     } 
        /// 
        /// </remarks>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [Route("CriarPedidoZCSN")]
        [HttpPut]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult CriarPedidoZCSN([FromBody] object jsonbody) //MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO _JsonRecebidoPostAPI)
        {

            #region DOCUMETAÇÃO RFCS

            //ZSDFV_RFC_GET_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	E_ZSDFV_PEDIDO		S	O	
            //	E_ZSDFV_ITEM_DO_PEDIDO	S	O

            //ZSDFV_RFC_PUT_PEDIDO	
            //	I_ZSDFV_PEDIDO		T	I
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            // 	E_VBELN			C	O
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG

            //ZSDFV_RFC_UPD_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	I_POSNR			C	I
            //	I_ZSDFV_PEDIDO		T	I	
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            //	E_RETURN		S	O
            //		- ID
            //		- MSG

            //ZSDFV_RFC_DEL_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	I_POSNR			C	I
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG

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

            //ZSDFV_RFC_PUT_PEDIDO	
            //	I_ZSDFV_PEDIDO		T	I
            //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
            // 	E_VBELN			C	O
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG
            #endregion

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());
                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_PUT_PEDIDO_ZCSN.PedidoPUT(_JsonO);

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
                    //return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
                    return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
                }

                if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                {
                    RetornoPedido pd = new RetornoPedido { VBELN = returnAPI.Table[0].Rows[0][0].ToString() };
                    return Ok(pd);
                }

                //string json2 = JsonConvert.SerializeObject(returnAPI.Table[1]);
                //return StatusCode(400, json2);

                return BadRequest(TableToJson(returnAPI.Table[1]));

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

        public class RetornoPedido
        {
            public string VBELN { get; set; }
        }

        public class RetornoPedidoEliminacao
        {
            public string statuscode { get; set; }
            public string Mensage { get; set; }
        }
    }
}