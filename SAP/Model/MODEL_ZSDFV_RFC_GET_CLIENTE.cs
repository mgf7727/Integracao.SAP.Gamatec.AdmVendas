using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_CLIENTE
    {
        #region Estrutura do Arquivo       
        //* ORT02           - Bairro do Endereço Principal do Cliente
        //* TELFX           - Número do Telefone Celular
        //* PSTLZ           - CEP do Endereço Principal do Cliente
        //* CNPJ_CPF        - CNPJ / CPF do Cliente
        //* KUNNR           - Código do Cliente
        //* VTWEG           - Código do Canal de Distribuição
        //* VWERK           - Código do Centro de Distribuição
        //* TAXJURCODE      - Código da Cidade
        //* TXJCD           - Código do Domicílio Fiscal
        //* BUKRS           - Código da Empresa
        //* KALKS           - Esquema do Cliente
        //* KDGRP           - Código do Grupo do Cliente
        //* VERSG           - Grupo Estatístico do Cliente
        //* KONDA           - Código do Grupo de Preços do Cliente
        //* PLTYP           - Código da Lista de Preços
        //* KTORN           - Código da Rede
        //* VKGRP           - Código do Representante
        //* SPART           - Código do Setor de Atividade
        //* VKORG           - Organização de Vendas
        //* SMTP_SRCH       - E-mail Comercial do Cliente
        //* SMTP_ADDR       - E-mail do XML do Cliente
        //* MC_STREET       - Endereço Principal do Cliente
        //* TELF1           - Telefone do Cliente
        //* STCD3           - IE / RG do Cliente
        //* NOME            - Nome do Cliente
        //* ORT01           - Nome da Cidade do Cliente
        //* SORTL           - Nome Fantasia do Cliente
        //* HOUSE_NUM1      - Número do Endereço do Cliente
        //* KLIMK           - Valor Limite de Crédito do Cliente Total
        //* LIMITECREDITO   - Valor do Limite do Crédito do Cliente Disponível
        //* KTOKD           - Tipo de Pessoal
        //* REGIO           - UF do Endereço Principal do Cliente
        //* KUNN2           - Recebedor da Mercadoria
        //* XSUBT           - Grupo SubFiscal
        #endregion

        public string ORT02 { get; set; }               /*- Bairro do Endereço Principal do Cliente*/
        public string TELFX { get; set; }               /*- Número do Telefone Celular*/
        public string PSTLZ { get; set; }               /*- CEP do Endereço Principal do Cliente*/
        public string CNPJ_CPF { get; set; }            /*- CNPJ_CPF do Cliente*/
        public string KUNNR { get; set; }               /*- Código do Cliente*/
        public string VTWEG { get; set; }               /*- Código do Canal de Distribuição*/
        public string VWERK { get; set; }               /*- Código do Centro de Distribuição*/
        public string TAXJURCODE { get; set; }          /*- Código da Cidade*/
        public string TXJCD { get; set; }               /*- Código do Domicílio Fiscal*/
        public string BUKRS { get; set; }               /*- Código da Empresa*/
        public string KALKS { get; set; }               /*- Esquema do Cliente*/
        public string KDGRP { get; set; }               /*- Código do Grupo do Cliente*/
        public string VERSG { get; set; }               /*- Grupo Estatístico do Cliente*/
        public string KONDA { get; set; }               /*- Código do Grupo de Preços do Cliente*/
        public string PLTYP { get; set; }               /*- Código da Lista de Preços*/
        public string KTORN { get; set; }               /*- Código da Rede*/
        public string VKGRP { get; set; }               /*- Código do Representante*/
        public string SPART { get; set; }               /*- Código do Setor de Atividade*/
        public string VKORG { get; set; }               /*- Organização de Vendas*/
        public string SMTP_SRCH { get; set; }           /*- E-mail Comercial do Cliente*/
        public string SMTP_ADDR { get; set; }           /*- E-mail do XML do Cliente*/
        public string MC_STREET { get; set; }           /*- Endereço Principal do Cliente*/
        public string TELF1 { get; set; }               /*- Telefone do Cliente*/
        public string STCD3 { get; set; }               /*- IE _ RG do Cliente*/
        public string NOME { get; set; }                /*- Nome do Cliente*/
        public string ORT01 { get; set; }               /*- Nome da Cidade do Cliente*/
        public string SORTL { get; set; }               /*- Nome Fantasia do Cliente*/
        public string HOUSE_NUM1 { get; set; }          /*- Número do Endereço do Cliente*/
        public string KLIMK { get; set; }               /*- Valor Limite de Crédito do Cliente Total*/
        public string LIMITECREDITO { get; set; }       /*- Valor do Limite do Crédito do Cliente Disponível*/
        public string KTOKD { get; set; }               /*- Tipo de Pessoal*/
        public string REGIO { get; set; }               /*- UF do Endereço Principal do Cliente*/
        public string KUNN2 { get; set; }               /*- Recebedor da Mercadoria*/
        public string XSUBT { get; set; }               /*- Grupo SubFiscal*/
    }
}
