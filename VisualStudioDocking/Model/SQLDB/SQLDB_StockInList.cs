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
       

       public void UpdateStockInListPalletStatus(String 單號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInListPallet] Set 狀態='" + 狀態 + "' WHERE 單號='" + 單號 + "'";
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
        public void UpdateStockInListMaterial(String 單號, int 舊序號, int 新序號)
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInListMaterial] Set 序號=" + 新序號 + " WHERE 單號='" + 單號 + "' AND 序號=" + 舊序號;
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

        public void UpdateStockInListPallet(String 單號, int 舊序號, int 新序號)
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInListPallet] Set 序號=" + 新序號 + " WHERE 單號='" + 單號 + "' AND 序號=" + 舊序號;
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
        public void UpdateStockOutListMaterial(String 單號, int 舊序號, int 新序號)
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutListMaterial] Set 序號=" + 新序號 + " WHERE 單號='" + 單號 + "' AND 序號=" + 舊序號;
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

        public void UpdateStockOutListPallet(String 單號, int 舊序號, int 新序號)
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockOutListPallet] Set 序號=" + 新序號 + " WHERE 單號='" + 單號 + "' AND 序號=" + 舊序號;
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
        public void UpdateStockInListPallet入庫日期(String 單號 = "", String 入庫日期 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInListPallet] Set 入庫日期='" + 入庫日期 + "' WHERE 單號='" + 單號 + "'";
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

        public void UpdateStockInListStatus(String 單號 = "", String 狀態="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" UPDATE  [dbo].[StockInList] Set 狀態='" + 狀態 + "' WHERE 單號='" +  單號 + "'"  ;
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
        public DataTable GetStockInListMaterial(String 單號 = "", String 物料編號="", String 序號="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInListMaterial] WHERE ";

            string condition = "1=1";
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";
            if (String.IsNullOrEmpty(序號) == false) condition += " and 序號='" + 序號 + "' ";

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

        public DataTable GetStockInList( String 單號 = "", String 客戶編號 = "", String 狀態 = "")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInList] WHERE ";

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

        public Boolean InsertStockInList(String 單號, String 客戶編號, String 客戶名稱, String 合約編號,
           String 創建人員, String 收貨日期, String 入庫日期, String 狀態, String 備註)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockInList " +
                "([單號],[客戶編號],[客戶名稱],[合約編號],[創建人員],[收貨日期],[入庫日期], [狀態], [備註],[LockKey],[LockTime]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,  @DbData5, @DbData6, @DbData7,@DbData8, @DbData9, @DbData10  )");

                bool LockKey = false;
                string lockKeyValue = LockKey ? "1" : "0";
                DateTime LockTime = DateTime.Now;

                String[] list = new string[] { 單號, 客戶編號, 客戶名稱, 合約編號, 創建人員, 收貨日期, 入庫日期, 狀態, 備註,
                    lockKeyValue,
                    LockTime.ToString("yyyy-MM-dd HH:mm:ss") };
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
        
        /*
        public void RearrangeStockInPalletTemplate(String 單號, String 序號)
        {
            try
            {
                DataTable dtTmp = GetStockInPalletTemplate(單號, 序號);
                int count = dtTmp.Rows.Count;
                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    String 次序號 = dtTmp.Rows[i]["次序號"].ToString();
                    UpdateStockInPalletTemplate(單號, 序號, 次序號, (i + 1).ToString());
                }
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


        public void RearrangeStockInMaterialTemplate(String 單號)
        {
            try
            {
                DataTable dtTmp = GetStockInMaterialTemplate();
                int count = dtTmp.Rows.Count;
                for (int i = 0; i < dtTmp.Rows.Count; i++)
                {
                    String 序號 = dtTmp.Rows[i]["序號"].ToString();
                    UpdateStockInMaterialTemplate(單號, 序號, (i + 1).ToString());
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}"  );
            }
        }
        public void UpdateStockInPalletTemplate(String 單號, String 序號, String 次序號, String 新次序號)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";
                if (!String.IsNullOrEmpty(次序號)) condition += " AND 次序號='" + 次序號 + "' ";

                queryString = "Update dbo.StockInPalletTemplate set 新次序號='" + 新次序號 + "'  where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateStockInPalletTemplate} " + queryString);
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
        public void UpdateStockInMaterialTemplate(String 單號, String 序號, String 新序號)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";

                queryString = "Update dbo.StockInMaterialTemplate set 序號='" + 新序號 + "'  where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateStockInMaterialTemplate} " + queryString);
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
        } */
        public void DeleteStockInListPallet(String 單號 = "", String 序號 = "", String 次序號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";
                if (!String.IsNullOrEmpty(次序號)) condition += " AND 次序號='" + 次序號 + "' ";

                queryString = "Delete from dbo.StockInListPallet where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "} " + queryString);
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
        public void DeleteStockInListMaterial(String 單號 = "", String 序號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";
                if (!String.IsNullOrEmpty(序號)) condition += " AND 序號='" + 序號 + "' ";

                queryString = "Delete from dbo.StockInListMaterial where  " + condition;
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "} " + queryString);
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
        public void DeleteStockInList(String 單號 = "")
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                String condition = "1=1";
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "' ";


                queryString = "Delete from dbo.StockInList where  " + condition;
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
        public Boolean InsertStockInListMaterial(String 單號, String 序號, String 物料編號, 
            String 物料品名, int 總數量, int 總板數, String 備註)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockInListMaterial " +
                "([單號],[序號], [物料編號],[物料品名],[總數量],[總板數],[備註]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,@DbData5, @DbData6)");

                String[] list = new string[] { 單號, 序號, 物料編號, 物料品名, 總數量.ToString(), 總板數.ToString(), 備註 };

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

        public DataTable GetStockInListPallet(String 單號 = "", String  序號="" , String 物料編號 = "", String 位置="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = @" SELECT * FROM[dbo].[StockInListPallet] WHERE ";

            string condition = "1=1";
            
            if (String.IsNullOrEmpty(單號) == false) condition += " and 單號='" + 單號 + "' ";
            if (String.IsNullOrEmpty(序號) == false) condition += " and 序號='" + 序號 + "' ";
            if (String.IsNullOrEmpty(物料編號) == false) condition += " and 物料編號='" + 物料編號 + "' ";
            if (String.IsNullOrEmpty(位置) == false) condition += " and 位置='" + 位置 + "' ";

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


        public Boolean InsertStockInListPallet(String 單號, String 序號, String 次序號, 
            String 入庫編號, 
            String 物料編號, String 物料品名,
            String 位置, String 單位, int 數量, 
            String 棧板類型 , String 租賃棧板, 
            String 客戶編號, String 合約編號, String 合約明細名稱,
            String 有效期限, String 製造日期, 
            String 管制碼, String 說明, String 狀態, String 入庫日期, String 到期通知)
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockInListPallet " +
                "([單號],[序號],[次序號],[入庫編號],[物料編號],[物料品名],[位置],[單位],[數量],[棧板類型],[租賃棧板],[客戶編號],[合約編號],[合約明細名稱],[有效期限],[製造日期],[管制碼],[說明], [狀態], [入庫日期],[到期通知]  ) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4, @DbData5,@DbData6, @DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15,@DbData16,@DbData17,@DbData18,@DbData19,@DbData20)");

                String[] list = new string[] { 單號, 序號, 次序號, 入庫編號, 物料編號, 物料品名, 
                    位置, 單位, 數量.ToString(), 
                    棧板類型, 租賃棧板, 客戶編號, 合約編號, 合約明細名稱, 
                    有效期限, 製造日期, 管制碼, 說明,狀態,入庫日期,到期通知 }; 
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
