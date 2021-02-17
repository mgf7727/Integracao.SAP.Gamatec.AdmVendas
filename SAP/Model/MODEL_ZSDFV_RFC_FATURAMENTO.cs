using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_FATURAMENTO
    {
        #region Descrição dos campos
        //*Estrutura do arquivo
        // * BUKRS           - Empresa
        // * VKORG           - Organização de vendas
        // * WERKS           - Centro
        // * INCO1           - Incoterms
        // * VKGRP           - Vendedor / Representante
        // * CGC_EMIS        - CNPJ - Cliente
        // * CPF_EMIS        - CPF - Clinte
        // * PARID_EMIS      - Cliente
        // * NAME1_EMIS      - Nome Cliente
        // * ORT01_EMIS      - Municipio Cliente
        // * ORT02_EMIS      - Bairro
        // * REGIO_EMIS      - UF Cliente
        // * AUBEL           - Ordem de vendas
        // * AUPOS           - Item Ordem de vendas
        // * AUART           - Tipo Ordem de vendas
        // * MATNR           - Material
        // * MAKTX           - Denominação Material
        // * PRECO_          - UNITARIO_PORTAL   Preço Unitário Portal
        // * LMENG           - Quantidade Ordem de vendas
        // * MENGE           - Quantidade Faturada
        // * MEINS           - Unidade medida
        // * NTGEW           - Peso liquido
        // * BRGEW           - Peso bruto
        // * EDATU           - Primeira Data desejada Remessa
        // * BSTKD           - Pedido do cliente
        // * PSTDAT          - Data emissão Nota Fiscal
        // * NFENUM          - Numero Nota Fiscal
        // * PRECO_UNITARIO  - Preço Unitário
        // * NFTOT           - Total Nota Fiscal
        // * PLV             - PLV
        // * ERDAT           - Data faturamento
        // * STRAS           - Endereço Cliente
        // * ZTERM           - Condição de pagamento
        // * IHREZ           - Numero Pedido Gamatec
        // * IPI             - Vr.IPI
        // * ICMS            - Vr.ICMS
        // * ST              - Vr.ICMS ST
        // * PIS             - Vr.PIS
        // * COFINS          - Vr. COFINS
        // * FKART           - Tipo Documento de faturamento
        // * VTWEG           - Canal de distribuição
        // * VKBUR           - Escritório de vendas
        // * DOCNUM          - Documento Nota fiscal
        #endregion


        public string  BUKRS          { get; set; }           
        public string  VKORG          { get; set; }           
        public string  WERKS          { get; set; }         
        public string  INCO1          { get; set; }           
        public string  VKGRP          { get; set; }           
        public string  CGC_EMIS       { get; set; }           
        public string  CPF_EMIS       { get; set; }           
        public string  PARID_EMIS     { get; set; }           
        public string  NAME1_EMIS     { get; set; }           
        public string  ORT01_EMIS     { get; set; }           
        public string  ORT02_EMIS     { get; set; }           
        public string  REGIO_EMIS     { get; set; }           
        public string  AUBEL          { get; set; }           
        public string  AUPOS          { get; set; }           
        public string  AUART          { get; set; }           
        public string  MATNR          { get; set; }           
        public string  MAKTX          { get; set; }          
        public string PRECO_UNITARIO_PORTAL { get; set; }          
        public string  LMENG          { get; set; }          
        public string  MENGE          { get; set; }          
        public string  MEINS          { get; set; }           
        public string  NTGEW          { get; set; }          
        public string  BRGEW          { get; set; }          
        public string  EDATU          { get; set; }          
        public string  BSTKD          { get; set; }          
        public string  PSTDAT         { get; set; }          
        public string  NFENUM         { get; set; }          
        public string  PRECO_UNITARIO { get; set; }          
        public string  NFTOT          { get; set; }          
        public string  PLV            { get; set; }          
        public string  ERDAT          { get; set; }          
        public string  STRAS          { get; set; }          
        public string  ZTERM          { get; set; }          
        public string  IHREZ          { get; set; }          
        public string  IPI            { get; set; }          
        public string  ICMS           { get; set; }          
        public string  ST             { get; set; }          
        public string  PIS            { get; set; }          
        public string  COFINS         { get; set; }          
        public string  FKART          { get; set; }          
        public string  VTWEG          { get; set; }          
        public string  VKBUR          { get; set; }          
        public string  DOCNUM         { get; set; }
        public string KUNNR { get; set; }
        public string ERDAT_DE { get; set; }
        public string ERDAT_ATE { get; set; }

    }
}
