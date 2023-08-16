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
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_PEDIDO
        /// 
        /// 
        /// * IHREZ                     - Código do Pedido da Gamatec
        /// * KUNNR                     - Código do Cliente
        /// * WERKS                     - Centro
        /// * AUART                     - Código do Tipo de Ordem
        /// * VTWEG                     - Código do Canal de Distribuição
        /// * VKORG                     - Organização de vendas
        /// * SPART                     - Código do Setor de Atividade
        /// * VKGRP                     - Código da Equipe de vendas
        /// * VDATU                     - Data de Remessa Desejada para o Pedido Ex.: YYYYMMDD
        /// * INCO1                     - Incoterms parte 1
        /// * INCO2                     - Nome da Cidade de Frete(campo aberto)
        /// * ZTERM                     - Código da Condição de Pagamento
        /// * AUGRU                     - Motivo da ordem(motivo da operação)
        /// * AUTLF                     - Informa se é Fornecimento Completo(S/N)
        /// * LIFSK                     - Bloqueio/Remessa do Cliente
        /// * FAKSK                     - Bloqueio tipos de doc.faturamento - documento SD
        /// * BSTNK                     - Número do Pedido do Cliente
        /// * BSTDK                     - Data do Pedido do Cliente
        /// * LEAD                      - Observação Lead
        /// * TXT_TEXTO                 - Observação do Cabeçalho da Nota
        /// * TXT_ID_NOTA               - Observação da Nota
        /// * TXT_CARREGAMENTO          - Observação da Ordem de Carregamento
        /// * VSBED		                - Condição de expedição
        /// * KTEXT                     - Texto com informações da logistica  
        /// * ATUALIZ_REPR              - Atualiza representante no cadstro do cliente se = "X"  . Se o valor do campo VKGRP for diferente do informado no cadastro do cliente, preencher o campo ATUALIZ_REPR com X, caso contrário deixar em branco.
        /// * BUKRS_VF                  - Empresa
        /// * DATA_PEDIDO_CONV          - Data do pedido  
        /// * DATA_REMESS_CONV          - Data convertida do pedido
        /// * VKBUR                     - Escritorio de vendas
        /// * BSTNK                     - Número do Pedido do Cliente			
        /// * INCO2                     - Nome da Cidade de Frete (campo aberto)			
        /// 
        /// 
        /// Campos para entrada (ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        /// 
        /// * POSNR                     - Item do documento de vendas
        /// * MATNR                     - Código do Produto (Material)
        /// * WERKS                     - Centro
        /// * LGORT                     - Deposito
        /// * EDATU                     - Data de Remessa Desejada para o Item Ex.: YYYYMMDD
        /// * KWMENG                    - Quantidade de Venda
        /// * TXT_VENDAS_MATERIAL       - Texto Item Venda Material
        /// * TXT_NOTA_ITEM             - Texto Item Nota
        /// * TXT_REMESSA               - Texto Item Remessa
        /// * TXT_PEDIDO                - Texto Item Pedido
        /// * TXT_PRODUCAO              - Texto Item Produção
        /// * TXT_ITEM_NOTA_FISCAL      - Texto Item Nota Fiscal
        /// * ACAO                      - I-Inclusão
        /// 
        ///  Exemplo:
        ///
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
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_PEDIDO
        /// 
        /// 
        /// * IHREZ                     - Código do Pedido da Gamatec
        /// BUKRS_VF - Empresa
        /// KUNNR_R - Código do Cliente
        /// 
        /// 
        /// 
        /// * KUNNR                     - Código do Cliente
        /// * WERKS                     - Centro
        /// * AUART                     - Código do Tipo de Ordem
        /// * VTWEG                     - Código do Canal de Distribuição
        /// * VKORG                     - Organização de vendas
        /// * SPART                     - Código do Setor de Atividade
        /// * VKGRP                     - Código da Equipe de vendas
        /// * VDATU                     - Data de Remessa Desejada para o Pedido Ex.: YYYYMMDD
        /// * INCO1                     - Incoterms parte 1
        /// * INCO2                     - Nome da Cidade de Frete(campo aberto)
        /// * ZTERM                     - Código da Condição de Pagamento
        /// * AUGRU                     - Motivo da ordem(motivo da operação)
        /// * AUTLF                     - Informa se é Fornecimento Completo(S/N)
        /// * LIFSK                     - Bloqueio/Remessa do Cliente
        /// * FAKSK                     - Bloqueio tipos de doc.faturamento - documento SD
        /// * BSTNK                     - Número do Pedido do Cliente
        /// * BSTDK                     - Data do Pedido do Cliente
        /// * DATA_PEDIDO_CONV          - Data do Pedido do Cliente
        /// 
        /// * LEAD                      - Observação Lead
        /// * TXT_TEXTO                 - Observação do Cabeçalho da Nota
        /// * TXT_ID_NOTA               - Observação da Nota
        /// * TXT_CARREGAMENTO          - Observação da Ordem de Carregamento
        /// * VSBED		                - Condição de expedição
        /// * KTEXT                     - Texto com informações da logistica  
        /// * ATUALIZ_REPR              - Atualiza representante no cadstro do cliente se = "X"  . Se o valor do campo VKGRP for diferente do informado no cadastro do cliente, preencher o campo ATUALIZ_REPR com X, caso contrário deixar em branco.
        ///       
        /// Campos para entrada (ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        /// 
        /// * POSNR                     - Item do documento de vendas
        /// * MATNR                     - Código do Produto (Material)
        /// * WERKS                     - Centro
        /// * LGORT                     - Deposito
        /// * EDATU                     - Data de Remessa Desejada para o Item Ex.: YYYYMMDD
        /// * KWMENG                    - Quantidade de Venda
        /// * YPPO                      - Valor Unitário do Produto
        /// * YPR0                      - Percentual Unitário do Lista Preço (Pricing)
        /// * YDRE                      - Percentual Unitário do Politica Região
        /// * YDCA                      - Percentual Unitário do Politica Canal
        /// * YDFP                      - Percentual Unitário do Politica Famil.Prod.
        /// * YDIM                      - Percentual Unitário do Politica Imposto
        /// * YDCP                      - Valor Unitário do Politica Campanha
        /// * YDNI                      - Percentual Valor Unitário do Politica Nivel
        /// * YDXP                      - Valor Unitário do Fator de expedição
        /// * YDNA                      - Valor Unitário do Politica Nivel
        /// * TXT_VENDAS_MATERIAL       - Texto Item Venda Material
        /// * TXT_NOTA_ITEM             - Texto Item Nota
        /// * TXT_REMESSA               - Texto Item Remessa
        /// * TXT_PEDIDO                - Texto Item Pedido
        /// * TXT_PRODUCAO              - Texto Item Produção
        /// * TXT_ITEM_NOTA_FISCAL      - Texto Item Nota Fiscal
        /// * ACAO                      - I-Inclusão
        /// 
        ///  Exemplo:
        ///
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