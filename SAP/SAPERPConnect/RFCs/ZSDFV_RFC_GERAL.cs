using ERPConnect;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_GERAL
    {
        /// <summary>
        /// LE RFC DO SAP
        ///     Ex.:
        ///         //Campos Parâmetro Obrigatório
        ///         List<string> Parametro_Campos_Obrigatorios = new List<string>();
        ///         Parametro_Campos_Obrigatorios.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS}");
        ///        
        ///         //Todos os Campos Parâmetros
        ///         List<string> Parametro_Todos_Campos = new List<string>();
        ///         Parametro_Todos_Campos.Add($"I_BUKRS,{_JsonRecebidoPostAPI.BUKRS},   ");
        ///         Parametro_Todos_Campos.Add($"I_KUNNR,{_JsonRecebidoPostAPI.KUNNR}, 10");
        ///        
        ///         var returnAPI = SAP.SAPERPConnect.RFCs.ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela("ZSDFV_RFC_GET_CLIENTE", "E_ZSDFV_CLIENTE", Parametro_Campos_Obrigatorios, Parametro_Todos_Campos);        ///         
        /// </summary>
        /// <param name="RFC_Nome">Nome da RFC SAP - Ex: ZSDFV_RFC_GET_PRODUTO</param>
        /// <param name="RFC_Tabela_Retorno">Nome da tabela de retorno da RFC - Ex.: E_ZSDFV_PRODUTO</param>
        /// <param name="Campos_Parametros_obrigatorio">Lista de campos obrigatórios no parâmetro - Ex: I_BUKRS, BM20""</param>
        /// <param name="Campos_Parametros">Lista com todos os campos do parâmetro - Ex: I_BUKRS, BM20, 18</param>
        /// <returns></returns>
        public static OBJReturn Get_RFC_Geral_Tabela(string RFC_Nome, string RFC_Tabela_Retorno, List<string> Parametro_Campos_Obrigatorios, List<string> Parametro_Todos_Campos)
        {
            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                OBJReturn msg = new OBJReturn();

                #region "BAPI PARA CONSULTA RFC NO SAP"
                try
                {
                    //instancia a função
                    RFCFunction func = _con.CreateFunction(RFC_Nome);
                    #region parâmetros obrigatório
                    if (Parametro_Campos_Obrigatorios != null)
                    {
                        //parâmetros obrigatório
                        foreach (string parametro_obrigatorio in Parametro_Campos_Obrigatorios)
                        {
                            if (!string.IsNullOrEmpty(parametro_obrigatorio.Split(',')[1].ToUpper()))
                            {
                                func.Exports[parametro_obrigatorio.Split(',')[0].ToUpper()].ParamValue = parametro_obrigatorio.Split(',')[1].ToUpper();
                            }
                            else
                            {
                                msg.Message = $"É obrigatório o preencimento do campo {parametro_obrigatorio.Split(',')[1].ToUpper()}.";
                                msg.Table = null;
                                msg.StCode = 400;
                                return msg;
                            };
                        }
                    }
                    #endregion

                    #region RegionName  //parâmetros 
                    if (Parametro_Todos_Campos != null)
                    {
                        //parâmetros 
                        foreach (string parametro in Parametro_Todos_Campos)
                        {
                            if (string.IsNullOrWhiteSpace(parametro.Split(',')[2].ToUpper()))
                            {
                                if (!string.IsNullOrEmpty(parametro.Split(',')[1].ToUpper())) func.Exports[parametro.Split(',')[0].ToUpper()].ParamValue = parametro.Split(',')[1].ToUpper();
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(parametro.Split(',')[1].ToUpper())) func.Exports[parametro.Split(',')[0].ToUpper()].ParamValue = parametro.Split(',')[1].ToUpper().PadLeft(Int16.Parse(parametro.Split(',')[2]), '0');
                            }
                        }
                    }
                    #endregion

                    //executa a function no SAP 
                    func.Execute();
                    List<DataTable> dtList = new List<DataTable>();

                    foreach (string item in RFC_Tabela_Retorno.Split(','))
                    {
                        if (func.Tables[item.ToUpper()].RowCount > 0)
                        {                          
                            dtList.Add(func.Tables[item.ToUpper()].ToADOTable());                          
                            msg.Message = null;
                            msg.Table = dtList;
                            msg.StCode = 200; 
                        }
                        else
                        {
                            msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                            msg.Table = null;
                            msg.StCode = 200;
                            return msg;
                        }
                    }

                    return msg;

                }
                catch (ERPException e)
                {
                    msg.Message = "Erro na RFC SAP. " + e.Message;
                    msg.Table = null;
                    msg.StCode = 500;
                    return msg;
                }
                catch (Exception e)
                {
                    msg.Message = "Erro na WebAPI. " + e.Message;
                    msg.Table = null;
                    msg.StCode = 400;
                    return msg;
                }
                finally
                {
                    _con.Close();
                }
                #endregion

            }
        }

    }
}
