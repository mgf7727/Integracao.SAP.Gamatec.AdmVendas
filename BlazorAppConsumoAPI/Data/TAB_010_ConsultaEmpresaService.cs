using JwtAutentication.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BlazorAppConsumoAPI.Data
{
    public class TAB_010_ConsultaEmpresaService
    {
        string baseUrl = "https://localhost:5001/";
        
        public async Task<List<MODEL_TAB_010_ConsultaEmpresa>> GetTAB_010_ConsultaEmpresa(string token, MODEL_TAB_010_ConsultaEmpresa obj)
        {
            var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            string _serialized = JsonConvert.SerializeObject(obj);
            var _stringContent = new StringContent(_serialized, Encoding.UTF8, "application/json");

            var requestMessage = new HttpRequestMessage()
            {
                Method = new HttpMethod("GET"),
                RequestUri = new Uri($"{baseUrl}api/TAB_010_ConsultaEmpresa"),
                Content = _stringContent
            };
            
            requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            requestMessage.Content.Headers.TryAddWithoutValidation("x-custom-header", "value");

            //requestMessage.Properties[WebAssemblyHttpMessageHandler.FetchArgs] = new
            //{
            //    credentials = FetchCredentialsOption.Include
            //};

            var response = await client.SendAsync(requestMessage);
            var responseStatusCode = response.StatusCode;
            var responseBody = await response.Content.ReadAsStringAsync();

    
            List<MODEL_TAB_010_ConsultaEmpresa> lstMODEL_TAB_010_ConsultaEmpresa = new List<MODEL_TAB_010_ConsultaEmpresa>();

            return JsonConvert.DeserializeObject<List<MODEL_TAB_010_ConsultaEmpresa>>(responseBody);

        }

        private StringContent getStringContentFromObject(object obj)
        {
            var _serialized = JsonConvert.SerializeObject(obj);
            var _stringContent = new StringContent(_serialized, Encoding.UTF8, "application/json");
            return _stringContent;
        }
    }
}
