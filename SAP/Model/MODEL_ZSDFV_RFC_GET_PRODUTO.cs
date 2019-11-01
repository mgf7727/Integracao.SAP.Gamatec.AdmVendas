using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_PRODUTO
    {
        #region Descrição dos campos
        //*Estrutura do arquivo
        //* MATNR       - Código do Produto
        //* EAN11       - Código de Barras do Produto
        //* WERKS       - Código do Centro de Distrubuição(Fábricas)
        //* BUKRS       - Código da Empresa
        //* PRDHA       - Código da Família do Produto
        //* MATKL       - Código do Grupo do Produto
        //* GROES       - Medida Altura x Expessura x Largura
        //* MAKTX       - Nome do Produto
        //* VTEXT       - Nome da Família do Produto
        //* WGBEZ       - Nome do Grupo do Produto
        //* STEUC       - Numero do NCM do Produto
        //* BRGEW       - Peso Bruto do Produto
        //* NTGEW       - Peso Líquido do Produto
        //* VALORCUSTO  - Valor do Custo do Produto
        //* MEINS       - Unidade do Produto
        //* LABST       - Quantidade em Estoque
        //* TAXM1       - Classificação Fiscal
        //* MTORG       - Origem Material
        //* MTART       - Tipo Material
        //* VOLUM       - Volume
        //* VOLEH       - Unidade de Medida do Volume
        //* OWNPR       - Produção Própria
        //* MTUSE       - Utilização
        //* LGORT       - Depósito
        #endregion


        public string MATNR { get; set; }            /*- Código do Produto*/
        public string EAN11 { get; set; }            /*- Código de Barras do Produto*/
        public string WERKS { get; set; }            /*- Código do Centro de Distrubuição(Fábricas)*/
        public string BUKRS { get; set; }            /*- Código da Empresa*/
        public string PRDHA { get; set; }            /*- Código da Família do Produto*/
        public string MATKL { get; set; }            /*- Código do Grupo do Produto*/
        public string GROES { get; set; }            /*- Medida Altura x Expessura x Largura*/
        public string MAKTX { get; set; }            /*- Nome do Produto*/
        public string VTEXT { get; set; }            /*- Nome da Família do Produto*/
        public string WGBEZ { get; set; }            /*- Nome do Grupo do Produto*/
        public string STEUC { get; set; }            /*- Numero do NCM do Produto*/
        public string BRGEW { get; set; }            /*- Peso Bruto do Produto*/
        public string NTGEW { get; set; }            /*- Peso Líquido do Produto*/
        public string VALORCUSTO { get; set; }       /*- Valor do Custo do Produto*/
        public string MEINS { get; set; }            /*- Unidade do Produto*/
        public string LABST { get; set; }            /*- Quantidade em Estoque*/
        public string TAXM1 { get; set; }            /*- Classificação Fiscal*/
        public string MTORG { get; set; }            /*- Origem Material*/
        public string MTART { get; set; }            /*- Tipo Material*/
        public string VOLUM { get; set; }            /*- Volume*/
        public string VOLEH { get; set; }            /*- Unidade de Medida do Volume*/
        public string OWNPR { get; set; }            /*- Produção Própria*/
        public string MTUSE { get; set; }            /*- Utilização*/
        public string LGORT { get; set; }            /*- Depósito*/

    }
}
