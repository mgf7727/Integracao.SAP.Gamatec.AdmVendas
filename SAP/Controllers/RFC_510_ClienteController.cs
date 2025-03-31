using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Mime;
using static SAP.Helpers.ConvertStringToJson;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_510_ClienteController : ControllerBase
    {
        #region GET -- ZSDFV_RFC_GET_CLIENTE --> LÊ CLIENTE DO SAP
        /// <summary>
        /// *** CONSULTA CLIENTE EXISTENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados     
        /// 
        /// * ORT02         - Bairro do Endereço Principal do Cliente
        /// * TELFX         - Número do Telefone Celular
        /// * PSTLZ         - CEP do Endereço Principal do Cliente
        /// * CNPJ          - CNPJ do Cliente
        /// * CPF           - CPF do Cliente
        /// * KUNNR         - Código do Cliente
        /// * VTWEG         - Código do Canal de Distribuição
        /// * VWERK         - Código do Centro de Distribuição
        /// * TAXJURCODE    - Código do Domicílio Fiscal
        /// * BUKRS         - Código da Empresa
        /// * KALKS         - Esquema do Cliente
        /// * KDGRP         - Código do Grupo do Cliente
        /// * VERSG         - Grupo Estatístico do Cliente
        /// * KONDA         - Código do Grupo de Preços do Cliente
        /// * PLTYP         - Código da Lista de Preços
        /// * KTONR         - Código da Rede
        /// * VKGRP         - Código do Representante
        /// * SPART         - Código do Setor de Atividade
        /// * VKORG         - Organização de Vendas
        /// * VKBUR         - Escritório de Vendas
        /// * EMAIL_NOTA    - E-mail do XML do Cliente
        /// * MC_STREET     - Endereço Principal do Cliente
        /// * TELF1         - Telefone do Cliente
        /// * STCD3         - IE / RG do Cliente
        /// * NOME          - Nome do Cliente
        /// * ORT01         - Nome da Cidade do Cliente
        /// * SORTL         - Nome Fantasia do Cliente
        /// * HOUSE_NUM1    - Número do Endereço do Cliente
        /// * KLIMK         - Valor Limite de Crédito do Cliente Total
        /// * LIMITECREDITO - Valor do Limite do Crédito do Cliente Disponível
        /// * KTOKD         - Tipo de Pessoal
        /// * REGIO         - UF do Endereço Principal do Cliente
        /// * KUNN2         - Recebedor da Mercadoria
        /// * XSUBT         - Grupo SubFiscal
        /// * COUNTRY       - País
        /// * TRANSPZONE    - Zona de Transporte
        /// * BZIRK         - Região de Venda
        /// * STKZN         - Pessoa Física
        /// * GBDAT         - Data de nascimento
        /// * NAME1         - Nome Contato
        /// * TELF1         - Telfone Contato
        /// * EMAIL_CONTATO - E-mail do Contato
        /// * CTLPC         - Administração de crédito: classe de risco
        /// * CRBLB         - Código: Bloqueio resultante da gestão de crédito ?
        /// * RPMKR         - Mercado regional 
        /// * WAERS         - Moeda
        /// * INDTYP        - Setor industrial
        /// * ICMSTAXPAY    - Contribuinte ICMS [ 01 = Contribuinte ICMS (informar IE dest). , 02 = Contribuinte isento IE Cad. ICMS, 09 = Não Contribuinte (S/N IE Cad.Cont.ICMS) ou Vazio ] 
        /// 
        /// </remarks>
        /// <param name="I_BUKRS">Código da Empresa Ex.: BM20</param> 
        /// <param name="I_KUNNR">Número do cliente Ex.: 0000019622</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpGet("{I_BUKRS},{I_KUNNR}")]

        public IActionResult GetRFCCliente(string I_BUKRS, string I_KUNNR) //, MODEL_ZSDFV_RFC_GET_PEDIDO _JsonRecebidoPostAPI)
        {
            #region Parametes validate
            if (string.IsNullOrWhiteSpace(I_BUKRS))
            {
                return StatusCode(400, "Propriedade BUKRS é obrigatório.");
            }
            #endregion
            #region Parametes validate
            if (string.IsNullOrWhiteSpace(I_KUNNR))
            {
                return StatusCode(400, "Propriedade KUNNR é obrigatório.");
            }
            #endregion

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{I_BUKRS}");
                Parametro_Campos_Obrigatorios.Add($"I_KUNNR,{I_KUNNR.PadLeft(10, '0')}");
                // Parametro_Campos_Obrigatorios.Add($"I_KUNNR,{_JsonRecebidoPostAPI.VKORG}");


                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                //Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   ");
                //Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CLIENTE", "E_ZSDFV_CLIENTE", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);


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
                dtMasterDateils.Tables[0].TableName = "E_ZSDFV_CLIENTE";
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

        #region POST -- ZSDFV_RFC_UPD_CLIENTE --> MODIFICA CLIENTE NO SAP
        /// <summary>
        /// *** MODIFICAR CLIENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///
        /// 
        ///  Exemplo:
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_CLIENTE
        /// 
        /// * KUNNR         - [CHAVE] Código do Cliente        
        /// * VKORG         - [CHAVE] Organização de Vendas
        /// * VTWEG         - [CHAVE] Código do Canal de Distribuição
        /// * SPART         - [CHAVE] Código do Setor de Atividade	
        /// * BZIRK         - ** Região de Venda
        /// * VKBUR         - ** Escritório de Vendas
        /// * VKGRP         - ** Código do Representante
        /// * KDGRP         - ** Código do Grupo do Cliente
        /// * VERSG         - ** Grupo Estatístico do Cliente
        /// * ORT01         - ** Nome da Cidade do Cliente
        /// * MC_STREET     - ** Endereço Principal do Cliente
        /// * STCD3         - IE/RG do Cliente
        /// * TELF1         - Telefone do Cliente
        /// * EMAIL_CONTATO - Endereço de e-mail
        /// * NOME          - Nome do Cliente
        /// * SORTL         - Nome Fantasia do Cliente
        /// * REGIO         - UF do Endereço Principal do Cliente
        /// * TAXJURCODE    - Código do Domicílio Fiscal
        /// * PSTLZ         - CEP do Endereço
        /// * ORT02         - Bairro do Endereço Principal do Cliente
        /// * HOUSE_NUM1    - Número do Endereço do Cliente
        /// * VWERK         - Código do Centro de Distribuição
        /// * TELFX         - Número do Telefone Celular
        /// * EMAIL_NOTA    - E-mail Comercial do Cliente
        /// * COUNTRY       - País
        /// * TRANSPZONE    - Zona de Transporte
        /// * GBDAT	        - Data de Nascimento
        /// * NAME1	        - Nome 1
        /// * WAERS         - Moeda
        /// * INDTYP        - Setor industrial
        /// * ICMSTAXPAY    - Contribuinte ICMS [ 01 = Contribuinte ICMS (informar IE dest). , 02 = Contribuinte isento IE Cad. ICMS, 09 = Não Contribuinte (S/N IE Cad.Cont.ICMS) ou Vazio ] 
        /// 
        /// LEGENDA: 
        ///  * [CHAVE] - É um campo obrigatório e não pode é modificavel
        ///  * **       - É um campo obrigatório e pode ser modificado por um novo valor
        /// 
        ///  Exemplo:     POST / Body
        ///    
        ///     {
        ///       "I_ZSDFV_CLIENTE": [
        ///         {
        ///          "KUNNR": "0000019622",
        ///          "VKORG": "RELE", 
        ///          "VTWEG": "01",
        ///          "SPART": "01",
        ///          "BZIRK": "20000",
        ///          "VKBUR": "RJFE",
        ///          "VKGRP": "265",
        ///          "KDGRP": "24",
        ///          "VERSG": "1",
        ///          "ORT01": "RIO DE JANEIRO",
        ///          "MC_STREET": "AV SANTA CRUZ",
        ///          "STCD3": "76071675",
        ///          "TELF1": "2133387020",
        ///          "EMAIL_CONTATO": "nfe.realengo@chatuba.com.br",
        ///          "NOME": "FORNECEDORA CHATUBA DE NILOPOLIS LT",
        ///          "SORTL": "CHATUBA",
        ///          "REGIO": "RJ",
        ///          "TAXJURCODE": "RJ13304557",
        ///          "PSTLZ": "21710-231",
        ///          "ORT02": "REALENGO",
        ///          "HOUSE_NUM1": "1301",
        ///          "VWERK": "ET36",
        ///          "TELFX": "",
        ///          "EMAIL_NOTA": "nfe.realengo@chatuba.com.br",
        ///          "COUNTRY": "BR",
        ///          "TRANSPZONE": "0000000000",
        ///          "GBDAT": "00.00.0000",
        ///          "NAME1": "",
        ///          "WAERS": "BRL",
        ///          "INDTYP": "01",
        ///          "ICMSTAXPAY": ""
        ///         }
        ///       ]
        ///     }
        /// </remarks>
        /// <param name="I_KUNNR">Número do cliente Ex.: 0000019622</param> 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Prohibited</response>
        /// <response code="500">Internal Server Error</response>       
        /// 
        [HttpPost("{I_KUNNR}")]
        [Produces(MediaTypeNames.Application.Json)]  // ---------> atualiza o tipo de dados recebidos pelo endpoint da API
        public IActionResult PostRFCCliente([FromBody] object jsonbody, string I_KUNNR)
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
                if (string.IsNullOrWhiteSpace(I_KUNNR)) { return StatusCode(400, "É necessário enviar na URL o parâmentro VBELN. Obrigatório!"); }
                if (string.IsNullOrWhiteSpace(_JsonO.SelectToken("I_ZSDFV_CLIENTE[0]").SelectToken("KUNNR").ToString())) return StatusCode(400, "Propriedade KUNNR no Json passado no payload é obrigatório.");
                if (I_KUNNR != _JsonO.SelectToken("I_ZSDFV_CLIENTE[0]").SelectToken("KUNNR").ToString()) return StatusCode(400, "Parâmetro I_KUNNR enviado na URL é diferente da propriedade KUNNR enviada no Json payload.");
                if ((_JsonO == null) || (_JsonO.Count == 0)) return StatusCode(400, "Json enviado no payload não pode estar vazio ou nulo.");
                #endregion

                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_UPD_CLIENTE.ClientePOST(_JsonO);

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

        #region PUT -- ZSDFV_RFC_PUT_CLIENTE --> CRIA CLIENTE NO SAP
        /// <summary>
        /// *** CRIA CLIENTE NO SAP ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        ///       
        /// Campos para entrada(CABEÇALHO) - I_ZSDFV_CLIENTE 
        ///  
        /// * VKORG         - [CHAVE] Organização de Vendas
        /// * VTWEG         - [CHAVE] Código do Canal de Distribuição
        /// * SPART         - [CHAVE] Código do Setor de Atividade	
        /// * CNPJ          - ** CNPJ do Cliente
        /// * CPF           - ** CPF do Cliente
        /// * BZIRK         - ** Região de Venda
        /// * STKZN         - ** [PF] Pessoa Física	(Obrigatório para Pessoa Física)	
        /// * VKBUR         - ** Escritório de Vendas 
        /// * KALKS		    - ** Esquema do cliente	 
        /// * VKGRP         - ** Código do Representante
        /// * KDGRP         - ** Código do Grupo do Cliente
        /// * VERSG         - ** Grupo Estatístico do Cliente 
        /// * KONDA         - ** CodigoGrupoPrecoCliente
        /// * PLTYP         - ** CodigoListaPreco
        /// * KTONR         - Código REDE
        /// * KTOKD         - ** TipoPessoa - Grupo de Contas (Ex.: ZITJ - Pessoa Juridica, ZITF - Pessoa Física)
        /// * KUNN2         - Código Recebedor Mercadoria 
        /// * ORT01         - ** Nome da Cidade do Cliente
        /// * MC_STREET     - ** Endereço Principal do Cliente
        /// * STCD3         - **IE/RG do Cliente
        /// * TELF1         - Telefone do Cliente
        /// * EMAIL_CONTATO - ** Endereço de e-mail
        /// * NOME          - ** Nome do Cliente
        /// * SORTL         - ** Nome Fantasia do Cliente
        /// * REGIO         - ** UF do Endereço Principal do Cliente
        /// * TAXJURCODE    - ** Código do Domicílio Fiscal
        /// * PSTLZ         - ** CEP do Endereço
        /// * ORT02         - ** Bairro do Endereço Principal do Cliente
        /// * HOUSE_NUM1    - ** Número do Endereço do Cliente
        /// * VWERK         - ** Código do Centro de Distribuição
        /// * TELFX         - Número do Telefone Celular
        /// * EMAIL_NOTA    - E-mail Comercial do Cliente
        /// * COUNTRY       - ** País
        /// * TRANSPZONE    - ** Zona de Transporte
        /// * GBDAT	        - Data de Nascimento
        /// * NAME1	        - Nome 1    
        /// * WAERS         - Moeda
        /// * INDTYP        - Setor industrial
        /// * ICMSTAXPAY    - Contribuinte ICMS [ 01 = Contribuinte ICMS (informar IE dest). , 02 = Contribuinte isento IE Cad. ICMS, 09 = Não Contribuinte (S/N IE Cad.Cont.ICMS) ou Vazio ] 
        /// 
        /// LEGENDA: 
        ///  * [CHAVE] - É um campo obrigatório e não pode é modificavel
        ///  * **       - É um campo obrigatório e pode ser modificado por um novo valor
        ///  * [PF]    - Obrigatório para Pessoa Física
        ///  * [CR]    - Obrigatório somente se infomrado codigo REDE - [KTONR]
        /// 
        /// 
        ///  Exemplo:     PUT / Body
        ///  
        ///     {
        ///         "I_ZSDFV_CLIENTE": 
        ///         [
        ///             {
        ///                 "VKORG": "RELE", 
        ///                 "VTWEG": "01",
        ///                 "SPART": "01",
        ///                 "CNPJ": "92006719000158",
        ///                 "CPF": "",
        ///                 "BZIRK": "20000",
        ///                 "STKZN": "",
        ///                 "VKBUR": "RJFE",
        ///                 "KALKS": "A",
        ///                 "VKGRP": "265",
        ///                 "KDGRP": "24",
        ///                 "VERSG": "1",
        ///                 "KONDA": "N1",
        ///                 "PLTYP": "01",
        ///                 "KTONR": "0000570853",
        ///                 "KTOKD": "ZITJ",
        ///                 "KUNN2": "0000034212",
        ///                 "ORT01": "RIO DE JANEIRO",
        ///                 "MC_STREET": "AV SANTA CRUZ",
        ///                 "STCD3": "76071675",
        ///                 "TELF1": "2133387020",
        ///                 "EMAIL_CONTATO": "nfe.realengo@chatuba.com.br",
        ///                 "NOME": "FORNECEDORA CHATUBA DE NILOPOLIS LT",
        ///                 "SORTL": "CHATUBA",
        ///                 "REGIO": "RJ",
        ///                 "TAXJURCODE": "RJ13304557",
        ///                 "PSTLZ": "21710-231",
        ///                 "ORT02": "REALENGO",
        ///                 "HOUSE_NUM1": "1301",
        ///                 "VWERK": "ET36",
        ///                 "TELFX": "",
        ///                 "EMAIL_NOTA": "nfe.realengo@chatuba.com.br",
        ///                 "COUNTRY": "BR",
        ///                 "TRANSPZONE": "0000000000",
        ///                 "GBDAT": "00.00.0000",
        ///                 "NAME1": "",
        ///                 "WAERS": "BRL",
        ///                 "INDTYP": "",
        ///                 "ICMSTAXPAY": ""
        ///             }
        ///         ]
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
        public IActionResult PutRFCCliente([FromBody] object jsonbody)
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
                returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_PUT_CLIENTE.ClienteClientePUT(_JsonO);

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