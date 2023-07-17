using Azure.Core;
using ERPConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using static SAP.Model.Users;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Auth_TokenController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public Auth_TokenController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        /// <summary>
        /// *** AUTENTICAÇÃO API INTEGRAÇÃO SAP ***
        /// </summary>
        /// <remarks>
        /// 
        /// # Exemplo de titulo
        /// ## Exemplo de subtitulo 1
        /// ### Exemplo de subtitulo 2 e segue até o nivel de subtitulo 6
        /// 
        /// Exemplo de como funciona o *itálico* em um texto com ***UM*** asteriscos.
        /// 
        /// Exemplo de como funciona o **negrito** em um texto com **DOIS** asteriscos.
        /// 
        ///     * Exemplo de fundo com cor diferente através de UM TAB
        ///     
        /// > Exemplo de identação de parágravo digitando o sinal de maior na frente do parágravo.
        /// >> Dois sinais de maior exemplo1
        /// 
        /// >> - Dois sinais de maior para identar e um sinal de menos para incluir como tópico 
        /// 
        ///     > Continuação da linha do exemplo anterior    /BensAtivos/LogoEternit.png
        /// 
        ///<ins>Exemplo de texto em sublinhado</ins> colocando o texto entre as tags INS e /INS 
        ///
        /// _Exemplo com parágrafo em itálico, clique [aqui](https://azure.microsoft.com/en-us/). Como aternativa, você pode acessar `digitando https://azure.microsoft.com/en-us/` que irá ter o mesmo resultado!_
        /// 
        /// U+1F601
        /// 
        ///$$\color{blue}{Blue}$$
        /// 
        ///$$\textcolor{yellow}{\text{Hello World}}$$
        ///     
        /// ## DESCRIPTION/DESCRIÇÃO
        /// 
        ///**Segue abaixo um exemplo de **TABELA** **
        ///
        ///| CAMPO          | Descrição                     | Tipo                              |
        ///| -------------- | ------------------------------| ----------------------------------|
        ///| DESC_MTUSE     | Descrição da Utilização       | Texto                             |
        ///| LGORT          | Depósito                      | nvarcha(4)                        |
        ///| EST_DISPONIVEL | Estoque disponível            | Número                            |
        ///
        ///  
        /// 
        ///  
        /// 
        /// ## PARAMETER/PARÂMETRO
        ///     URL: 
        /// 
        /// ## REQUEST/SOLICITAR
        /// 
        ///<details>
        ///  <summary>**Clique aqui para expandir o exemplo!**</summary>
        ///  
        ///     jkdjfksdj fkjskdj fkjsdkfjskljfklsjfkj skfj ksjf kjs kfjs jfsjdfkjsdkjfksjdfkjs kfj kasjdfkjsdf
        ///     sfdjskfjsj dkfjslkdfjsdf
        ///     sdfklsjdfkjsdklfjslkdf
        /// 
        /// 
        ///  Exemplo:
        ///
        ///     POST / Body
        ///     { 
        ///        "BUKRS"    : "BM20", 
        ///        "MATNR"    : "310042445",  
        ///        "WERKS"    : "ET33",
        ///        "MTORG"    : "0", 
        ///        "MTART"    : "ZFER",
        ///        "PRDHA"    : "PO21000010",
        ///        "STEUC"    : "0068118200",
        ///        "LGORT"    : "ACAB" 
        ///     }
        ///</details>
        /// 
        /// ## RESPONSE/RESPOSTA
        /// 
        /// 
        /// ## PREREQUISITES/PRÉ-REQUISITOS
        /// 
        ///  API(s) Relacionada(s):
        ///     
        ///     - TAB_010_ConsultaEmpresa
        ///     - TAB_020_ConsultaCentro
        ///     - TAB_100_ConsultaTipoDeMaterial
        ///     
        ///     
        /// </remarks>
        /// <param name="I_BUKRS">Código da empresa BM20</param>
        /// <param name="I_WERKS">Código do centro "Unidade Fabril" ET33</param>
        /// <param name="I_MTART">Tipo do matérial ZFER</param>
        /// <returns>A string status</returns>
        /// <response code="200">Success</response>
        /// <response code="400">Data not valid</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="500">Internal Server Error</response>   
        [AllowAnonymous]
        [HttpPost]
        public IActionResult RequestToken([FromBody] User request)
        {
            if (request.UserName == "Gamatec" && request.Password == "Gamatec@123")
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, request.UserName),
                    new Claim(ClaimTypes.Role, "System")
                };

                //recebe uma instancia da classe SymetricSecurityKey
                //armazenando a chave de criptografia usada na criação do token
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["SecurityKey"]));

                //recebe um objeto do tipo SigninCredentials contendo a chave de 
                //Criptografia e o algoritimo de segurança empregados na geração 
                //de assinaturas digitais para tokens
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "integracao.net",
                    audience: "https://localhost",
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                }
                        );
            }

            if (request.UserName == "Marcelo" && request.Password == "Eternit@123")
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, request.UserName),
                    new Claim(ClaimTypes.Role, "Administrator"),
                    new Claim(ClaimTypes.Role, "System")
                };

                //recebe uma instancia da classe SymetricSecurityKey
                //armazenando a chave de criptografia usada na criação do token
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["SecurityKey"]));

                //recebe um objeto do tipo SigninCredentials contendo a chave de 
                //Criptografia e o algoritimo de segurança empregados na geração 
                //de assinaturas digitais para tokens
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "integracao.net",
                    audience: "https://localhost",
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                }
                        );
            }
            return BadRequest("Credenciais inválidas...");
        }
    }
}