using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Model
{
    public class MODEL_ZSDFV_RFC_GET_DUPL_MOVTO_DIA
    {
        #region Estrutura do Arquivo       
        /// * BUKRS             - Código da Empresa
        /// * BELNR             - Nº documento de um documento contábil
        /// * KUNNR             - Código do Cliente
        /// * BLDAT             - Data de Emissao do Título
        /// * ZFBDT             - + BSID-ZBD1T Data de Vencimento do Título
        /// * XREF3             - Nosso Número
        /// * XBLNR             - Numero da NF em que o Título está vinculado
        /// * BUZEI             - Numero da Parcela do Título
        /// * DMBTR             - Valor do Saldo
        /// * BANKL             - obter os 3 primeiros dígitos     Código do Banco
        /// * NAME1             - Razão Social do Cliente
        /// * VR_TOTAL_TITULO   - Valor Total do Título
        /// * STATUS            - Status (INCLUSAO / BAIXA)
        #endregion

        public string BUKRS { get; set; }            /*Código da Empresa*/
        public string BELNR { get; set; }            /*Nº documento de um documento contábil*/
        public string KUNNR { get; set; }            /*Código do Cliente*/
        public string BLDAT { get; set; }            /*Data de Emissao do Título*/
        public string ZFBDT { get; set; }            /*+ BSID-ZBD1T Data de Vencimento do Título*/
        public string XREF3 { get; set; }            /*Nosso Número*/
        public string XBLNR { get; set; }            /*Numero da NF em que o Título está vinculado*/
        public string BUZEI { get; set; }            /*Numero da Parcela do Título*/
        public string DMBTR { get; set; }            /*Valor do Saldo*/
        public string BANKL { get; set; }            /*obter os 3 primeiros dígitos     Código do Banco*/
        public string NAME1 { get; set; }            /*Razão Social do Cliente*/
        public string VR_TOTAL_TITULO { get; set; }  /*Valor Total do Título*/
        public string STATUS { get; set; }           /*Status (INCLUSAO / BAIXA)*/
    }
}
