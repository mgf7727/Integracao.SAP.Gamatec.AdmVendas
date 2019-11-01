using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SAP.Model;
using System.Collections.Generic;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator,System")]
    public class RFC_400_ConsultaClienteController : ControllerBase
    {
        /// <summary>
        /// *** CONSULTA LISTA DE CLIENTES SAP FILTRADOS CONFORME PARAMETROS ***
        /// </summary>
        /// <remarks>
        /// Detalhe da estrutura de dados
        /// 
        /// * ORT02           - Bairro do Endereço Principal do Cliente
        /// * TELFX           - Número do Telefone Celular
        /// * PSTLZ           - CEP do Endereço Principal do Cliente
        /// * CNPJ            - CNPJ do Cliente
        /// * CPF             - CPF do Cliente
        /// * KUNNR           - Código do Cliente
        /// * VTWEG           - Código do Canal de Distribuição
        /// * VWERK           - Código do Centro de Distribuição
        /// * TAXJURCODE      - Código da Cidade
        /// * TXJCD           - Código do Domicílio Fiscal
        /// * BUKRS           - Código da Empresa
        /// * KALKS           - Esquema do Cliente
        /// * KDGRP           - Código do Grupo do Cliente
        /// * VERSG           - Grupo Estatístico do Cliente
        /// * KONDA           - Código do Grupo de Preços do Cliente
        /// * PLTYP           - Código da Lista de Preços
        /// * KTORN           - Código da Rede
        /// * VKGRP           - Código do Representante
        /// * SPART           - Código do Setor de Atividade
        /// * VKORG           - Organização de Vendas
        /// * SMTP_SRCH       - E-mail Comercial do Cliente
        /// * SMTP_ADDR       - E-mail do XML do Cliente
        /// * MC_STREET       - Endereço Principal do Cliente
        /// * TELF1           - Telefone do Cliente
        /// * STCD3           - IE / RG do Cliente
        /// * NOME            - Nome do Cliente
        /// * ORT01           - Nome da Cidade do Cliente
        /// * SORTL           - Nome Fantasia do Cliente
        /// * HOUSE_NUM1      - Número do Endereço do Cliente
        /// * KLIMK           - Valor Limite de Crédito do Cliente Total
        /// * LIMITECREDITO   - Valor do Limite do Crédito do Cliente Disponível
        /// * KTOKD           - Tipo de Pessoal
        /// * REGIO           - UF do Endereço Principal do Cliente
        /// * KUNN2           - Recebedor da Mercadoria
        /// * XSUBT           - Grupo SubFiscal
        /// * TAXKD           - ClassificaçaoFiscal --> Suframa = 4
        /// * CTLPC           - Administração de crédito: classe de risco
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "BUKRS"    : "BM20", 
        ///        "CNPJ"     : "00090960000190",
        ///        "CPF"      : "",
        ///        "KUNNR"    : "0000000070", 
        ///        "VTWEG"    : "01",
        ///        "VKGRP"    : "357",
        ///        "SPART"    : "01",
        ///        "VKORG"    : "RECO",
        ///        "REGIO"    : "GO"
        ///     }         
        /// </remarks>
        /// <param name="I_BUKRS">Código da empresa</param> 
        /// <param name="I_KUNNR">Código do Cliente</param>
        /// 
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>       
        [HttpPost("{I_BUKRS}")]
        public IActionResult PostRFCCliente(string I_BUKRS, MODEL_ZSDFV_RFC_GET_CLIENTE _JsonRecebidoPostAPI)
        {
            if (I_BUKRS != _JsonRecebidoPostAPI.BUKRS)
            {
                return BadRequest();
            }
            //if (I_KUNNR != _JsonRecebidoPostAPI.KUNNR)
            //{
            //    return BadRequest();
            //}

            try
            {
                //Campos Parâmetro Obrigatório
                List<string> Parametro_Campos_Obrigatorios = new List<string>();
                Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS}");

                //Todos os Campos Parâmetros
                List<string> Parametro_Todos_Campos = new List<string>();
                Parametro_Todos_Campos.Add($"I_CNPJ_CPF,{_JsonRecebidoPostAPI.CNPJ_CPF},   ");
                Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");
                Parametro_Todos_Campos.Add($"I_VTWEG,{_JsonRecebidoPostAPI.VTWEG},   ");
                Parametro_Todos_Campos.Add($"I_VKGRP,{_JsonRecebidoPostAPI.VKGRP},   ");
                Parametro_Todos_Campos.Add($"I_SPART,{_JsonRecebidoPostAPI.SPART},   ");
                Parametro_Todos_Campos.Add($"I_VKORG,{_JsonRecebidoPostAPI.VKORG},   ");
                Parametro_Todos_Campos.Add($"I_REGIO,{_JsonRecebidoPostAPI.REGIO},   "); 

                var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CLIENTE", "E_ZSDFV_CLIENTE", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);

                //     _context.LogApi.FindAsync(id);

                if (returnAPI == null)
                {
                    return NotFound();
                }

                if (returnAPI.Message != null)
                {
                  return StatusCode(returnAPI.StCode, returnAPI.Message);
                }

                string retornojson = JsonConvert.SerializeObject(returnAPI.Table[0]);


                return Ok(retornojson);
            }
            catch
            {
                return StatusCode(500, "Falha de comunicação! Por favor, tente mais tarde."); 
            }

        }
    }


}