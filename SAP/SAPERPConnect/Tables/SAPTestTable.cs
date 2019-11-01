using ERPConnect;
using ERPConnect.Utils;
using Microsoft.Extensions.Configuration;
using SAP.Controllers;
using SAP.Model;

namespace SAP.SAPERPConnect.Tables
{
    public class SAPTable
    {

        public static OBJReturn MARA(string MATNR)
        { 
            using (R3Connection _con = new R3Connection(vg.IP, vg.SN, vg.User, vg.Password, vg.Language, vg.Client))
            {
                LIC.SetLic(vg.KeyERP);
                _con.Open(false);
                ReadTable table = new ReadTable(_con);
                table.TableName = "MARA";
                table.AddField("MATNR");
                table.AddField("MTART");
                table.WhereClause = string.Format("MATNR LIKE '%{0}%'", MATNR);
                table.RowCount = 300000;
                try
                {
                    table.Run();
                    OBJReturn msg = new OBJReturn();
                    msg.Message = null;
                    msg.Table[0] = table.Result;
                    msg.StCode = 200;
                    return msg;
                }
                catch (ERPException e)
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
