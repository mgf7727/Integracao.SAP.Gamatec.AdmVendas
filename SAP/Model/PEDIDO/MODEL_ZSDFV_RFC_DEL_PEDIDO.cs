using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model.PEDIDO
{
    public class MODEL_ZSDFV_RFC_DEL_PEDIDO
    {
        #region Estrutura do Arquivo       
        // * VBELN                     Documento de vendas
        // * IHREZ                     Código do Pedido da Gamatec
        // * VTWEG                     Código do Canal de Distribuição
        // * WERKS                     Centro
        // * BUKRS_VF                  Código do Centro de Expedição
        // * KUNNR                     Código do Cliente
        // * ZTERM                     Código da Condição de Pagamento
        // * KUNNR_R                   Código do Cliente Recebedor da Mercadoria(se existir)
        // * SPART                     Código do Setor de Atividade
        // * AUART                     Código do Tipo de Ordem
        // * BSTDK                     Data do Pedido do Cliente
        // * VDATU                     Data de Remessa Desejada para o Pedido
        // * AUTLF                     Informa se é Fornecimento Completo(S/N)
        // * INCO2                     Nome da Cidade de Frete(campo aberto)
        // * BSTKD                     Número do Pedido do Cliente
        // * TXT_TEXTO                 Observação do Cabeçalho da Nota
        // * LEAD                      Observação Lead
        // * TXT_ID_NOTA               Observação da Nota
        // * TXT_CARREGAMENTO          Observação da Ordem de Carregamento
        // * VKORG                     Organização de vendas
        // * VKGRP                     Equipe de vendas
        // * VKBUR                     Escritório de vendas
        // * INCO1                     Incoterms parte 1
        // * AUGRU                     Motivo da ordem(motivo da operação)
        // * VSBED                     Condição de expedição
        // * GBSTK                     Status global-processamento do documento Vendas + Distrib.
        // * DESC_GBSTK                Descrição Status do Pedido
        // * ABSTK                     Status global de recusa de todos os itens de documento VD
        // * DESC_ABSTK                Descrição Status de Recusa do Pedido
        // * SPSTG                     Status geral de bloqueio
        // * DESC_SPSTG                Descrição Status Geral de bloqueio
        // * LFSTK                     Status de remessa
        // * DESC_LFSTK                Descrição Status de remessa
        // * LFGSK                     Status global de remessa de todos os itens
        // * DESC_LFGSK                Descrição Status global de remessa de todos os itens
        // * CMGST                     Status global das verificações de crédito
        // * DESC_CMGST                Descrição Informa se Possui Bloqueio por Crédito
        // * LIFSK                     Bloqueio/Remessa do Cliente
        // * DESC_LIFSK                Descrição Bloqueio de Remessa
        // * FAKSK                     Bloqueio tipos de doc.faturamento - documento SD
        // * DESC_FAKSK                Descrição Bloqueio de Faturamento
        #endregion

        public string VBELN { get; set; }                         /*Documento de vendas*/
        public string IHREZ { get; set; }                         /*Código do Pedido da Gamatec*/
        public string VTWEG { get; set; }                         /*Código do Canal de Distribuição*/
        public string WERKS { get; set; }                         /*Centro*/
        public string BUKRS_VF { get; set; }                      /*Código do Centro de Expedição*/
        public string KUNNR { get; set; }                         /*Código do Cliente*/
        public string ZTERM { get; set; }                         /*Código da Condição de Pagamento*/
        public string KUNNR_R { get; set; }                       /*Código do Cliente Recebedor da Mercadoria(se existir)*/
        public string SPART { get; set; }                         /*Código do Setor de Atividade*/
        public string AUART { get; set; }                         /*Código do Tipo de Ordem*/
        public string BSTDK { get; set; }                         /*Data do Pedido do Cliente*/
        public string VDATU { get; set; }                         /*Data de Remessa Desejada para o Pedido*/
        public string AUTLF { get; set; }                         /*Informa se é Fornecimento Completo(S/N)*/
        public string INCO2 { get; set; }                         /*Nome da Cidade de Frete(campo aberto)*/
        public string BSTKD { get; set; }                         /*Número do Pedido do Cliente*/
        public string TXT_TEXTO { get; set; }                     /*Observação do Cabeçalho da Nota*/
        public string LEAD { get; set; }                          /*Observação Lead*/
        public string TXT_ID_NOTA { get; set; }                   /*Observação da Nota*/
        public string TXT_CARREGAMENTO { get; set; }              /*Observação da Ordem de Carregamento*/
        public string VKORG { get; set; }                         /*Organização de vendas*/
        public string VKGRP { get; set; }                         /*Equipe de vendas*/
        public string VKBUR { get; set; }                         /*Escritório de vendas*/
        public string INCO1 { get; set; }                         /*Incoterms parte 1*/
        public string AUGRU { get; set; }                         /*Motivo da ordem(motivo da operação)*/
        public string VSBED { get; set; }                         /*Condição de expedição*/
        public string GBSTK { get; set; }                         /*Status global-processamento do documento Vendas + Distrib.*/
        public string DESC_GBSTK { get; set; }                    /*Descrição Status do Pedido*/
        public string ABSTK { get; set; }                         /*Status global de recusa de todos os itens de documento VD*/
        public string DESC_ABSTK { get; set; }                    /*Descrição Status de Recusa do Pedido*/
        public string SPSTG { get; set; }                         /*Status geral de bloqueio*/
        public string DESC_SPSTG { get; set; }                    /*Descrição Status Geral de bloqueio*/
        public string LFSTK { get; set; }                         /*Status de remessa*/
        public string DESC_LFSTK { get; set; }                    /*Descrição Status de remessa*/
        public string LFGSK { get; set; }                         /*Status global de remessa de todos os itens*/
        public string DESC_LFGSK { get; set; }                    /*Descrição Status global de remessa de todos os itens*/
        public string CMGST { get; set; }                         /*Status global das verificações de crédito*/
        public string DESC_CMGST { get; set; }                    /*Descrição Informa se Possui Bloqueio por Crédito*/
        public string LIFSK { get; set; }                         /*Bloqueio/Remessa do Cliente*/
        public string DESC_LIFSK { get; set; }                    /*Descrição Bloqueio de Remessa*/
        public string FAKSK { get; set; }                         /*Bloqueio tipos de doc.faturamento - documento SD*/
        public string DESC_FAKSK { get; set; }                    /*Descrição Bloqueio de Faturamento*/
    }
}
