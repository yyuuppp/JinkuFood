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
        public DataTable GetMaterialsTransfer(String 單號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(單號.Trim())) condition += " and 單號 = '" + 單號.Trim() + "'  ";
            string queryString = "SELECT  * FROM dbo.MaterialsTransfer where " + condition;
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
        public DataTable GetMaterialsTransferDetails(String 入庫編號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(入庫編號.Trim())) condition += " and 入庫編號 = '" + 入庫編號.Trim() + "'  ";
            string queryString = "SELECT  * FROM dbo.MaterialsTransferDetails where " + condition;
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
