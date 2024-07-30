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
        /// Este endpoint retorna o token para acesso aos demais endpoints
        /// 
        ///| CAMPO          | Descrição                             | Tipo      |
        ///| -------------- | --------------------------------------| ----------|
        ///| userName       | Usuário autorizado a consumir a API   | String    |
        ///| password       | Senha                                 | String    |
        ///
        /// 
        /// ## PARAMETER/PARÂMETRO
        ///     URL: 
        /// 
        /// ## REQUEST/SOLICITAR
        /// 
        ///  
        ///     Abaixo segue um exemplo do JSON enviado no método POST deste endpoint.
        ///
        ///     POST / Body
        ///     {
        ///       "userName": "string",
        ///       "password": "string",
        ///     }
        /// 
        /// ## RESPONSE/RESPOSTA
        /// 
        /// 
        /// ## PREREQUISITES/PRÉ-REQUISITOS
        /// 
        ///  API(s) Relacionada(s):
        ///     
        ///     
        /// </remarks>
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