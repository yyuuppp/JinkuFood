using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public void ExecDailyProcedure產生最後一筆到今日的棧板外租統計表(String 開始日期)
        {
            try
            {
                string _ConnectionString = Constr();
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    conn.Open();

                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("procedure產生到今日的板租統計表", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 3. add parameter to command, which will be passed to the stored procedure
                    cmd.Parameters.Add(new SqlParameter("@開始日期", 開始日期));

                    int rowsAffected = cmd.ExecuteNonQuery();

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
        public void ExecDailyProcedure產生最後一筆到今日的庫存統計表(String 開始日期)
        {
            try
            {
                string _ConnectionString = Constr();
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    conn.Open();

                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("procedure產生到今日的庫存統計表", conn);
                    cmd.CommandTimeout = 60 * 60; //一小時才timeout 
                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 3. add parameter to command, which will be passed to the stored procedure
                    cmd.Parameters.Add(new SqlParameter("@開始日期", 開始日期));

                    int rowsAffected = cmd.ExecuteNonQuery();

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
        public void ExecDailyProcedure產生到今日的30天歷史庫存統計表()
        {
            try
            {
                string _ConnectionString = Constr();
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    conn.Open();

                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("DailyProcedure產生到今日的30天歷史庫存統計表", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 3. add parameter to command, which will be passed to the stored procedure
                    //cmd.Parameters.Add(new SqlParameter("@結存日期", 結存日期));

                    int rowsAffected = cmd.ExecuteNonQuery();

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

        public void ExecProcedureStorageStatistics(string 結存日期) //沒用到此函示
        {
            try
            {
                string _ConnectionString = Constr();
                using (SqlConnection conn = new SqlConnection(_ConnectionString))
                {
                    conn.Open();

                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("Proc庫存統計表", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 3. add parameter to command, which will be passed to the stored procedure
                    cmd.Parameters.Add(new SqlParameter("@結存日期", 結存日期));

                    int rowsAffected = cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" );
            }

        }
        public DataTable GetReprtContractStorage()
        {
            string _ConnectionString = Constr();
            //using (var conn = new SqlConnection(_ConnectionString))
            //using (var command = new SqlCommand("procedure產生到今日的庫存統計表", conn)
            //{
            //    CommandType = CommandType.StoredProcedure
            //})
            //{
            //    conn.Open();
            //    command.ExecuteNonQuery();
            //}
           
            String condition = "1=1  ";         
            condition += " AND 記帳日 = '" + DateTime.Now.ToString("yyyy-MM-dd") + "' ";

            string SqlData = string.Format(
                @"select 客戶編號, 合約編號,  SUM(結存倉租儲位數量) as 倉租數量, SUM(結存貨品數量) as 貨品數量, SUM(結存板租數量) as 板租數量 from dbo.StorageStatistics " +
                  "where  " + condition + " " +
                  "group by 客戶編號,   合約編號 ");

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetStorageStatistics} " + SqlData);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + SqlData);
            }

        }
        
        public DataTable GetStorageStatistics(String 客戶編號 = null, String 合約編號="", String 合約明細名稱="", 
            String 物料編號 = null, DateTime? 記帳日起 = null, DateTime? 記帳日迄 = null, String 物料名稱 = "")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(物料編號)) condition += "AND 物料編號='" + 物料編號 + "'";
            if (!String.IsNullOrEmpty(合約編號)) condition += "AND 合約編號='" + 合約編號 + "'";
            if (!String.IsNullOrEmpty(合約明細名稱)) condition += "AND 合約明細名稱='" + 合約明細名稱 + "'";
            if (!String.IsNullOrEmpty(物料名稱)) condition += " AND 物料名稱 like '%" + 物料名稱 + "%' ";

            if (記帳日起 != null) condition += "AND 記帳日 >='" + 記帳日起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            if (記帳日迄 != null) condition += "AND 記帳日 <='" + 記帳日迄.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            string SqlData = string.Format("Select "  +
                "  CASE  WHEN CONVERT(VARCHAR,  記帳日 ,111)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  記帳日 ,111)   END AS  記帳日  " +
                " , 客戶編號,物料編號,物料名稱,合約編號,合約明細名稱,結存倉租儲位數量 as 倉租數量 , 結存貨品數量 as 貨品數量, 結存板租數量 as 板租數量 " + 
                " , 入庫次數 as 入庫次數,  出庫次數 as 出庫次數  from StorageStatistics Where " + condition);

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetStorageStatistics} " + SqlData);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + SqlData);
            }
        }
        public DataTable GetStorageStatisticsGroupBy物料(String 客戶編號 = null, String 合約編號 = "", String 合約明細名稱 = "", String 物料編號 = null, DateTime? 記帳日起 = null, DateTime? 記帳日迄 = null)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(物料編號)) condition += "AND 物料編號='" + 物料編號 + "'";
            if (!String.IsNullOrEmpty(合約編號)) condition += "AND 合約編號='" + 合約編號 + "'";
            if (!String.IsNullOrEmpty(合約明細名稱)) condition += "AND 合約明細名稱='" + 合約明細名稱 + "'";

            if (記帳日起 != null) condition += "AND 記帳日 >='" + 記帳日起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            if (記帳日迄 != null) condition += "AND 記帳日 <='" + 記帳日迄.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            string SqlData = string.Format("Select " +
                "  CASE  WHEN CONVERT(VARCHAR,  記帳日 ,120)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  記帳日 ,120)   END AS  記帳日  " +
                " , 客戶編號,物料編號,物料名稱 " +
                " , SUM(入庫次數) as 入庫次數,  SUM(出庫次數) as 出庫次數 " +
                " , SUM(入庫板數) as 入庫板數,  SUM(出庫板數) as 出庫板數 " +
                " , SUM(入庫板數半) as 入庫板數半,  SUM(出庫板數半) as 出庫板數半 " +
                " , SUM(入庫貨品數量) as 入庫貨品數量  " +
                " , SUM(出庫貨品數量) as 出庫貨品數量  , SUM(結存倉租儲位數量) as 本日結存板量, SUM(結存貨品數量) as 本日結存數量  from StorageStatistics Where " + condition + " GROUP BY 客戶編號,物料編號,物料名稱,記帳日 ");

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetStorageStatisticsGroupBy物料} " + SqlData);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + SqlData);
            }
        }

        public DataTable getBillingView(String 客戶編號 = null, String 合約編號 = null , DateTime? 記帳日起 = null, DateTime? 記帳日迄 = null)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(合約編號)) condition += "AND 合約編號='" + 合約編號 + "'";

            if (記帳日起 != null) condition += "AND 記帳日 >='" + 記帳日起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            if (記帳日迄 != null) condition += "AND 記帳日 <='" + 記帳日迄.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            string SqlData = string.Format("Select " +
                "  CASE  WHEN CONVERT(VARCHAR,  記帳日 ,120)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  記帳日 ,120)   END AS  記帳日 ,  " +
                "  合約編號, 合約明細名稱,   物料編號,物料名稱, 結存倉租儲位數量 as 倉租數量, 結存貨品數量 as 貨品數量, " + //結存板租數量 as  板租數量, " + 
                " 入庫次數, 出庫次數," +
                " 入庫板數, 入庫板數半, 出庫板數, 出庫板數半,  " + 
                " 入庫貨品數量,出庫貨品數量,  倉租單價, 入庫單價, 出庫單價, "  + //棧板租金,
                " 倉租費用,入庫費用,出庫費用 " + //,板租費用 
                " from BillingView Where " + condition);

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetStorageStatistics} " + SqlData);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + SqlData);
            }
        }
         

    }
}
