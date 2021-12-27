using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mime;
using static SAP.Helpers.ConvertStringToJson;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Roles = "Administrator,System")]
    public class RFC_520_AtualizaControleDeCreditoController : ControllerBase
    {
        #region GET -- ZSDFV_RFC_GET_PEDIDO --> LÊ PEDIDO DO SAP
        /// <summary>
        /// *** CONSULTA CONTROLE DE CRÉDITO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados      
        ///
        /// Parâmetro obrigatórios para consulta.
        /// 
        /// * I_KUNNR	                    - Nº cliente
        /// * I_KKBER	                    - Área de controle de créditos
        /// 
        /// Estrutura do Arquivo(PEDIDO CABEÇALHO) - E_ZSDFV_CONTR_CREDITO
        /// 
        /// * KUNNR	                    - Nº cliente
        /// * KKBER	                    - Área de controle de créditos
        /// * KLIMK	                    - Limite de crédito do cliente
        /// * KNKLI	                    - Conta de crédito
        /// * CTLPC	                    - Classe de risco
        /// * SBGRP	                    - Grp.responsáveis
        /// * GRUPP	                    - Grp.créd.cliente
        /// * KDGRP	                    - Grupo de clientes
        /// * DTREV	                    - Últ.verif.int.
        /// * NXTRV	                    - Verif.seguinte
        /// * REVDB	                    - Últ.verificação ext
        /// * DBMON	                    - Data Monitorização
        /// * CRBLB	                    - Bloqueado
        /// * SBDAT	                    - Data de apresentação
        /// * KRAUS	                    - Nº informação
        /// * DBPAY	                    - Indicador pgto
        /// * DBRTG	                    - Classificação
        /// * DBEKR	                    - Lim.créd.recom
        /// * DBWAE	                    - Moeda Lim.créd.recom
        /// 
        /// </remarks>
        /// <param name="I_KUNNR">Nº cliente Ex.: 0005000011</param> 
        /// <param name="I_KKBER">Área de controle de créditos Ex.: CC02</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpGet("{I_KUNNR}, {I_KKBER}")]
        //[HttpGet]
        public IActionResult GetRFCCliente(string I_KUNNR, string I_KKBER) //, MODEL_ZSDFV_RFC_GET_PEDIDO _JsonRecebidoPostAPI)
        {
            try
            {
                #region Parametes validate
                if ((string.IsNullOrWhiteSpace(I_KUNNR)) && (string.IsNullOrWhiteSpace(I_KKBER)))
                {
                    return BadRequest();
                }
                #endregion

                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                #region CÓDIGO DO CLIENTE 
                if (!string.IsNullOrWhiteSpace(I_KUNNR))
                {
                    Parametro_Campos_Obrigatorios.Add($"I_KUNNR,{I_KUNNR.PadLeft(10, '0')}");
                    //  Parametro_Campos_Obrigatorios.Add($"I_VKORG,{_JsonRecebidoPostAPI.VKORG}");
                }
                #endregion

                #region CÓDIGO DE CONTROLE DE CRÉDITO
                if (!string.IsNullOrWhiteSpace(I_KKBER))
                {
                    Parametro_Campos_Obrigatorios.Add($"I_KKBER,{I_KKBER}");
                }
                #endregion

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                //Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   ");
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CONTR_CREDITO", "E_ZSDFV_CONTR_CREDITO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                DataSet dtMasterDateils = new DataSet();
                dtMasterDateils.Tables.Add(returnAPI.Table[0]); 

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

        #region UPD -- ZSDFV_RFC_UPD_CONTR_CREDITO  --> MODIFICA CONTROLE DE CRÉDITO NO SAP
        /// <summary>
        /// *** MODIFICA CONTROLE DE CRÉDITO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// * I_KUNNR	                    - Nº cliente
        /// * I_KKBER	                    - Área de controle de créditos
        /// * I_KLIMK	                    - Limite de crédito do cliente
        /// * I_KNKLI	                    - Conta de crédito
        /// * I_CTLPC	                    - Classe de risco
        /// * I_SBGRP	                    - Grp.responsáveis
        /// * I_GRUPP	                    - Grp.créd.cliente
        /// * I_KDGRP	                    - Grupo de clientes
        /// * I_DTREV	                    - Últ.verif.int.
        /// * I_NXTRV	                    - Verif.seguinte
        /// * I_REVDB	                    - Últ.verificação ext
        /// * I_DBMON	                    - Data Monitorização
        /// * I_CRBLB	                    - Bloqueado
        /// * I_SBDAT	                    - Data de apresentação
        /// * I_KRAUS	                    - Nº informação
        /// * I_DBPAY	                    - Indicador pgto
        /// * I_DBRTG	                    - Classificação
        /// * I_DBEKR	                    - Lim.créd.recom
        /// * I_DBWAE	                    - Moeda Lim.créd.recom
        ///       
        /// Retorno   -  ET_MESSAGE
        /// 
        /// * CLIENTE
        /// * MSGTY
        /// * MSGNO
        /// * MSGTX
        /// 
        ///  Exemplo:
        ///
        ///  POST / Body 
        ///  
        ///     {
        ///       "I_ZSDFV_CONTR_CREDITO": [
        ///         {
        ///           "KUNNR": "0005000011",
        ///           "KKBER": "CC02",
        ///           "KLIMK": 60000.00,
        ///           "KNKLI": "0005000011",
        ///           "CTLPC": "002",
        ///           "SBGRP": "C01",
        ///           "GRUPP": "GOFE",
        ///           "KDGRP": "GRP_XXX",
        ///           "DTREV": "23.12.2022",
        ///           "NXTRV": "24.12.2022",
        ///           "REVDB": "20.12.2022",
        ///           "DBMON": "21.12.2022",
        ///           "CRBLB": "",
        ///           "SBDAT": "22.12.2022",
        ///           "KRAUS": "INFO22 N",
        ///           "DBPAY": "500",
        ///           "DBRTG": "4002",
        ///           "DBEKR": 100000.00,
        ///           "DBWAE": "BRL"
        ///         }
        ///       ]
        ///     }
        ///   
        /// </remarks>
        /// <param name="I_VBELN">Número documento de vendas Eternit Ex.: 5000030</param> 
        /// <param name="I_KKBER">Área de controle de crédito Ex.: CC02</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        /// 
        [HttpPost("{I_VBELN},{I_KKBER}")]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PostRFCCliente([FromBody] object jsonbody, string I_VBELN, string I_KKBER)
        {
            #region SetUp
            JObject _JsonO;
            OBJReturn returnAPI;
            #endregion

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());

                #region Checagem dos parâmetros
                if (string.IsNullOrWhiteSpace(I_VBELN)) { return BadRequest(StringToJson("E", "É necessário enviar na URL o parâmentro VBELN. Obrigatório!")); }
                if (string.IsNullOrWhiteSpace(I_KKBER)) { return BadRequest(StringToJson("E", "É necessário enviar na URL o parâmentro VBELN. Obrigatório!")); }
                //  if (string.IsNullOrWhiteSpace(_JsonO.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString())) return BadRequest(StringToJson("E", "Propriedade VBELN no Json passado no payload é obrigatório."));
                //   if (I_VBELN != _JsonO.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString()) return BadRequest(StringToJson("E", "Parâmetro I_VBELN enviado na URL é diferente da propriedade VBELN enviada no Json payload."));
                if ((_JsonO == null) || (_JsonO.Count == 0)) return BadRequest(StringToJson("E", "Json enviado no payload não pode estar vazio ou nulo."));
                #endregion

                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_UPD_CONTR_CREDITO.ControleDeCreditoPOST(_JsonO);                                                   

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, StringToJson("A", returnAPI.Message));
                    // return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                if (returnAPI.ErrorMsg != null)
                {
                    //  return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
                    return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
                }

                //if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                //{
                //    return StatusCode(200, $"Número da ordem de vendas criada no SAP {returnAPI.Table[0].Rows[0][0]}");
                //}

                //string json2 = JsonConvert.SerializeObject(returnAPI.Table[0]);
                //return StatusCode(400, json2);

                return BadRequest(TableToJson(returnAPI.Table[0]));
            }
            catch (Exception e)
            {
                var msg = e.Message;
                //  return StatusCode(400, "Erro no Json passado no body como parâmetro.");
                return StatusCode(400, StringToJson("E", "Erro no Json passado no body como parâmetro."));
            }
            #endregion

        }
        #endregion

        //#region PUT -- ZSDFV_RFC_PUT_PEDIDO --> CRIA PEDIDO NO SAP
        ///// <summary>
        ///// *** CRIA PEDIDO NO SAP ***
        ///// </summary>
        ///// <remarks>
        ///// Detalhe da estrutura de dados
        /////
        ///// 
        /////  Exemplo:
        /////       
        ///// Campos para entrada(CABEÇALHO) - I_ZSDFV_PEDIDO
        ///// 
        ///// 
        ///// * IHREZ                     - Código do Pedido da Gamatec
        ///// * KUNNR                     - Código do Cliente
        ///// * WERKS                     - Centro
        ///// * AUART                     - Código do Tipo de Ordem
        ///// * VTWEG                     - Código do Canal de Distribuição
        ///// * VKORG                     - Organização de vendas
        ///// * SPART                     - Código do Setor de Atividade
        ///// * VDATU                     - Data de Remessa Desejada para o Pedido Ex.: YYYYMMDD
        ///// * INCO1                     - Incoterms parte 1
        ///// * INCO2                     - Nome da Cidade de Frete(campo aberto)
        ///// * ZTERM                     - Código da Condição de Pagamento
        ///// * AUGRU                     - Motivo da ordem(motivo da operação)
        ///// * AUTLF                     - Informa se é Fornecimento Completo(S/N)
        ///// * LIFSK                     - Bloqueio/Remessa do Cliente
        ///// * FAKSK                     - Bloqueio tipos de doc.faturamento - documento SD
        ///// * BSTNK                     - Número do Pedido do Cliente
        ///// * BSTDK                     - Data do Pedido do Cliente
        ///// * LEAD                      - Observação Lead
        ///// * TXT_TEXTO                 - Observação do Cabeçalho da Nota
        ///// * TXT_ID_NOTA               - Observação da Nota
        ///// * TXT_CARREGAMENTO          - Observação da Ordem de Carregamento
        ///// * VSBED		                - Condição de expedição
        ///// * KTEXT                     - Texto com informações da logistica  
        /////       
        ///// Campos para entrada (ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        ///// 
        ///// * POSNR                     - Item do documento de vendas
        ///// * MATNR                     - Código do Produto (Material)
        ///// * WERKS                     - Centro
        ///// * LGORT                     - Deposito
        ///// * EDATU                     - Data de Remessa Desejada para o Item Ex.: YYYYMMDD
        ///// * KWMENG                    - Quantidade de Venda
        ///// * YPPO                      - Valor Unitário do Produto
        ///// * TXT_VENDAS_MATERIAL       - Texto Item Venda Material
        ///// * TXT_NOTA_ITEM             - Texto Item Nota
        ///// * TXT_REMESSA               - Texto Item Remessa
        ///// * TXT_PEDIDO                - Texto Item Pedido
        ///// * TXT_PRODUCAO              - Texto Item Produção
        ///// * TXT_ITEM_NOTA_FISCAL      - Texto Item Nota Fiscal
        ///// * ACAO                      - I-Inclusão
        ///// 
        /////  Exemplo:
        /////
        /////     
        /////  PUT / Body
        /////  
        /////     {
        /////       "I_ZSDFV_PEDIDO": [
        /////         {
        /////           "IHREZ": "123456", 
        /////           "KUNNR": "0000034212", 
        /////           "WERKS": "ET36", 
        /////           "AUART": "ZORB", 
        /////           "VTWEG": "01",
        /////           "INCO1": "CIF",
        /////           "INCO2": "REALENGO",
        /////           "ZTERM": "181",
        /////           "SPART": "01",
        /////           "VDATU": "20191016",
        /////           "AUGRU": "",
        /////           "AUTLF": "",
        /////           "LIFSK": "",
        /////           "FAKSK": "",
        /////           "BSTNK": "48272",
        /////           "BSTDK": "20191016",
        /////           "LEAD": "1234567890", 
        /////           "TXT_TEXTO": "PEDIDO 48272",
        /////           "TXT_ID_NOTA": "",
        /////           "TXT_CARREGAMENTO": "",
        /////           "VKORG": "RELE",
        /////           "VSBED": "",
        /////           "KTEXT": ""
        /////         }
        /////       ],
        /////       "I_ZSDFV_ITEM_DO_PEDIDO": [
        /////         {          
        /////           "POSNR": "000010",
        /////           "MATNR": "000000000325110084",
        /////           "WERKS": "ET36",
        /////           "LGORT": "ACAB",
        /////           "EDATU": "20191016",
        /////           "KWMENG": "3,000",
        /////           "YPPO": "28,55",
        /////           "TXT_VENDAS_MATERIAL": "",
        /////           "TXT_NOTA_ITEM": "",
        /////           "TXT_REMESSA": "",
        /////           "TXT_PEDIDO": "",
        /////           "TXT_PRODUCAO": "",
        /////           "TXT_ITEM_NOTA_FISCAL": "",
        /////           "LPRIO": "01",
        /////           "ABGRU": "",
        /////           "LIFSP": "",
        /////           "ACAO": "I"
        /////         },
        /////         { 
        /////           "POSNR": "000020",
        /////           "MATNR": "000000000310042445",
        /////           "WERKS": "ET36",
        /////           "EDATU": "20191016",
        /////           "KWMENG": "2,000",
        /////           "YPPO": "21,35",
        /////           "TXT_VENDAS_MATERIAL": "",
        /////           "TXT_NOTA_ITEM": "",
        /////           "TXT_REMESSA": "",
        /////           "TXT_PEDIDO": "",
        /////           "TXT_PRODUCAO": "",
        /////           "TXT_ITEM_NOTA_FISCAL": "",
        /////           "LPRIO": "01",
        /////           "ABGRU": "",
        /////           "LIFSP": "",
        /////           "ACAO": "I"
        /////         }
        /////       ]
        /////     } 
        ///// </remarks>
        ///// <returns>A string status</returns>
        ///// <response code="200">Success</response>
        ///// <response code="400">Data not valid</response>
        ///// <response code="401">Unauthorized</response>
        ///// <response code="403">Prohibited</response>
        ///// <response code="500">Internal Server Error</response>       
        //[HttpPut]
        //[Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        //public IActionResult PutRFCCliente([FromBody] object jsonbody) //MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO _JsonRecebidoPostAPI)
        //{

        //    #region DOCUMETAÇÃO RFCS

        //    //ZSDFV_RFC_GET_PEDIDO
        //    //	I_VBELN			C	I	*
        //    //	I_IHREZ			C	I
        //    //	E_ZSDFV_PEDIDO		S	O	
        //    //	E_ZSDFV_ITEM_DO_PEDIDO	S	O

        //    //ZSDFV_RFC_PUT_PEDIDO	
        //    //	I_ZSDFV_PEDIDO		T	I
        //    //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
        //    // 	E_VBELN			C	O
        //    // 	E_RETURN		S	O
        //    //		- ID
        //    //		- MSG

        //    //ZSDFV_RFC_UPD_PEDIDO
        //    //	I_VBELN			C	I	*
        //    //	I_IHREZ			C	I
        //    //	I_POSNR			C	I
        //    //	I_ZSDFV_PEDIDO		T	I	
        //    //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
        //    //	E_RETURN		S	O
        //    //		- ID
        //    //		- MSG

        //    //ZSDFV_RFC_DEL_PEDIDO
        //    //	I_VBELN			C	I	*
        //    //	I_IHREZ			C	I
        //    //	I_POSNR			C	I
        //    // 	E_RETURN		S	O
        //    //		- ID
        //    //		- MSG

        //    //ZSDFV_RFC_GET_CLIENTE
        //    //	I_CNPJ			C	I
        //    //	I_CPF			C	I
        //    //	I_KUNNR			C	I	*
        //    //	I_BUKRS			C	I	*
        //    //	I_VTWEG			C	I
        //    //	I_VKGRP			C	I
        //    //	I_SPART			C	I
        //    //	I_VKORG			C	I
        //    //	I_REGIO			C	I
        //    //	E_ZSDFV_CLIENTE		S	O

        //    //ZSDFV_RFC_PUT_CLIENTE	
        //    //	I_ZSDFV_CLIENTE	T	I
        //    //	E_RETURN		S	O
        //    //		- ID
        //    //		- MS

        //    //ZSDFV_RFC_UPD_CLIENTE	
        //    //	I_ZSDFV_CLIENTE		T	I 
        //    //	I_KUNNR			C	I
        //    //	E_RETURN		S	O
        //    //		- ID
        //    //		- MS
        //    #endregion

        //    #region SetUp
        //    JObject _JsonO;
        //    OBJReturn returnAPI;

        //    //ZSDFV_RFC_PUT_PEDIDO	
        //    //	I_ZSDFV_PEDIDO		T	I
        //    //	I_ZSDFV_ITEM_DO_PEDIDO	S	I
        //    // 	E_VBELN			C	O
        //    // 	E_RETURN		S	O
        //    //		- ID
        //    //		- MSG
        //    #endregion

        //    #region Parametes validate   
        //    try
        //    {
        //        _JsonO = JObject.Parse(jsonbody.ToString());
        //        returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_PUT_PEDIDO.PedidoPUT(_JsonO);

        //        if (returnAPI == null)
        //        {
        //            return NotFound();
        //        }

        //        if (returnAPI.Message != null)
        //        {
        //            // return StatusCode(returnAPI.StCode, returnAPI.Message);
        //            return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
        //        }

        //        if (returnAPI.ErrorMsg != null)
        //        {
        //            //return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
        //            return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
        //        }

        //        if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
        //        {
        //            RetornoPedido pd = new RetornoPedido { VBELN = returnAPI.Table[0].Rows[0][0].ToString() };
        //            return Ok(pd);
        //        }

        //        //string json2 = JsonConvert.SerializeObject(returnAPI.Table[1]);
        //        //return StatusCode(400, json2);

        //        return BadRequest(TableToJson(returnAPI.Table[1]));

        //    }
        //    catch (Exception e)
        //    {
        //        var msg = e.Message;
        //        //return StatusCode(400, "Erro no Json passado no body como parâmetro.");
        //        return StatusCode(400, StringToJson("E", "Erro no Json passado no body como parâmetro."));
        //    }
        //    #endregion

        //}
        //#endregion

        //#region DELETE -- ZSDFV_RFC_DEL_PEDIDO --> APAGA PEDIDO NO SAP
        ///// <summary>
        ///// *** ELIMINA ITEM OU TODO O PEDIDO NO SAP ***
        ///// </summary>
        ///// <remarks>
        ///// Detalhe da estrutura de dados
        ///// 
        ///// * VBELN   - Documento de vendas  
        ///// * POSNR   - Numero do item do pedido        
        ///// 
        /////  Exemplo:
        /////
        /////  DELETE / Body
        /////  
        /////     {
        /////         "VBELN": "3797438",		
        /////         "POSNR": "000010"
        /////     } 
        ///// </remarks>
        ///// <param name="I_VBELN">Número documento de vendas Ex.: 3797438</param> 
        ///// <returns>A string status</returns>
        ///// <response code="200">Success</response>
        ///// <response code="400">Data not valid</response>
        ///// <response code="401">Unauthorized</response>
        ///// <response code="403">Prohibited</response>
        ///// <response code="500">Internal Server Error</response>       
        //[HttpDelete("{I_VBELN}")]
        //[Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        //public IActionResult DeleteRFCCliente([FromBody] object jsonbody, string I_VBELN)
        //{

        //    #region DOCUMETAÇÃO RFCS            
        //    //ZSDFV_RFC_DEL_PEDIDO
        //    //	I_VBELN			C	I	*
        //    //	I_IHREZ			C	I
        //    //	I_POSNR			C	I
        //    // 	E_RETURN		S	O
        //    //		- ID
        //    //		- MSG          
        //    #endregion

        //    JObject _JsonO;
        //    OBJReturn returnAPI;

        //    #region Parametes validate   
        //    try
        //    {
        //        _JsonO = JObject.Parse(jsonbody.ToString());

        //        #region Checagem dos parâmetros
        //        if (string.IsNullOrWhiteSpace(I_VBELN)) { return BadRequest(StringToJson("E", "É necessário enviar na URL o parâmentro VBELN.Obrigatório!")); }
        //        if (string.IsNullOrWhiteSpace(_JsonO["VBELN"].ToString())) return BadRequest(StringToJson("E", "Propriedade VBELN no Json passado no payload é obrigatório."));
        //        if (I_VBELN != (_JsonO["VBELN"].ToString())) return BadRequest(StringToJson("E", "Parâmetro I_VBELN enviado na URL é diferente da propriedade VBELN enviada no Json payload."));
        //        if ((_JsonO == null) || (_JsonO.Count == 0)) return BadRequest(StringToJson("E", "Json enviado no payload não pode estar vazio ou nulo."));
        //        #endregion

        //        returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_DEL_PEDIDO.PedidoDELETE(_JsonO);

        //        if (returnAPI == null)
        //        {
        //            return NotFound();
        //        }

        //        if (returnAPI.Message != null)
        //        {
        //            return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
        //            //  return StatusCode(returnAPI.StCode, returnAPI.Message);
        //        }

        //        if (returnAPI.ErrorMsg != null)
        //        {
        //            return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
        //            // return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
        //        }

        //        if (returnAPI.Table[0].Rows[0][0].ToString().ToUpper() == "E")
        //        {
        //            // _JsonO["POSNR"].ToString().Trim().PadLeft(6, '0') 
        //            //RetornoPedidoEliminacao pd = new RetornoPedidoEliminacao { statuscode = "400", Mensage = returnAPI.Table[0].Rows[0][1].ToString() };
        //            //return BadRequest(pd);

        //            return BadRequest(StringToJson("E", returnAPI.Table[0].Rows[0][1].ToString()));
        //        }
        //        else
        //        {
        //            ////_JsonO["POSNR"].ToString().Trim().PadLeft(6, '0')
        //            //RetornoPedidoEliminacao pd = new RetornoPedidoEliminacao { statuscode = "200", Mensage = returnAPI.Table[0].Rows[0][1].ToString() };
        //            //return Ok(pd);

        //            return Ok(StringToJson("I", returnAPI.Table[0].Rows[0][1].ToString()));
        //        }
        //        //if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
        //        //{
        //        //    return StatusCode(200, $"Número da ordem de vendas criada no SAP {returnAPI.Table[0].Rows[0][0]}");
        //        //}

        //        //string json2 = JsonConvert.SerializeObject(returnAPI.Table[0]);
        //        //return StatusCode(400, json2);

        //    }
        //    catch (Exception e)
        //    {
        //        var msg = e.Message;
        //        //return StatusCode(400, "Erro no Json passado no body como parâmetro.");
        //        return StatusCode(400, StringToJson("E", "Erro no Json passado no body como parâmetro."));
        //    }
        //    #endregion

        //}
        //#endregion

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