using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace SAP.Helpers
{
    public class ConvertStringToJson
    {



        #region Objetos
        public class objStringIdMensagem
        {
            public string ID { get; set; }
            public string MSG { get; set; }
        }

        public class objStringMensagem
        {
            public string MSG { get; set; }
        }

        //public class objStringIdMensagemLista
        //{
        //    public List<objStringIdMensagem> Mensagens { get; set; }
        //}

        //public class objStringMensagemLista
        //{
        //    public List<objStringMensagem> Mensagens { get; set; }
        //}
        #endregion


        /// <summary>
        /// Convert string para mensagem no formato Json - MENSAGEM
        /// </summary>
        /// <param name="retorno"></param>
        /// <returns></returns>
        public static objStringMensagem StringToJson(string retorno)
        {
            // objStringAviso cl = new objStringAviso { Retorno = retorno};
            return new objStringMensagem { MSG = retorno };
        }

        /// <summary>
        /// Convert string para mensagem no formato Json - ID e MENSAGEM
        /// </summary>
        /// <param name="id">W, E, S</param>
        /// <param name="mensagem">Mensagem de exemplo</param>
        /// <returns></returns>
        public static objStringIdMensagem StringToJson(string id, string mensagem)
        {
            return new objStringIdMensagem { ID = id, MSG = mensagem };
        }


        #region Convert from ADO Table to Json
        /// <summary>
        /// Convert from ADO Table to Json
        /// </summary>
        /// <param name="tabela">Table name</param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> TableToJson(DataTable tabela)
        {
            string json = JsonConvert.SerializeObject(tabela, Formatting.Indented, new JsonSerializerSettings() { ContractResolver = new LowercaseContractResolver() }); //convert para minusculo                                
            return JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
        }

        public static List<Dictionary<string, string>> ListToJson(List<string> Lista)
        {
            List<objStringIdMensagem> lm = new List<objStringIdMensagem>();
            foreach (var item in Lista)
            {
                lm.Add(new objStringIdMensagem { ID = "W", MSG = item });                
            }
            string json = JsonConvert.SerializeObject(lm, Formatting.Indented, new JsonSerializerSettings() { ContractResolver = new LowercaseContractResolver() }); //convert para minusculo              

            return JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
        }
        public static List<Dictionary<string, string>> ListToJson(string tipoErro, List<string> ListaMensagem)
        {
            List<objStringIdMensagem> lm = new List<objStringIdMensagem>();
            foreach (var item in ListaMensagem)
            {
                lm.Add(new objStringIdMensagem { ID = tipoErro, MSG = item });
            }
            string json = JsonConvert.SerializeObject(lm, Formatting.Indented, new JsonSerializerSettings() { ContractResolver = new LowercaseContractResolver() }); //convert para minusculo              

            return JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
        }
        public class LowercaseContractResolver : DefaultContractResolver
        {
            protected override string ResolvePropertyName(string propertyName)
            {
                return propertyName.ToLower();
            }
        }
        #endregion
    }
}
