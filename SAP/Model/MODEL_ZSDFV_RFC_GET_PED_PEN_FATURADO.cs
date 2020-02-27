using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO
    {

        #region Estrutura do Arquivo       
        /// * IHREZ             - Código do Pedido da Gamatec
        /// * VBELN             - Numéro Ordem de Venda
        /// * AUART             - Tipo de documento de vendas
        /// * ERDAT             - Data de criação do registro
        /// * POSNR             - Item
        /// * MATNR             - Material
        /// * DATAI             - Data Inicial Consulta
        /// * DATAF             - Data Final Consulta
        /// * PEDIDOS_ABERTO    - Pedidos não completamente faturados
        /// * KWMENG            - Quantidade
        /// * CMGST             - Informa se Possui Bloqueio por Crédito
        /// * DESC_CMGST        - Descrição Informa se Possui Bloqueio por Crédito
        /// * FKIMG            - Saldo a Faturar Quantidade
        /// * NTGEW             - Saldo a Faturar Liquido
        /// * BRGEW             - Saldo Bruto a Faturar
        /// * GBSTK             - Status do Pedido
        /// * DESC_GBSTK        - Descrição Status do Pedido
        /// * ABSTK             - Status de Recusa do Pedido
        /// * DESC_ABSTK        - Descrição Status de Recusa do Pedido
        /// * SPSTG             - Status Geral de bloqueio
        /// * DESC_SPSTG        - Descrição Status Geral de bloqueio
        /// * LIFSK             - Bloqueio de Remessa
        /// * DESC_LIFSK        - Descrição Bloqueio de Remessa
        /// * FAKSK             - Bloqueio de Faturamento
        /// * DESC_FAKSK        - Descrição Bloqueio de Faturamento
        /// * ZTERM             - Condição de Pagamento
        /// * INCO1             - Incoterms 1
        /// * INCO2             - Incoterms 2
        /// * VDATU             - Data Desejada da remessa
        /// * VKBUR             - Escritório de vendas
        /// * VKGRP             - Equipe de vendas
        /// * VKORG             - Organização de vendas
        /// * VTWEG             - Canal de distribuição
        #endregion


        public string IHREZ { get; set; }               /*Código do Pedido da Gamatec*/
        public string VBELN { get; set; }               /*Numéro Ordem de Venda*/
        public string AUART { get; set; }               /*Tipo de documento de vendas*/
        public string ERDAT { get; set; }               /*Data de criação do registro*/
        public string POSNR { get; set; }               /*Item*/
        public string MATNR { get; set; }               /*Material*/
        public string DATAI { get; set; }               /*Data Inicial Consulta*/
        public string DATAF { get; set; }               /*Data Final Consulta*/
        public string PEDIDOS_ABERTO { get; set; }      /*Pedidos não completamente faturados*/
        public string KWMENG { get; set; }              /*Quantidade*/
        public string CMGST { get; set; }               /*Informa se Possui Bloqueio por Crédito*/
        public string DESC_CMGST { get; set; }          /*Descrição Informa se Possui Bloqueio por Crédito*/
        public string FKIMG { get; set; }               /*Saldo a Faturar Quantidade*/
        public string NTGEW { get; set; }               /*Saldo a Faturar Liquido*/
        public string BRGEW { get; set; }               /*Saldo Bruto a Faturar*/
        public string GBSTK { get; set; }               /*Status do Pedido*/
        public string DESC_GBSTK { get; set; }          /*Descrição Status do Pedido*/
        public string ABSTK { get; set; }               /*Status de Recusa do Pedido*/
        public string DESC_ABSTK { get; set; }          /*Descrição Status de Recusa do Pedido*/
        public string SPSTG { get; set; }               /*Status Geral de bloqueio*/
        public string DESC_SPSTG { get; set; }          /*Descrição Status Geral de bloqueio*/
        public string LIFSK { get; set; }               /*Bloqueio de Remessa*/
        public string DESC_LIFSK { get; set; }          /*Descrição Bloqueio de Remessa*/
        public string FAKSK { get; set; }               /*Bloqueio de Faturamento*/
        public string DESC_FAKSK { get; set; }          /*Descrição Bloqueio de Faturamento*/
        public string ZTERM { get; set; }               /*Condição de Pagamento*/
        public string INCO1 { get; set; }               /*Incoterms 1*/
        public string INCO2 { get; set; }               /*Incoterms 2*/
        public string VDATU { get; set; }               /*Data Desejada da remessa*/
        public string VKBUR { get; set; }               /*Escritório de vendas*/
        public string VKGRP { get; set; }               /*Equipe de vendas*/
        public string VKORG { get; set; }               /*Organização de vendas*/
        public string VTWEG { get; set; }               /*Canal de distribuição*/
        public string KUNNR { get; set; }               /*Cliente*/
        public string WERKS { get; set; }               /*Centro*/
        public string BSTKD { get; set; }               /*Pedido Cliente*/
        public string TEXTO  { get; set; }              /*Texto Nota de Cabeçalho*/

    }
}
