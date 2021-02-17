using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_CLIENTE_MVTO_DIA
    {
        #region Estrutura do Arquivo       
        /// * KUNNR             -  Código do cliente
        /// * VKORG             -  Organização de vendas
        /// * VTWEG             -  Canal de distribuição
        /// * SPART             -  Setor de atividade
        /// * VKBUR             -  Escritório de vendas
        /// * VKGRP             -  Equipe de vendas
        #endregion

        public string KUNNR { get; set; }   /* Código do cliente */
        public string VKORG { get; set; }   /* Organização de vendas */
        public string VTWEG { get; set; }   /* Canal de distribuição */
        public string SPART { get; set; }   /* Setor de atividade    */
        public string VKBUR { get; set; }   /* Escritório de vendas  */
        public string VKGRP { get; set; }   /* Equipe de vendas      */
    }
}
