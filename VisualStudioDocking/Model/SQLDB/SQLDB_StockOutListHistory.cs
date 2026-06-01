using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
       
        public void UpdateStockOutListPalletHistoryStatus(String 單號 = "", String 出庫編號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutListPalletHistory] Set 狀態='"
                + 狀態 + "' WHERE 單號='" + 單號 + "' AND 出庫編號='" + 出庫編號 + "'";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }
        }
        public Boolean UpdateStkOutListPalletHistory_數量(String 單號, String 出庫編號, String 數量)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = " update StockOutListPalletHistory set 數量=" + 數量 + " where 單號='" + 單號 + "' and 出庫編號='" + 出庫編號 + "'";
                DbConnection(_ConnectionString, queryString, new string[] { });

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
            }
            return true;
        }


        public Boolean UpdateStkOutListPalletHistory_租賃棧板(String 單號, String 入庫編號, String 租賃棧板)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = " update StockOutListPalletHistory set 租賃棧板='" + 租賃棧板 + "' where 單號='" + 單號 + "' and 入庫編號='" + 入庫編號 + "'";
                DbConnection(_ConnectionString, queryString, new string[] { });

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
            }
            return true;
        }

        public DataTable GetStockOutListPalletHistory日出入明細(String 單號 = "", String 客戶編號 = "",
           String 狀態 = "",
           String 執行起 = "", String 執行訖 = "", String 入庫編號 = "", String 物料編號 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutListPalletHistory] WHERE ";

            string condition = "1=1";

            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " and 客戶編號='" + 客戶編號 + "' ";
            if (String.IsNullOrEmpty(入庫編號) == false) condition += " and 入庫編號='" + 入庫編號 + "' ";

            if (String.IsNullOrEmpty(執行起) == false) condition += " and 出庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 出庫日期 <='" + 執行訖 + "' ";

            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";

            queryString += condition;


            queryString = @"SELECT   n.單號, n.客戶編號,  n.物料編號, n.物料品名,  SUM(n.數量) AS[數量], n.出庫日期
                            FROM StockOutListPalletHistory AS[n]
                            WHERE   " + condition + @"
                            GROUP BY   [n].[單號], n.客戶編號, n.物料編號, n.物料品名, n.出庫日期 ";


            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }

            return dt;
        }
        public DataTable GetStockOutListPalletHistory(String 單號 = "", String 客戶編號 = "",
            String 狀態 = "" , 
            String 執行起 = "", String 執行訖 = "", String 入庫編號 = "", String 物料編號= "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutListPalletHistory] WHERE ";

            string condition = "1=1";

            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " and 客戶編號='" + 客戶編號 + "' ";
            if (String.IsNullOrEmpty(入庫編號) == false) condition += " and 入庫編號='" + 入庫編號 + "' ";

            if (String.IsNullOrEmpty(執行起) == false) condition += " and 出庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 出庫日期 <='" + 執行訖 + "' ";

            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";

            queryString += condition;

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }

            return dt;
        }
        public DataTable GetStockOutListHistory(String 單號 = "", String 客戶編號 = "", String 狀態 = "",
            String 執行起 = "", String 執行訖 = "" , String 備註=""  )
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutListHistory] WHERE ";

            string condition = "1=1";
            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";

            if (!String.IsNullOrEmpty(客戶編號)) condition += " and " + MaterialType.CompanyName + "='" + 客戶編號 + "' ";
            if (String.IsNullOrEmpty(執行起) == false) condition += " and 出庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 出庫日期 <='" + 執行訖 + "' ";

            condition += " and 備註='" + 備註 + "' ";
            queryString += condition;

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }

            return dt;
        }
    }
}
