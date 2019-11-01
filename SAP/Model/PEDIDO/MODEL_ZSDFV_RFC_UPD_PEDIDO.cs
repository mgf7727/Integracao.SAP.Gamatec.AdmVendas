using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model.PEDIDO
{
    public class MODEL_ZSDFV_RFC_UPD_PEDIDO
    {
        #region Estrutura do Arquivo    
        // * VBELN                     Documento de vendas
        // * IHREZ                     Código do Pedido da Gamatec
        // * VTWEG                     Código do Canal de Distribuição
        // * WERKS                     Centro
        // * KUNNR                     Código do Cliente
        // * ZTERM                     Código da Condição de Pagamento
        // * KUNNR_R                   Código do Cliente Recebedor da Mercadoria(se existir)
        // * SPART                     Código do Setor de Atividade
        // * AUART                     Código do Tipo de Ordem
        // * BSTDK                     Data do Pedido do Cliente
        // * VDATU                     Data de Remessa Desejada para o Pedido
        // * INCO2                     Nome da Cidade de Frete(campo aberto)
        // * BSTNK                     Número do Pedido do Cliente
        // * TXT_TEXTO                 Observação do Cabeçalho da Nota
        // * LEAD                      Observação Lead
        // * TXT_ID_NOTA               Observação da Nota
        // * TXT_CARREGAMENTO          Observação da Ordem de Carregamento
        // * VKORG                     Organização de vendas
        // * INCO1                     Incoterms parte 1
        // * AUGRU                     Motivo da ordem(motivo da operação)
        // * VSBED                     Condição de expedição
        // * GBSTK                     Status global-processamento do documento Vendas + Distrib.
        // * LIFSK                     Bloqueio/Remessa do Cliente 
        // * FAKSK                     Bloqueio tipos de doc.faturamento - documento SD 
        #endregion

        public string VBELN { get; set; }              /*Documento de vendas*/
        public string IHREZ { get; set; }              /*Código do Pedido da Gamatec*/
        public string VTWEG { get; set; }              /*Código do Canal de Distribuição*/
        public string WERKS { get; set; }              /*Centro*/
        public string KUNNR { get; set; }              /*Código do Cliente*/
        public string ZTERM { get; set; }              /*Código da Condição de Pagamento*/
        public string KUNNR_R { get; set; }            /*Código do Cliente Recebedor da Mercadoria(se existir)*/
        public string SPART { get; set; }              /*Código do Setor de Atividade*/
        public string AUART { get; set; }              /*Código do Tipo de Ordem*/
        public string BSTDK { get; set; }              /*Data do Pedido do Cliente*/
        public string VDATU { get; set; }              /*Data de Remessa Desejada para o Pedido*/
        public string INCO2 { get; set; }              /*Nome da Cidade de Frete(campo aberto)*/
        public string BSTNK { get; set; }              /*Número do Pedido do Cliente*/
        public string TXT_TEXTO { get; set; }          /*Observação do Cabeçalho da Nota*/
        public string LEAD { get; set; }               /*Observação Lead*/
        public string TXT_ID_NOTA { get; set; }        /*Observação da Nota*/
        public string TXT_CARREGAMENTO { get; set; }   /*Observação da Ordem de Carregamento*/
        public string VKORG { get; set; }              /*Organização de vendas*/
        public string INCO1 { get; set; }              /*Incoterms parte 1*/
        public string AUGRU { get; set; }              /*Motivo da ordem(motivo da operação)*/
        public string VSBED { get; set; }              /*Condição de expedição*/
        public string GBSTK { get; set; }              /*Status global-processamento do documento Vendas + Distrib.*/
        public string LIFSK { get; set; }              /*Bloqueio/Remessa do Cliente */
        public string FAKSK { get; set; }              /*Bloqueio tipos de doc.faturamento - documento SD*/
    }
}
