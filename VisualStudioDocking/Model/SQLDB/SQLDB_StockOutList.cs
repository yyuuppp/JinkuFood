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
        public void UpdateStockOutListPallet出庫日期(String 單號 = "", String 出庫日期 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutListPallet] Set 出庫日期='" + 出庫日期 + "' WHERE 單號='" + 單號 + "'  ";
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

        public void UpdateStockOutListPalletStatus(String 單號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutListPallet] Set 狀態='" + 狀態 + "' WHERE 單號='" + 單號 + "'  ";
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
        public void UpdateStockOutListStatus(String 單號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutList] Set 狀態='" + 狀態 + "' WHERE 單號='" + 單號 + "'  ";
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
        public DataTable GetStockOutListMaterial(String 單號 = "", String 物料編號="", String 序號="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutListMaterial] WHERE ";

            string condition = "1=1";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";
            if (String.IsNullOrEmpty(序號) == false) condition += " and 序號=" + 序號 + " ";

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

        public DataTable GetStockOutList( String 單號 = "", String 客戶編號 = "", String 狀態 = ""  )
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutList] WHERE ";

            string condition = "1=1";
            if (String.IsNullOrEmpty(狀態) == false) condition += " and 狀態='" + 狀態 + "' ";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";

            if (!String.IsNullOrEmpty(客戶編號)) condition += " and " + MaterialType.CompanyName + "='" + 客戶編號 + "' ";

            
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

        public Boolean InsertStockOutList(String 單號, String 客戶編號, String 客戶名,  
           String 創建人員,   String 出庫日期,  String 狀態,  String 備註)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockOutList " +
                "([單號],[客戶編號],[客戶名],[創建人員], [出庫日期], [狀態], [備註]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,  @DbData5, @DbData6 )");

                String[] list = new string[] { 單號, 客戶編號, 客戶名,   創建人員,   出庫日期, 狀態, 備註 };
                DbConnection(_ConnectionString, queryString, list);

                String msg = "";
                for (int i = 0; i < list.Length; i++) msg += list[i] + ",";
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString + "  VALUES (" + msg + ")");
                
                return true;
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
        }
        
        
        public void DeleteStockOutListPallet(String 單號 = "", String 序號 = "", String 次序號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";
                if (!String.IsNullOrEmpty(次序號)) condition += " AND 次序號='" + 次序號 + "' ";

                queryString = "Delete from dbo.StockOutListPallet where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertStockOutListPallet} " + queryString);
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
        }
        public void DeleteStockOutListMaterial(String 單號 = "", String 序號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";

                queryString = "Delete from dbo.StockOutListMaterial where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertStockOutListMaterial} " + queryString);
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
        }
        public void DeleteStockOutList(String 單號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";


                queryString = "Delete from dbo.StockOutList where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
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
        }
        public Boolean InsertStockOutListMaterial(String 單號, String 序號, String 物料編號, 
            String 物料品名, int 總數量,   String 管制碼, String 備註)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockOutListMaterial " +
                "([單號],[序號], [物料編號],[物料品名],[總數量],[管制碼],[備註]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,@DbData5, @DbData6)");

                String[] list = new string[] { 單號, 序號, 物料編號, 物料品名, 總數量.ToString(), 管制碼, 備註 };

                DbConnection(_ConnectionString, queryString, list);
                String msg = "";
                for (int i = 0; i < list.Length; i++) msg += list[i] + ",";
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString + "  VALUES (" + msg + ")");
                return true;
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
        }

        public DataTable GetStockOutListPallet(String 單號 = "", String  序號="" , 
            String 物料編號 = "", String 位置="", String 入庫編號="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockOutListPallet] WHERE ";

            string condition = "1=1";
            
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(序號) == false) condition += " and 序號='" + 序號 + "' ";
            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";
            if (String.IsNullOrEmpty(位置) == false) condition += " and 位置='" + 位置 + "' ";
            if (String.IsNullOrEmpty(入庫編號)== false) condition += " and 入庫編號='" + 入庫編號 + "' ";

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


        public Boolean InsertStockOutListPallet(String 單號, String 序號, String 次序號, 
            String 出庫編號, 
            String 入庫編號, 
            String 物料編號, String 物料品名,
            String 位置, String 單位, int 數量, int 板數,
            String 棧板類型 , String 租賃棧板, 
            String 客戶編號, String 合約編號, String 合約明細名稱,
            String 入庫日期, String 收貨日期, 
            String 有效期限,  
            String 管制碼, String 說明, String 狀態, 
            String 出庫日期)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockOutListPallet " +
                "([單號],[序號],[次序號],[出庫編號],[入庫編號],[物料編號],[物料品名],[位置],[單位],[數量],[板數],[棧板類型],[租賃棧板],[客戶編號],[合約編號],[合約明細名稱],[入庫日期],[收貨日期],[有效期限],[管制碼],[說明], [狀態],[出庫日期]  ) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4, @DbData5,@DbData6, @DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15,@DbData16,@DbData17,@DbData18,@DbData19, @DbData20, @DbData21,@DbData22)");

                String[] list = new string[] { 單號, 序號, 次序號, 出庫編號,入庫編號,物料編號, 物料品名, 
                    位置, 單位, 數量.ToString(), 板數.ToString(), 
                    棧板類型, 租賃棧板, 客戶編號, 合約編號, 合約明細名稱,
                    入庫日期,收貨日期,
                    有效期限, 管制碼, 說明,狀態,出庫日期 }; 
                DbConnection(_ConnectionString, queryString, list);

                String msg = ""; 
                for (int i=0; i<list.Length; i++)  msg += list[i] + ",";                  
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString + "  VALUES (" + msg + ")"); 
                           
                return true;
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
        }

    }
}
