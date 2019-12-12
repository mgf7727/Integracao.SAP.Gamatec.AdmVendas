using ERPConnect;
using ERPConnect.Utils;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Data;

namespace SAP.SAPERPConnect.Tables
{
    public class SAPReadTableGeneral
    {
        // LE TABELA DIRETO DO SAP
        //     Ex.:
        //         //Nome da tabela
        //           TableName = "MARA";
        //         
        //         //Fields
        //           List<string> Fields = new List<string>();
        //           Fields.Add("MATNR");
        //           Fields.Add("GEWEI");
        //        
        //         //Filters
        //          List<string> Filters = new List<string>();
        //           Filters.Add("MATNR LIKE '%310042445%'");
        //           Filters.Add("AND GEWEI = 'KG'");
        //        
        //         var returnAPI = SAP.SAPERPConnect.Tables.SAPReadTableGeneral.Get_Table_General("MARA", Fields, Filters );       
        // <param name="TableName"></param>
        // <param name="Fields">List<fields></param>
        // <param name="Filters">List<filters></param>
        // <returns></returns> 
        public static OBJReturn Get_Table_General(string TableName, List<string> Fields, List<string> Filters)
        {
            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                ReadTable table = new ReadTable(_con);

                #region Table Name
                if (TableName != null)
                {
                    table.TableName = TableName.ToUpper(); //Table name
                }
                else
                {
                    _con.Close();
                    OBJReturn msg = new OBJReturn();
                    msg.Message = $"Nome da tablea não pode ser nulo {TableName}.";
                    msg.Table = null;
                    msg.StCode = 400;
                    return msg;
                }
                #endregion

                #region Fields
                if (Fields != null)
                {
                    foreach (string field in Fields)
                    {
                        if (!string.IsNullOrWhiteSpace(field.ToUpper()))
                        {
                            table.AddField(field.ToUpper()); //Field 
                        }
                    }
                }
                #endregion

                #region Filter
                if (Filters != null)
                {
                    foreach (string filter in Filters)
                    {
                        if (!string.IsNullOrWhiteSpace(filter.ToUpper()))
                        {
                            table.WhereClause += filter;
                        }
                    }
                }
                #endregion

                table.RowCount = 500000;
                try
                {
                    table.Run();
                    if (table.Result.Rows.Count > 0)
                    {
                        List<DataTable> dtList = new List<DataTable>();
                        dtList.Add(table.Result);
                        OBJReturn msg = new OBJReturn();
                        msg.Message = null;
                        msg.Table = dtList;
                        msg.StCode = 200;
                        return msg;
                    }
                    else
                    {
                        OBJReturn msg = new OBJReturn();
                        msg.Message = "Consulta não retornou valor, por favor, verifique os parâmentros passados como filtro.";
                        msg.Table = null;
                        msg.StCode = 200;
                        return msg;
                    }
                }
                catch (ERPException e)
                {
                    OBJReturn msg = new OBJReturn();
                    msg.Message = e.Message;
                    msg.Table = null;
                    msg.StCode = 500;
                    return msg;
                }
                catch (Exception e)
                {
                    OBJReturn msg = new OBJReturn();
                    msg.Message = e.Message;
                    msg.Table = null;
                    msg.StCode = 500;
                    return msg;
                }
                finally
                {
                    _con.Close();
                }

            }
        }
    }
}
