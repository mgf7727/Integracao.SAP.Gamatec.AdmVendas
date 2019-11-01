using System;
using System.Linq;

namespace SAP.Model.PEDIDO
{
    public class MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO
    {
        #region Estrutura do Arquivo       
        /// *--------------------------------------------------------------------*
        /// * Campos para entrada(CABEÇALHO)
        /// *--------------------------------------------------------------------*
        /// * IHREZ                     - Código do Pedido da Gamatec
        /// * KUNNR                     - Código do Cliente
        /// * WERKS                     - Centro
        /// * AUART                     - Código do Tipo de Ordem
        /// * VTWEG                     - Código do Canal de Distribuição
        /// * VKORG                     - Organização de vendas
        /// * SPART                     - Código do Setor de Atividade
        /// * VDATU                     - Data de Remessa Desejada para o Pedido
        /// * INCO1                     - Incoterms parte 1
        /// * INCO2                     - Nome da Cidade de Frete(campo aberto)
        /// * ZTERM                     - Código da Condição de Pagamento
        /// * AUGRU                     - Motivo da ordem(motivo da operação)
        /// * AUTLF                     - Informa se é Fornecimento Completo(S/N)
        /// * LIFSK                     - Bloqueio/Remessa do Cliente
        /// * FAKSK                     - Bloqueio tipos de doc.faturamento - documento SD
        /// * BSTNK                     - Número do Pedido do Cliente
        /// * BSTDK                     - Data do Pedido do Cliente
        /// * LEAD                      - Observação Lead
        /// * TXT_TEXTO                 - Observação do Cabeçalho da Nota
        /// * TXT_ID_NOTA               - Observação da Nota
        /// * TXT_CARREGAMENTO          - Observação da Ordem de Carregamento
        #endregion

        public string IHREZ { get; set; }                       /*Código do Pedido da Gamatec*/
        public string KUNNR { get; set; }                       /*Código do Cliente*/
        public string WERKS { get; set; }                       /*Centro*/
        public string AUART { get; set; }                       /*Código do Tipo de Ordem*/
        public string VTWEG { get; set; }                       /*Código do Canal de Distribuição*/
        public string VKORG { get; set; }                       /*Organização de vendas*/
        public string SPART { get; set; }                       /*Código do Setor de Atividade*/
        public string VDATU { get; set; }                       /*Data de Remessa Desejada para o Pedido*/
        public string INCO1 { get; set; }                       /*Incoterms parte 1*/
        public string INCO2 { get; set; }                       /*Nome da Cidade de Frete(campo aberto)          */
        public string ZTERM { get; set; }                       /*Código da Condição de Pagamento*/
        public string AUGRU { get; set; }                       /*Motivo da ordem(motivo da operação)*/
        public string AUTLF { get; set; }                       /*Informa se é Fornecimento Completo(S/N)*/
        public string LIFSK { get; set; }                       /*Bloqueio/Remessa do Cliente*/
        public string FAKSK { get; set; }                       /*Bloqueio tipos de doc.faturamento - documento SD*/
        public string BSTNK { get; set; }                       /*Número do Pedido do Cliente*/
        public string BSTDK { get; set; }                       /*Data do Pedido do Cliente*/
        public string LEAD { get; set; }                        /*Observação Lead*/
        public string TXT_TEXTO { get; set; }                   /*Observação do Cabeçalho da Nota*/
        public string TXT_ID_NOTA { get; set; }                 /*Observação da Nota*/
        public string TXT_CARREGAMENTO { get; set; }            /*Observação da Ordem de Carregamento*/
    }
}
