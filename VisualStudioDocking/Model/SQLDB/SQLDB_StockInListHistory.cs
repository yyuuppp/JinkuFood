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
        public void UpdateStockInListPalletHistoryStatus(String 單號 = "",   String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInListPalletHistory] Set 狀態='"
                + 狀態 + "' WHERE 單號='" + 單號 + "' " ;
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
        public void UpdateStockInListPalletHistoryStatus(String 單號 = "", String 入庫編號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
          

            string queryString = @" UPDATE  [dbo].[StockInListPalletHistory] Set 狀態='"
                + 狀態 + "' WHERE 單號='" + 單號 + "' AND 入庫編號='" + 入庫編號 + "'";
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
        public Boolean UpdateStkInListPalletHistory_租賃棧板(String 單號, String 入庫編號, String 租賃棧板)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = " update StockInListPalletHistory set 租賃棧板='" + 租賃棧板 + "' where 單號='" + 單號 + "' and 入庫編號='" + 入庫編號 + "'";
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

        public Boolean UpdateStkInListPalletHistory_數量(String 單號, String 入庫編號, String 數量)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = " update StockInListPalletHistory set 數量=" + 數量 + " where 單號='" + 單號 + "' and 入庫編號='" + 入庫編號 + "'";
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
        //MoveToHistoryTable
        public virtual Boolean MoveToHistoryTable(String 單號, RCMD r)
        {            
            if (r == null) return false;
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                if ((r == RCMD.STKIN))
                    queryString = @"INSERT dbo.StockInListHistory " +
                                   "SELECT * FROM dbo.StockInList WHERE 單號='" + 單號 + "'";                
                else if ((r == RCMD.STKOT))
                    queryString = @"INSERT dbo.StockOutListHistory " +
                                   "SELECT * FROM dbo.StockOutList WHERE 單號='" + 單號 + "'";
              

                DbConnection(_ConnectionString, queryString, new string[] { });

                if ((r == RCMD.STKIN))
                    queryString = @"INSERT dbo.StockInListMaterialHistory " +
                                   "SELECT * FROM dbo.StockInListMaterial WHERE 單號='" + 單號 + "'";
                else if ((r == RCMD.STKOT))
                    queryString = @"INSERT dbo.StockOutListMaterialHistory " +
                                   "SELECT * FROM dbo.StockOutListMaterial WHERE 單號='" + 單號 + "'";


                DbConnection(_ConnectionString, queryString, new string[] { });

                if ((r == RCMD.STKIN))
                    queryString = @"INSERT dbo.StockInListPalletHistory " +
                                   "SELECT * FROM dbo.StockInListPallet WHERE 單號='" + 單號 + "'";
                else if ((r == RCMD.STKOT))
                    queryString = @"INSERT dbo.StockOutListPalletHistory " +
                                   "SELECT * FROM dbo.StockOutListPallet WHERE 單號='" + 單號 + "'";


                DbConnection(_ConnectionString, queryString, new string[] { });


                if ((r == RCMD.STKIN))
                {
                    queryString = "DELETE  FROM dbo.StockInList WHERE 單號='" + 單號 + "'"; 
                }
                else if ((r == RCMD.STKOT))
                {
                    queryString = "DELETE  FROM dbo.StockOutList WHERE 單號='" + 單號 + "'";
                }
                DbConnection(_ConnectionString, queryString, new string[] { });

                if ((r == RCMD.STKIN))
                {
                    queryString = "DELETE  FROM dbo.StockInListMaterial WHERE 單號='" + 單號 + "'";
                }
                else if ((r == RCMD.STKOT))
                {
                    queryString = "DELETE  FROM dbo.StockOutListMaterial WHERE 單號='" + 單號 + "'";
                }
                DbConnection(_ConnectionString, queryString, new string[] { });

                if ((r == RCMD.STKIN))
                {
                    queryString = "DELETE  FROM dbo.StockInListPallet WHERE 單號='" + 單號 + "'";
                }
                else if ((r == RCMD.STKOT))
                {
                    queryString = "DELETE  FROM dbo.StockOutListPallet WHERE 單號='" + 單號 + "'";
                }
                DbConnection(_ConnectionString, queryString, new string[] { });


                LogWriter.WriteTraceLog("{MoveToHistoryTable} " + queryString);
              
              
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;               
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
            }
            return true;
        }

        public DataTable GetStockInListPalletHistory日出入明細(String 單號 = "", String 狀態 = "", String 客戶編號 = "",
            String 執行起 = "", String 執行訖 = "", String 入庫編號 = "", String 位置 = "", String 物料編號 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInListPalletHistory] WHERE ";

            
            string condition = "1=1";

            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(執行起) == false) condition += " and 入庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 入庫日期 <='" + 執行訖 + "' ";

            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " and 客戶編號='" + 客戶編號 + "' ";
            if (String.IsNullOrEmpty(入庫編號) == false) condition += " and 入庫編號='" + 入庫編號 + "' ";
            if (String.IsNullOrEmpty(位置) == false) condition += " and 位置='" + 位置 + "' ";
            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";
            queryString += condition;

            queryString = @"SELECT[n].入庫日期, n.單號, n.客戶編號, n.物料編號, n.物料品名,  SUM(n.數量) AS[數量]
                            FROM StockInListPalletHistory AS[n]
                            WHERE   " + condition + @"
                            GROUP BY  n.入庫日期, [n].[單號],n.客戶編號, n.物料編號, n.物料品名";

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
        public DataTable GetStockInListPalletHistory(String 單號 = "", String 狀態 = "", String 客戶編號="",
            String 執行起 = "", String 執行訖 = "", String 入庫編號 ="" , String 位置 = "" , String 物料編號 = "" )
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInListPalletHistory] WHERE ";

            string condition = "1=1";
           
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(執行起) == false) condition += " and 入庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 入庫日期 <='" + 執行訖 + "' ";

            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " and 客戶編號='" + 客戶編號 + "' ";
            if (String.IsNullOrEmpty(入庫編號) == false) condition += " and 入庫編號='" + 入庫編號 + "' ";
            if (String.IsNullOrEmpty(位置) == false) condition += " and 位置='" + 位置 + "' ";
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
        public DataTable GetStockInListHistory(String 單號 = "", String 客戶編號 = "", String 狀態 = "",
            String 執行起 = "", String 執行訖 = "", String 備註="" )
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInListHistory] WHERE ";

            string condition = "1=1";

            
           
            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " and " + MaterialType.CompanyName + "='" + 客戶編號 + "' ";

            if (String.IsNullOrEmpty(執行起) == false) condition += " and 入庫日期 >='" + 執行起 + "' ";
            if (String.IsNullOrEmpty(執行訖) == false) condition += " and 入庫日期 <='" + 執行訖 + "' ";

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
