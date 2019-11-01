using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_FATURAM_LIQUIDO
    {
        #region Estrutura do Arquivo       
        /// * KUNNR               - Código do Cliente
        /// * BUKRS               - Código da Empresa
        /// * VKORG               - Organização de vendas
        /// * VTWEG               - Canal de Distribuição
        /// * SPART               - Setor de Atividade
        /// * VKBUR               - Escritório de venda
        /// * KONDA               - Grupo de preço
        /// * KUNN2               - Código da Rede
        /// * VKGRP               - Código do Representante
        /// * FATLIQATUA          - Valor de Faturamento do Mês Anterior
        /// * NAME1               - Nome do Cliente
        /// * KDGRP               - Nome do Grupo do Cliente
        /// * VALORAFATURAR       - Valor a ser faturado para mudar nível
        /// * DATAATUA            - Data última atualização
        /// * DATAPROX            - Data Próxima verificação
        #endregion

        public string KUNNR { get; set; }               /*Código do Cliente*/
        public string BUKRS { get; set; }               /*Código da Empresa*/
        public string VKORG { get; set; }               /*Organização de vendas*/
        public string VTWEG { get; set; }               /*Canal de Distribuição*/
        public string SPART { get; set; }               /*Setor de Atividade*/
        public string VKBUR { get; set; }               /*Escritório de venda*/
        public string KONDA { get; set; }               /*Grupo de preço*/
        public string KUNN2 { get; set; }               /*Código da Rede*/
        public string VKGRP { get; set; }               /*Código do Representante*/
        public string FATLIQATUA { get; set; }          /*Valor de Faturamento do Mês Anterior*/
        public string NAME1 { get; set; }               /*Nome do Cliente*/
        public string KDGRP { get; set; }               /*Nome do Grupo do Cliente*/
        public string VALORAFATURAR { get; set; }       /*Valor a ser faturado para mudar nível*/
        public string DATAATUA { get; set; }            /*Data última atualização*/
        public string DATAPROX { get; set; }            /*Data Próxima verificação*/

    }
}
