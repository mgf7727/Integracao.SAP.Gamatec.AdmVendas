using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Net.Mime;
using System.Security.Cryptography;
using static SAP.Helpers.ConvertStringToJson;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_500_PedidoController : ControllerBase
    {
        #region GET -- ZSDFV_RFC_GET_PEDIDO --> LÊ PEDIDO DO SAP
        /// <summary>
        /// *** CONSULTA PEDIDO EXISTENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados      
        ///
        /// Estrutura do Arquivo(PEDIDO CABEÇALHO) - I_ZSDFV_PEDIDO
        /// 
        /// * VBELN                     Documento de vendas
        /// * IHREZ                     Código do Pedido da Gamatec
        /// * VTWEG                     Código do Canal de Distribuição
        /// * WERKS                     Centro
        /// * BUKRS_VF                  Código do Centro de Expedição
        /// * KUNNR                     Código do Cliente
        /// * ZTERM                     Código da Condição de Pagamento
        /// * KUNNR_R                   Código do Cliente Recebedor da Mercadoria(se existir)
        /// * SPART                     Código do Setor de Atividade
        /// * AUART                     Código do Tipo de Ordem
        /// * BSTDK                     Data do Pedido do Cliente
        /// * DATA_PEDIDO_CONV          Data do Pedido do Cliente Convertida para DD.MM.AAAA
        /// * VDATU                     Data de Remessa Desejada para o Pedido
        /// * DATA_REMESS_CONV          Data de Remessa Desejada para o Pedido Convertida para DD.MM.AAAA
        /// * AUTLF                     Informa se é Fornecimento Completo (S/N)
        /// * INCO2                     Nome da Cidade de Frete(campo aberto)
        /// * BSTNK / BSTKD             Número do Pedido do Cliente
        /// * TXT_TEXTO                 Observação do Cabeçalho da Nota
        /// * LEAD                      Observação Lead
        /// * TXT_ID_NOTA               Observação da Nota
        /// * TXT_CARREGAMENTO          Observação da Ordem de Carregamento
        /// * VKORG                     Organização de vendas
        /// * VKGRP                     Equipe de vendas
        /// * VKBUR                     Escritório de vendas
        /// * INCO1                     Incoterms parte 1
        /// * AUGRU                     Motivo da ordem(motivo da operação)
        /// * VSBED                     Condição de expedição
        /// * GBSTK                     Status global-processamento do documento Vendas + Distrib.
        /// * DESC_GBSTK                Descrição Status do Pedido
        /// * ABSTK                     Status global de recusa de todos os itens de documento VD
        /// * DESC_ABSTK                Descrição Status de Recusa do Pedido
        /// * SPSTG                     Status geral de bloqueio
        /// * DESC_SPSTG                Descrição Status Geral de bloqueio
        /// * LFSTK                     Status de remessa
        /// * DESC_LFSTK                Descrição Status de remessa
        /// * LFGSK                     Status global de remessa de todos os itens
        /// * DESC_LFGSK                Descrição Status global de remessa de todos os itens
        /// * CMGST                     Status global das verificações de crédito
        /// * DESC_CMGST                Descrição Informa se Possui Bloqueio por Crédito
        /// * LIFSK                     Bloqueio/Remessa do Cliente
        /// * DESC_LIFSK                Descrição Bloqueio de Remessa
        /// * FAKSK                     Bloqueio tipos de doc.faturamento - documento SD
        /// * DESC_FAKSK                Descrição Bloqueio de Faturamento
        /// * VSBED		                Condição de expedição		
        /// * DESC_VSBED                Denominação Condição de expedição  
        /// * KTEXT                     Texto com informações da logistica  
        /// 
        /// Estrutura do Arquivo(PEDIDO ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        /// 
        /// * VBELN                     Documento de vendas
        /// * POSNR                     Item do documento de vendas
        /// * MATNR                     Código do Produto(Material)
        /// * EDATU                     Data de Remessa Desejada para o Item
        /// * DATA_REMESS_CONV          Data de Remessa Desejada para o Item Convertida para DD.MM.AAAA
        /// * WERKS                     Centro
        /// * LGORT                     Deposito
        /// * KWMENG                    Quantidade de Venda
        /// * YPPO                      Valor Unitário do Produto
        /// * YPPO                      Valor Unitário do Produto
        /// * YPR0                      Percentual Unitário do Lista Preço (Pricing) obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDRE                      Percentual Unitário do Politica Região       obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDCA                      Percentual Unitário do Politica Canal        obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDFP                      Percentual Unitário do Politica Famil.Prod.  obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDIM                      Percentual Unitário do Politica Imposto      obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDCP                      Valor Unitário do Politica Campanha          obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDNI                      Percentual Valor Unitário do Politica Nivel  obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDXP                      Valor Unitário do Fator de expedição         obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDNA                      Valor Unitário do Politica Nivel             obs.: caso não seja passado o valor será considerado "0" Zero
        /// * TXT_VENDAS_MATERIAL       Texto Item Venda Material
        /// * TXT_NOTA_ITEM             Texto Item Nota
        /// * TXT_REMESSA               Texto Item Remessa
        /// * TXT_PEDIDO                Texto Item Pedido
        /// * TXT_PRODUCAO              Texto Item Produção
        /// * TXT_ITEM_NOTA_FISCAL      Texto Item Nota Fiscal
        /// * LPRIO                     Prioridade de remessa
        /// * LFSTA                     Status de Remessa
        /// * DESC_LFSTA                Descrição Status de Remessa
        /// * LIFSP                     Bloqueio de remessa divisão
        /// * DESC_LIFSP                Descrição Bloqueio de remessa divisão
        /// * ABGRU                     Motivo de recusa p/cotações e ordens
        /// * DESC_ABGRU                Descrição Motivo de recusa p/cotações e ordens
        /// * NTGEW		                Peso Liquido		
        /// * BRGEW                     Peso Bruto
        /// * GEWEI                     Unidade de Peso
        /// * VALOR_LIQUIDO             Condition que esta lendo na price YPNF
        /// * PERC_COMISSAO             Percentual Comissão
        /// * VALOR_COMISSAO            Valor comissão
        /// * LGORT                     Deposito
        /// * ACAO                      I-Inclusão / U-Modificação / D-Exclusão
        /// </remarks>
        /// <param name="I_VBELN">Número documento de vendas Eternit Ex.: 3797438</param> 
        /// <param name="I_IHREZ">Número documento de vendas Gamatec Ex.: _4ri7HKoU3xM</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        //[HttpGet("{I_VBELN}")]
        [HttpGet]
        public IActionResult GetRFCCliente(string? I_VBELN, string? I_IHREZ) //, MODEL_ZSDFV_RFC_GET_PEDIDO _JsonRecebidoPostAPI)
        {
            try
            {

                #region Parametes validate
                if ((string.IsNullOrWhiteSpace(I_VBELN)) && (string.IsNullOrWhiteSpace(I_IHREZ)))
                {
                    return BadRequest();
                }
                #endregion

                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                #region CÓDIGO DO PEDIDO ETERNIT
                if (!string.IsNullOrWhiteSpace(I_VBELN))
                {
                    Parametro_Campos_Obrigatorios.Add($"I_VBELN,{I_VBELN.PadLeft(10, '0')}");
                    //  Parametro_Campos_Obrigatorios.Add($"I_VKORG,{_JsonRecebidoPostAPI.VKORG}");
                }
                #endregion

                #region CÓDIGO DO PEDIDO GAMATEC
                if (!string.IsNullOrWhiteSpace(I_IHREZ))
                {
                    Parametro_Campos_Obrigatorios.Add($"I_IHREZ,{I_IHREZ}");
                }
                #endregion

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                //Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   ");
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_PEDIDO", "E_ZSDFV_PEDIDO,E_ZSDFV_ITEM_DO_PEDIDO", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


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
                dtMasterDateils.Tables.Add(returnAPI.Table[1]); // Tabela Details
                dtMasterDateils.Tables[0].TableName = "I_ZSDFV_PEDIDO";
                dtMasterDateils.Tables[1].TableName = "I_ZSDFV_ITEM_DO_PEDIDO";
                dtMasterDateils.Relations.Add("r1",
                                    dtMasterDateils.Tables["I_ZSDFV_PEDIDO"].Columns["VBELN"],
                                    dtMasterDateils.Tables["I_ZSDFV_ITEM_DO_PEDIDO"].Columns["VBELN"], false);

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

        #region POST -- ZSDFV_RFC_UPD_PEDIDO --> MODIFICA PEDIDO NO SAP
        /// <summary>
        /// *** MODIFICAR PEDIDO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_PEDIDO
        /// 
        /// * VBELN                     - Documento de vendas
        /// * VTWEG                     - Código do Canal de Distribuição
        /// * INCO1                     - Incoterms parte 1
        /// * INCO2                     - Nome da Cidade de Frete(campo aberto)
        /// * ZTERM                     - Código da Condição de Pagamento
        /// * VDATU                     - Data de Remessa Desejada para o Pedido Ex.: YYYYMMDD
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
        ///       
        /// Campos para entrada (ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        /// 
        /// * VBELN                     - Documento de vendas         
        /// * POSNR                     - Item do documento de vendas
        /// * MATNR                     - Código do Produto (Material)
        /// * WERKS                     - Centro
        /// * LGORT                     - Deposito
        /// * EDATU                     - Data de Remessa Desejada para o Item Ex.: YYYYMMDD
        /// * KWMENG                    - Quantidade de Venda
        /// * YPPO                      - Valor Unitário do Produto
        /// * YPR0                      - Percentual Unitário do Lista Preço (Pricing) obs.: caso não seja passado o valor será considerado "0" Zero 
        /// * YDRE                      - Percentual Unitário do Politica Região       obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDCA                      - Percentual Unitário do Politica Canal        obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDFP                      - Percentual Unitário do Politica Famil.Prod.  obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDIM                      - Percentual Unitário do Politica Imposto      obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDCP                      - Valor Unitário do Politica Campanha          obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDNI                      - Percentual Valor Unitário do Politica Nivel  obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDXP                      - Valor Unitário do Fator de expedição         obs.: caso não seja passado o valor será considerado "0" Zero
        /// * YDNA                      - Valor Unitário do Politica Nivel             obs.: caso não seja passado o valor será considerado "0" Zero
        /// * TXT_VENDAS_MATERIAL       - Texto Item Venda Material
        /// * TXT_NOTA_ITEM             - Texto Item Nota
        /// * TXT_REMESSA               - Texto Item Remessa
        /// * TXT_PEDIDO                - Texto Item Pedido
        /// * TXT_PRODUCAO              - Texto Item Produção
        /// * TXT_ITEM_NOTA_FISCAL      - Texto Item Nota Fiscal
        /// * LPRIO                     - Prioridade de remessa
        /// * ABGRU                     - Motivo de recusa p/cotações e ordens
        /// * LIFSP                     - Bloqueio de remessa divisão
        /// * ACAO                      - I-Inclusão / U-Modificação 
        /// 
        ///  Exemplo:
        ///
        ///  POST / Body 
        ///  
        ///     {
        ///       "I_ZSDFV_PEDIDO": [
        ///         {
        ///           "VBELN": "3797438", 
        ///           "VTWEG": "01",
        ///           "INCO1": "CIF",
        ///           "INCO2": "REALENGO",
        ///           "ZTERM": "181",
        ///           "SPART": "01",
        ///           "VDATU": "20191016",
        ///           "AUGRU": "",
        ///           "AUTLF": "",
        ///           "LIFSK": "",
        ///           "FAKSK": "",
        ///           "BSTNK": "48272",
        ///           "BSTDK": "20191016",
        ///           "LEAD": "1234567890", 
        ///           "TXT_TEXTO": "PEDIDO 48272",
        ///           "TXT_ID_NOTA": "",
        ///           "TXT_CARREGAMENTO": "",
        ///           "VKORG": "RELE",
        ///           "VSBED": "",	
        ///           "KTEXT": "",	
        ///           "ATUALIZ_REPR": ""	
        ///         }
        ///       ],
        ///       "I_ZSDFV_ITEM_DO_PEDIDO": [
        ///         {          
        ///           "POSNR": "000010",
        ///           "MATNR": "000000000325110084",
        ///           "WERKS": "ET36",
        ///           "EDATU": "20191016",
        ///           "KWMENG": "3,000",
        ///           "YPPO": "28,45",
        ///           "YPR0": "28,45",
        ///           "YDRE": "28,45",
        ///           "YDCA": "28,45",
        ///           "YDFP": "28,45",
        ///           "YDIM": "28,45",
        ///           "YDCP": "28,45",
        ///           "YDNI": "28,45",
        ///           "YDXP": "28,45",
        ///           "YPPO": "28,45",
        ///           "TXT_VENDAS_MATERIAL": "",
        ///           "TXT_NOTA_ITEM": "",
        ///           "TXT_REMESSA": "",
        ///           "TXT_PEDIDO": "",
        ///           "TXT_PRODUCAO": "",
        ///           "TXT_ITEM_NOTA_FISCAL": "",
        ///           "LPRIO": "01",
        ///           "ABGRU": "",
        ///           "LIFSP": "",
        ///           "ACAO": "U"
        ///         },
        ///         { 
        ///           "POSNR": "000030",
        ///           "MATNR": "000000000310042445",
        ///           "WERKS": "ET36",
        ///           "LGORT": "ACAB",
        ///           "EDATU": "20191016",
        ///           "KWMENG": "2,000",
        ///           "YPPO": "21,35",
        ///           "TXT_VENDAS_MATERIAL": "",
        ///           "TXT_NOTA_ITEM": "",
        ///           "TXT_REMESSA": "",
        ///           "TXT_PEDIDO": "",
        ///           "TXT_PRODUCAO": "",
        ///           "TXT_ITEM_NOTA_FISCAL": "",
        ///           "LPRIO": "01",
        ///           "ABGRU": "",
        ///           "LIFSP": "",
        ///           "ACAO": "I"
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
        /// 
        [HttpPost("{I_VBELN}")]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PostRFCCliente([FromBody] object jsonbody, string I_VBELN)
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
                if (string.IsNullOrWhiteSpace(I_VBELN)) { return BadRequest(StringToJson("E", "É necessário enviar na URL o parâmentro VBELN. Obrigatório!")); }
                if (string.IsNullOrWhiteSpace(_JsonO.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString())) return BadRequest(StringToJson("E", "Propriedade VBELN no Json passado no payload é obrigatório."));
                if (I_VBELN != _JsonO.SelectToken("I_ZSDFV_PEDIDO[0]").SelectToken("VBELN").ToString()) return BadRequest(StringToJson("E", "Parâmetro I_VBELN enviado na URL é diferente da propriedade VBELN enviada no Json payload."));
                if ((_JsonO == null) || (_JsonO.Count == 0)) return BadRequest(StringToJson("E", "Json enviado no payload não pode estar vazio ou nulo."));
                #endregion

                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_UPD_PEDIDO.PedidoPOST(_JsonO);

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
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

        #region PUT -- ZSDFV_RFC_PUT_PEDIDO --> CRIA PEDIDO NO SAP
        /// <summary>
        /// *** CRIA PEDIDO NO SAP ***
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
        ///       
        /// Campos para entrada (ITEM) - I_ZSDFV_ITEM_DO_PEDIDO
        ///    
        /// * POSNR                 -  Item do documento de vendas
        /// * MATNR                 -  Código do Produto(Material)
        /// * EDATU                 -  Data de Remessa Desejada para o Item
        /// * WERKS                 -  Centro
        /// * LGORT                 -  Deposito
        /// * KWMENG                -  Quantidade de Venda
        /// * YPPO                  -  Valor Unitário do Produto
        /// * YPR0                  -  Percentual Unitário do Lista Preço (Pricing); se não informado, zero
        /// * YDRE                  -  Percentual Unitário do Politica Região; se não informado, zero
        /// * YDCA                  -  Percentual Unitário do Politica Canal; se não informado, zero
        /// * YDFP                  -  Percentual Unitário do Politica Famil.Prod.; se não informado, zero
        /// * YDIM                  -  Percentual Unitário do Politica Imposto; se não informado, zero
        /// * YDCP                  -  Valor Unitário do Politica Campanha; se não informado, zero
        /// * YDNI                  -  Percentual Valor Unitário do Politica Nivel; se não informado, zero
        /// * YDXP                  -  Valor Unitário do Fator de expedição; se não informado, zero
        /// * YDNA                  -  Valor Unitário do Politica Nivel; se não informado, zero
        /// * YPAL                  -  (novo item da segunda lista, descrição não informada)    
        /// * TXT_VENDAS_MATERIAL   -  Texto Item Venda Material
        /// * TXT_NOTA_ITEM         -  Texto Item Nota
        /// * TXT_REMESSA           -  Texto Item Remessa
        /// * TXT_PEDIDO            -  Texto Item Pedido
        /// * TXT_PRODUCAO          -  Texto Item Produção
        /// * TXT_ITEM_NOTA_FISCAL  -  Texto Item Nota Fiscal
        /// * LPRIO                 -  Prioridade de remessa
        /// * LFSTA                 -  Status de Remessa
        /// * DESC_LFSTA            -  Descrição Status de Remessa
        /// * LIFSP                 -  Bloqueio de remessa divisão
        /// * DESC_LIFSP            -  Descrição Bloqueio de remessa divisão
        /// * ABGRU                 -  Motivo de recusa p/cotações e ordens
        /// * DESC_ABGRU            -  Descrição Motivo de recusa p/cotações e ordens
        /// * NTGEW                 -  Peso Liquido
        /// * BRGEW                 -  Peso Bruto
        /// * GEWEI                 -  Unidade de Peso
        /// * VALOR_LIQUIDO         -  Condition que esta lendo na price YPNF
        /// * PERC_COMISSAO         -  Percentual Comissão
        /// * VALOR_COMISSAO        -  Valor comissão
        /// * ACAO                  - I-Inclusão
        /// 
        ///  Exemplo:
        ///
        ///     
        ///  PUT / Body
        ///  
        ///     {
        ///       "I_ZSDFV_PEDIDO": [
        ///         {
        ///           "IHREZ": "123456", 
        ///           "KUNNR": "0000034212", 
        ///           "WERKS": "ET36", 
        ///           "AUART": "ZORB", 
        ///           "VTWEG": "01",
        ///           "INCO1": "CIF",
        ///           "INCO2": "REALENGO",
        ///           "ZTERM": "181",
        ///           "SPART": "01",
        ///           "VKGRP": "262",
        ///           "VDATU": "20191016",
        ///           "AUGRU": "",
        ///           "AUTLF": "",
        ///           "LIFSK": "",
        ///           "FAKSK": "",
        ///           "BSTNK": "48272",
        ///           "BSTDK": "20191016",
        ///           "LEAD": "1234567890", 
        ///           "TXT_TEXTO": "PEDIDO 48272",
        ///           "TXT_ID_NOTA": "",
        ///           "TXT_CARREGAMENTO": "",
        ///           "VKORG": "RELE",
        ///           "VSBED": "",
        ///           "KTEXT": "",
        ///           "ATUALIZ_REPR": ""
        ///         }
        ///       ],
        ///       "I_ZSDFV_ITEM_DO_PEDIDO": [
        ///         {          
        ///           "POSNR": "000010",
        ///           "MATNR": "000000000325110084",
        ///           "WERKS": "ET36",
        ///           "LGORT": "ACAB",
        ///           "EDATU": "20191016",
        ///           "KWMENG": "3,000",
        ///           "YPPO": "37,35",
        ///           "TXT_VENDAS_MATERIAL": "",
        ///           "TXT_NOTA_ITEM": "",
        ///           "TXT_REMESSA": "",
        ///           "TXT_PEDIDO": "",
        ///           "TXT_PRODUCAO": "",
        ///           "TXT_ITEM_NOTA_FISCAL": "",
        ///           "LPRIO": "01",
        ///           "ABGRU": "",
        ///           "LIFSP": "",
        ///           "ACAO": "I"
        ///         },
        ///         { 
        ///           "POSNR": "000020",
        ///           "MATNR": "000000000310042445",
        ///           "WERKS": "ET36",
        ///           "EDATU": "20191016",
        ///           "KWMENG": "2,000",
        ///           "YPPO": "21,35",
        ///           "TXT_VENDAS_MATERIAL": "",
        ///           "TXT_NOTA_ITEM": "",
        ///           "TXT_REMESSA": "",
        ///           "TXT_PEDIDO": "",
        ///           "TXT_PRODUCAO": "",
        ///           "TXT_ITEM_NOTA_FISCAL": "",
        ///           "LPRIO": "01",
        ///           "ABGRU": "",
        ///           "LIFSP": "",
        ///           "ACAO": "I"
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
        public IActionResult PutRFCCliente([FromBody] object jsonbody) //MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO _JsonRecebidoPostAPI)
        {

            #region DOCUMETAÇÃO RFCS

            // OBS.: Quando o pricing resolver voltar com este ajustes será necessário copiar as informações abaixo para o documentação do SWAGGER acima.

            /// * YPR0                      - Percentual Unitário do Lista Preço (Pricing)
            /// * YDRE                      - Percentual Unitário do Politica Região
            /// * YDCA                      - Percentual Unitário do Politica Canal
            /// * YDFP                      - Percentual Unitário do Politica Famil.Prod.
            /// * YDIM                      - Percentual Unitário do Politica Imposto
            /// * YDCP                      - Valor Unitário do Politica Campanha
            /// * YDNI                      - Percentual Valor Unitário do Politica Nivel
            /// * YDXP                      - Valor Unitário do Fator de expedição
            /// * YDNA                      - Valor Unitário do Politica Nivel

            ///           "YPPO": "0,00",
            ///           "YPR0": "0,00",
            ///           "YDRE": "0,00",
            ///           "YDCA": "0,00",
            ///           "YDFP": "0,00",
            ///           "YDIM": "0,00",
            ///           "YDCP": "0,00",
            ///           "YDNI": "0,00",
            ///           "YDXP": "0,00",
            ///           "YDNA": "0,00",
            ///           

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
                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_PUT_PEDIDO.PedidoPUT(_JsonO);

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

        #region DELETE -- ZSDFV_RFC_DEL_PEDIDO --> APAGA PEDIDO NO SAP
        /// <summary>
        /// *** ELIMINA ITEM OU TODO O PEDIDO NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * VBELN   - Documento de vendas  
        /// * POSNR   - Numero do item do pedido        
        /// 
        ///  Exemplo:
        ///
        ///  DELETE / Body
        ///  
        ///     {
        ///         "VBELN": "3797438",		
        ///         "POSNR": "000010"
        ///     } 
        /// </remarks>
        /// <param name="I_VBELN">Número documento de vendas Ex.: 3797438</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpDelete("{I_VBELN}")]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult DeleteRFCCliente([FromBody] object jsonbody, string I_VBELN)
        {

            #region DOCUMETAÇÃO RFCS            
            //ZSDFV_RFC_DEL_PEDIDO
            //	I_VBELN			C	I	*
            //	I_IHREZ			C	I
            //	I_POSNR			C	I
            // 	E_RETURN		S	O
            //		- ID
            //		- MSG          
            #endregion

            JObject _JsonO;
            OBJReturn returnAPI;

            #region Parametes validate   
            try
            {
                _JsonO = JObject.Parse(jsonbody.ToString());

                #region Checagem dos parâmetros
                if (string.IsNullOrWhiteSpace(I_VBELN)) { return BadRequest(StringToJson("E", "É necessário enviar na URL o parâmentro VBELN.Obrigatório!")); }
                if (string.IsNullOrWhiteSpace(_JsonO["VBELN"].ToString())) return BadRequest(StringToJson("E", "Propriedade VBELN no Json passado no payload é obrigatório."));
                if (I_VBELN != (_JsonO["VBELN"].ToString())) return BadRequest(StringToJson("E", "Parâmetro I_VBELN enviado na URL é diferente da propriedade VBELN enviada no Json payload."));
                if ((_JsonO == null) || (_JsonO.Count == 0)) return BadRequest(StringToJson("E", "Json enviado no payload não pode estar vazio ou nulo."));
                #endregion

                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_DEL_PEDIDO.PedidoDELETE(_JsonO);

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                    return StatusCode(returnAPI.StCode, StringToJson("E", returnAPI.Message));
                    //  return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                if (returnAPI.ErrorMsg != null)
                {
                    return StatusCode(returnAPI.StCode, ListToJson(returnAPI.ErrorMsg));
                    // return StatusCode(returnAPI.StCode, returnAPI.ErrorMsg);
                }

                if (returnAPI.Table[0].Rows[0][0].ToString().ToUpper() == "E")
                {
                    // _JsonO["POSNR"].ToString().Trim().PadLeft(6, '0') 
                    //RetornoPedidoEliminacao pd = new RetornoPedidoEliminacao { statuscode = "400", Mensage = returnAPI.Table[0].Rows[0][1].ToString() };
                    //return BadRequest(pd);

                    return BadRequest(StringToJson("E", returnAPI.Table[0].Rows[0][1].ToString()));
                }
                else
                {
                    ////_JsonO["POSNR"].ToString().Trim().PadLeft(6, '0')
                    //RetornoPedidoEliminacao pd = new RetornoPedidoEliminacao { statuscode = "200", Mensage = returnAPI.Table[0].Rows[0][1].ToString() };
                    //return Ok(pd);

                    return Ok(StringToJson("I", returnAPI.Table[0].Rows[0][1].ToString()));
                }
                //if (!string.IsNullOrWhiteSpace(returnAPI.Table[0].Rows[0][0].ToString()))
                //{
                //    return StatusCode(200, $"Número da ordem de vendas criada no SAP {returnAPI.Table[0].Rows[0][0]}");
                //}

                //string json2 = JsonConvert.SerializeObject(returnAPI.Table[0]);
                //return StatusCode(400, json2);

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