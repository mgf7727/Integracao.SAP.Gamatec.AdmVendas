using JwtAutentication.Shared;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BlazorAppConsumoAPI.Data
{
    public class AuthTokenService
    {
        string baseUrl = "https://localhost:5001/";

        #region Nota1
        //public async Task<TokenViewModel[]> GetTokenAsync()
        //{
        //    HttpClient http = new HttpClient();
        //    var json = await http.GetStringAsync($"{baseUrl}api/Auth_Token");
        //    return JsonConvert.DeserializeObject<TokenViewModel[]>(json);
        //}

        //public async Task<TokenViewModel> GetTokenByUsrPassAsync(string id)
        //{
        //    HttpClient http = new HttpClient();
        //    var json = await http.GetStringAsync($"{baseUrlG}api/Auth_Token/{id}");
        //    return JsonConvert.DeserializeObject<TokenViewModel>(json);
        //}
        #endregion


        public async Task<AuthTokenViewModel> GetToken(TokenViewModel tokenViewModel)
        {
            try
            {
                var client = new HttpClient();
                var json = await client.PostAsync($"{baseUrl}api/Auth_Token", getStringContentFromObject(tokenViewModel));
                var result = json.Content.ReadAsStringAsync().Result;
                AuthTokenViewModel jsonResult = JsonConvert.DeserializeObject<AuthTokenViewModel>(result);

                return jsonResult;
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        #region Nota2
        //public async Task<TokenViewModel> UpdateTokenAsync(string id, TokenViewModel tokenViewModel)
        //{
        //    var client = new HttpClient();
        //    return await client.PutAsync($"{baseUrl}api/Auth_Token/{id}", getStringContentFromObject(tokenViewModel));
        //}

        //public async Task<TokenViewModel> DeleteTokenAsync(string id)
        //{
        //    var client = new HttpClient();
        //    return await client.DeleteAsync($"{baseUrl}api/Auth_Token/{id}");
        //}
        #endregion

        private StringContent getStringContentFromObject(object obj)
        {
            var _serialized = JsonConvert.SerializeObject(obj);
            var _stringContent = new StringContent(_serialized, Encoding.UTF8, "application/json");
            return _stringContent;
        }


    }
}
