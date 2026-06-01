using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        virtual public DataTable GetContractGoodsTransfers(String 物料編號 = "", String 狀態 = "",   DateTime? 舊合約結束日 = null)
        { 
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            String table = "ContractGoodsTransfer";


            if (!String.IsNullOrEmpty(物料編號.Trim())) condition += " AND 物料編號 = N'" + 物料編號.Trim() + "'  ";
            if (!String.IsNullOrEmpty(狀態.Trim())) condition += " AND 狀態 = N'" + 狀態.Trim() + "'  ";
            
            if (舊合約結束日 != null)
            {
                condition += " AND 舊合約結束日 = '" + ((DateTime)舊合約結束日).ToString("yyyy-MM-dd HH:mm:ss") + "'";
                //condition += " AND 合約起始日 <= '" + ((DateTime)檢查日期).ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }

            string queryString = "SELECT  * FROM dbo." + table + "  WHERE " + condition;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                return d;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return d;
        }


    }
}
