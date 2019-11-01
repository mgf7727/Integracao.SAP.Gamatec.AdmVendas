using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERPConnect;
using Newtonsoft.Json.Linq;
using SAP.Model;
using System.Data;

namespace SAP.SAPERPConnect.RFCs
{
    public class ZSDFV_RFC_DEL_PEDIDO
    {
        public static OBJReturn PedidoDELETE(JObject _Json)
        {
            OBJReturn msg = new OBJReturn();

            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                #region Abre conexão com o SAP
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                #endregion

                #region "BAPI PARA CONSULTA RFC NO SAP - ZSDFV_RFC_DEL_PEDIDO"
                try
                {
                    #region PARAMETROS RFC
                    List<string> ErrorMsg = new List<string>();
                    //instancia a função
                    RFCFunction func = _con.CreateFunction("ZSDFV_RFC_DEL_PEDIDO");                   

                    if (_Json["VBELN"] != null) { func.Exports["I_VBELN"].ParamValue = _Json["VBELN"].ToString().Trim().PadLeft(10, '0'); } else { ErrorMsg.Add("O preenchimento do campo VBELN é obrigatório."); }

                    if (_Json["POSNR"] != null) { func.Exports["I_POSNR"].ParamValue = _Json["POSNR"].ToString().Trim().PadLeft(6, '0'); } 

                    #endregion


                    #region VERIFICA CAMPOS OBRIGATÓRIOS
                    if (ErrorMsg.Count > 0) { msg.StCode = 400; msg.ErrorMsg = ErrorMsg; return msg; };
                    #endregion

                    //executa a function no SAP    
                    func.Execute();


                    List<DataTable> dtList = new List<DataTable>();
                    try
                    {
                        if (func.Imports["E_RETURN"].ToTable().ToADOTable().Rows.Count > 0)
                        {
                            dtList.Add(func.Imports["E_RETURN"].ToTable().ToADOTable());
                            msg.Message = null;
                            msg.Table = dtList;
                            msg.StCode = 200;
                            return msg;
                        }
                        else
                        {
                            msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                            msg.Table = null;
                            msg.StCode = 200;
                            return msg;
                        }

                        //DataTable dt = new DataTable();
                        //dt = func.Imports["E_RETURN"].ToTable().ToADOTable();
                        //msg.Table.Add(dt);
                        //if (!string.IsNullOrWhiteSpace(msg.Message)) msg.StCode = 400; else msg.StCode = 200;
                        //return msg;
                    }
                    catch
                    {
                        msg.Message = "Erro ao receber retorno RFC do SAP, tente novamente mais tarde.";
                        msg.Table = null;
                        msg.StCode = 200;
                        return msg;
                    }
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
