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
        //public Boolean UpdateStorageTransactionLog(String 客戶編號, String 入庫編號, int 入庫滿板一板貨品數量, int 出庫滿板一板貨品數量, int 入庫不滿板貨品數量, int 出庫不滿板貨品數量, int 棧板租還 )
        //{
        //    string _ConnectionString = Constr();
        //    string SqlData = " Update StorageTransactionLog set 入庫滿板一板貨品數量=" + 入庫滿板一板貨品數量 + ", 出庫滿板一板貨品數量=" + 出庫滿板一板貨品數量 + ", 入庫不滿板貨品數量="
        //        + 入庫不滿板貨品數量 + ",出庫不滿板貨品數量=" + 出庫不滿板貨品數量 + ",棧板租還=" + 棧板租還 + " where  客戶編號='" + 客戶編號 + "' AND 入庫編號='" + 入庫編號 + "'" ;
        //    try
        //    {
        //        DbConnection(_ConnectionString, SqlData, new string[] { });
        //        int beginIdx = SqlData.IndexOf("VALUES");
        //        if (beginIdx > 0)
        //        {
        //            SqlData = SqlData.Substring(0, beginIdx);
        //        }

        //        LogWriter.WriteTraceLog("{UpdateStorageTransactionLog} " + SqlData + "[" + 客戶編號 + "," + 入庫編號 + ","  + 入庫滿板一板貨品數量 +
        //            "," + 出庫滿板一板貨品數量 + "," + 入庫不滿板貨品數量 + "," + 出庫不滿板貨品數量 + "," + 棧板租還 + "]");
        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + SqlData);
        //    }

        //}
        public Boolean InsertStorageTransactionLog(String 客戶編號, String 入庫編號, String 出庫編號, String 物料編號, String 合約編號, String 合約明細名稱, 
            String 紀錄時間, int 入庫滿板一板貨品數量, int 出庫滿板一板貨品數量, 
            int 入庫不滿板貨品數量, int 出庫不滿板貨品數量, int 棧板租還 , 
            float 倉租單價, float 入庫單價 , float 出庫單價 , int 虛擬出庫滿板貨品數量, int 虛擬入庫滿板貨品數量
            ) //1 0 -1
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO StorageTransactionLog " +
                    "([客戶編號],[入庫編號],[出庫編號],[物料編號],[合約編號],[合約明細名稱],[紀錄時間],[入庫滿板一板貨品數量],[出庫滿板一板貨品數量],[入庫不滿板貨品數量],[出庫不滿板貨品數量],[棧板租還],[倉租單價],[入庫單價],[出庫單價],[虛擬出庫滿板貨品數量],[虛擬入庫滿板貨品數量]) " +
                    " VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15,@DbData16)");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 客戶編號, 入庫編號, 出庫編號, 物料編號, 合約編號, 合約明細名稱, 紀錄時間, 入庫滿板一板貨品數量.ToString(), 出庫滿板一板貨品數量.ToString(), 入庫不滿板貨品數量.ToString(), 出庫不滿板貨品數量.ToString(), 棧板租還.ToString(), 倉租單價.ToString(), 入庫單價.ToString(), 出庫單價.ToString() , 虛擬出庫滿板貨品數量.ToString() , 虛擬入庫滿板貨品數量.ToString() });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{StorageTransactionLog} " + SqlData + "[" + 客戶編號 + "," + 物料編號+ ","  + 合約編號 + "," + 合約明細名稱 + "," +  紀錄時間 + "," + 入庫滿板一板貨品數量 + 
                    "," + 出庫滿板一板貨品數量 +  "," + 入庫不滿板貨品數量 + "," + 出庫不滿板貨品數量 + "," + 棧板租還 + ","  + 倉租單價 + "," + 入庫單價 + "," +  出庫單價 +  "]" );
                return true;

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

        public DataTable GetStorageTransactionLog(String 客戶編號 = "", String 物料編號="", String 入庫編號="", String 紀錄時間="")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(物料編號)) condition += "AND 物料編號='" + 物料編號 + "'";
            if (!String.IsNullOrEmpty(入庫編號)) condition += "AND 入庫編號='" + 入庫編號 + "'";
            if (!String.IsNullOrEmpty(紀錄時間)) condition += "AND 紀錄時間='" + 紀錄時間 + "'";

            string SqlData = string.Format("Select * from StorageTransactionLog Where " + condition);

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetStorageTransactionLog} " + SqlData);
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

        //此函式備而不用
        public Boolean DeleteStorageTransactionLog(String 客戶編號 = "", String 物料編號 = "" , String 入庫編號 = "" , String 紀錄時間="", String 出庫編號="" )
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(物料編號)) condition += " AND 物料編號='" + 物料編號 + "'";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " AND 入庫編號='" + 入庫編號 + "'";
            if (!String.IsNullOrEmpty(紀錄時間)) condition += " AND 紀錄時間='" + 紀錄時間 + "'";
            if (!String.IsNullOrEmpty(出庫編號)) condition += " AND 出庫編號='" + 出庫編號 + "'";

            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from StorageTransactionLog  Where " + condition);
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteStorageTransactionLog} " + SqlData);
                return true;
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
        public Boolean UpdateStorageTransactionLog(String 入庫編號, String 紀錄時間, int 租賃棧板) //只有入庫會用到此func 
        {

            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " AND 入庫編號='" + 入庫編號 + "'";
            if (!String.IsNullOrEmpty(紀錄時間)) condition += " AND 紀錄時間='" + 紀錄時間 + "'";

            //12 fields 
            string SqlData = string.Format("Update StorageTransactionLog SET 棧板租還 = " + 租賃棧板 + " where " + condition);

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{UpdateStorageTransactionLog} " + SqlData);
                return true;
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
       
        //入庫使用 
        public Boolean UpdateStorageTransactionLog入庫數量(String 入庫編號, String 紀錄時間, String 入庫滿板一板貨品數量, String 入庫不滿板貨品數量)
        {

            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " AND 入庫編號='" + 入庫編號 + "'";
            if (!String.IsNullOrEmpty(紀錄時間)) condition += " AND 紀錄時間='" + 紀錄時間 + "'";

            //12 fields 
            string SqlData = string.Format("Update StorageTransactionLog SET 入庫滿板一板貨品數量 = " + 入庫滿板一板貨品數量 + " , 入庫不滿板貨品數量 = " + 入庫不滿板貨品數量 + " where " + condition );

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] {  });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{UpdateStorageTransactionLog} " + SqlData );
                return true;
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
        public Boolean UpdateStorageTransactionLog出庫數量(String 出庫編號, String 入庫編號, String 紀錄時間, String 出庫滿板一板貨品數量, String 出庫不滿板貨品數量, String 棧板租還)
        {

            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(出庫編號)) condition += " AND 出庫編號='" + 出庫編號 + "'";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " AND 入庫編號='" + 入庫編號 + "'";
            if (!String.IsNullOrEmpty(紀錄時間)) condition += " AND 紀錄時間='" + 紀錄時間 + "'";
          

            //12 fields 
            string SqlData = string.Format("Update StorageTransactionLog SET 出庫滿板一板貨品數量 = " + 出庫滿板一板貨品數量 + ", 出庫不滿板貨品數量="+ 出庫不滿板貨品數量 + ",棧板租還=" + 棧板租還 +  " where " + condition);

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{UpdateStorageTransactionLog} " + SqlData);
                return true;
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
