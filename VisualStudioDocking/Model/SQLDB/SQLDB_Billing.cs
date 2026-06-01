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
        public DataTable GetBillingListDetails_Mis(String 結帳單號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += " and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = "SELECT  * FROM dbo.BillingListDetails_Mis where " + condition;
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
        public DataTable GetBillingListDetails_Rent(String 結帳單號 = "" )
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += "and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = ""; // "SELECT  * FROM dbo.BillingListDetails_Rent where " + condition;
            queryString = @" SELECT[結帳單號]
                      ,CASE WHEN CONVERT(VARCHAR, 記帳日期, 120)  like '1900%' THEN '' ELSE CONVERT(VARCHAR, 記帳日期 ,120)   END AS  記帳日期
                       ,[合約明細名稱]
                        ,[物料編號]
                        ,[物料名稱]
                        ,[倉租數量]
                        ,[貨品數量]
                        ,[板租數量]
                        ,[入庫次數]
                        ,[出庫次數]
                        ,[入庫貨品數量]
                        ,[出庫貨品數量]
                        ,[板租單價]
                        ,[板租費用]
                        ,[倉租單價]
                        ,[倉租費用]
                        ,[入庫單價]
                        ,[入庫費用]
                        ,[出庫單價]
                        ,[出庫費用]
                        FROM[dbo].[BillingListDetails_Rent]
                       where  " + condition  ;


            queryString = " SELECT * FROM   [dbo].[BillingListDetails_Rent]  WHERE  " + condition  ;
            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                return d;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                //throw ex;
            }

            return d;
        }
        public DataTable GetBillingListDetails_PalletRent(String 結帳單號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += "and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = "";  
            queryString = @" SELECT[結帳單號]
                      ,CASE WHEN CONVERT(VARCHAR, 記帳日期, 120)  like '1900%' THEN '' ELSE CONVERT(VARCHAR, 記帳日期 ,120)   END AS  記帳日期
                        ,[客戶編號]
                        ,[當日外租板數] 
                        ,[當日歸還板數]
                        ,[結存外租板數]
                        ,[結存內租板數]
                        ,[結存總租賃板數]
                        ,[板租單價]
                        ,[板租費用]
                        FROM[dbo].[BillingListDetails_PalletRent]
                       where  " + condition;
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
        public DataTable GetBillingList(String 結帳單號="", String 客戶編號="", String 狀態 = "", String 結帳日起="", String 結帳日迄="")
        {

            string _ConnectionString = Constr();
            DataTable dt = null;
            String condition = "1=1  ";
            if (!string.IsNullOrEmpty(結帳單號)) condition += " AND 結帳單號='" + 結帳單號 + "'";
            if (!string.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 + "'";
            if (!string.IsNullOrEmpty(結帳日起)) condition += " AND 結帳日起>='" + 結帳日起 + "'";
            if (!string.IsNullOrEmpty(結帳日迄)) condition += " AND 結帳日迄<='" + 結帳日迄 + "'";
            if (!string.IsNullOrEmpty(狀態)) condition += " AND 收款狀態='" + 狀態 + "'";


            //12 fields 
            string SqlData = " select 結帳單號, "+
                "  CASE WHEN CONVERT(VARCHAR, 建單日期, 120)  like '1900%' THEN '' ELSE CONVERT(VARCHAR, 建單日期 ,120)   END AS  建單日期 , " + 
                "  CASE  WHEN CONVERT(VARCHAR,  結帳日起 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  結帳日起 ,23)   END AS   結帳日起 , " +  //23只有日期 沒有時間
                "  CASE  WHEN CONVERT(VARCHAR,  結帳日迄 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  結帳日迄 ,23)   END AS   結帳日迄 , " +  //23只有日期 沒有時間
                " 客戶編號, 客戶簡稱, 合約編號, 貨幣編號, 發票號碼, 收款狀態, 倉租總額, 出入庫總額, 板租總額, 雜項總額, 總金額 ,備註  " + 
                "  from BillingList where " + condition;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] {  });                
                LogWriter.WriteTraceLog("{GetBillingList} " + SqlData );
                return dt; 
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            
        }

        public Boolean UpdateBillingList狀態(String 結帳單號, String 收款狀態)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("Update BillingList " +
                " SET 收款狀態='" + 收款狀態 + "' WHERE 結帳單號='" + 結帳單號 + "'");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{UpdateBillingList狀態} " + SqlData);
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
        public Boolean UpdateBillingList(
             String 結帳單號, String 結帳日起, String 結帳日迄, String 客戶編號, String 客戶簡稱, 
             String 合約編號, String 貨幣編號, String 發票號碼, String 收款狀態, 
             decimal 倉租總額, decimal 出入庫總額, decimal 板租總額, decimal 雜項總額, decimal 總金額, 
             String 備註)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("Update BillingList " +
                " SET 結帳日起='" + 結帳日起 + "', 結帳日迄='" + 結帳日迄 + "', 客戶編號='" + 客戶編號 + "' , " + 
                " 客戶簡稱='" + 客戶簡稱 + "', 合約編號='" + 合約編號 + "', 貨幣編號='" + 貨幣編號 + "', " +
                " 發票號碼='" + 發票號碼 + "', 收款狀態='" + 收款狀態 + "', 倉租總額=" + 倉租總額 + ","  +
                " 出入庫總額=" + 出入庫總額  + ", 板租總額=" + 板租總額 + ", 雜項總額=" + 雜項總額 + ", " +
                " 總金額=" + 總金額 + ", " + 
                " 備註='" + 備註 + "' WHERE 結帳單號='" + 結帳單號 + "'" );

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] {   });               
                LogWriter.WriteTraceLog("{UpdateBillingList} " + SqlData  );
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
        public Boolean InsertBillingList(
             String 結帳單號, String 建單日期, String 結帳日起, String 結帳日迄, String 客戶編號, String 客戶簡稱, String 合約編號, 
             String 貨幣編號, String 發票號碼, String 收款狀態,
             decimal 倉租總額, decimal 出入庫總額, decimal 板租總額, decimal 雜項總額, decimal 總金額,
             String 備註)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO BillingList " +
                    "([結帳單號],[建單日期],[結帳日起],[結帳日迄],[客戶編號],[客戶簡稱],[合約編號],[貨幣編號],[發票號碼],[收款狀態],[倉租總額],[出入庫總額],[板租總額],[雜項總額],[總金額],[備註]) VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15)");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 結帳單號, 建單日期, 結帳日起, 結帳日迄, 客戶編號, 客戶簡稱, 合約編號, 貨幣編號, 發票號碼, 收款狀態, 倉租總額.ToString(), 出入庫總額.ToString(), 板租總額.ToString(), 雜項總額.ToString(), 總金額.ToString(), 備註 });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertBillingList} " + SqlData + " VALUES (N'" + 結帳單號 + "',N'" + 建單日期 + "',N'" + 結帳日起 + "',N'" + 結帳日迄 + "',N'" + 客戶編號 + "',N'" + 客戶簡稱 + "',N'" + 合約編號 + "',N'" + 貨幣編號 + "',N'" + 發票號碼 + "',N'" + 收款狀態 
                    + "','" + 倉租總額 + "','"
                    + "','" + 出入庫總額 + "','"
                    + "','" + 板租總額 + "','"
                    + "','" + 雜項總額 + "','"
                    + "','" + 總金額 + "','"
                    + 備註 + "')");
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

        public Boolean DeleteBillingList(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingList  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteBillingList} " + SqlData);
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
      
        public Boolean BillingListDetails_Mis(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingListDetails_Mis  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteBillingListDetails_Mis} " + SqlData);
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

        #region BillingListDetails_Rent 關於倉租的結帳單  
        
        
        //該結帳單裡面  每天  該合約明細名稱 下的所有物料 的數量與費用 
        public DataTable GetBillingListDetailsRentByContractDetails(String 結帳單號 = "")
        {

            string _ConnectionString = Constr();
            DataTable dt = null;
            String condition = "1=1  ";
            if (!string.IsNullOrEmpty(結帳單號)) condition += " AND 結帳單號='" + 結帳單號 + "'";
            //12 fields 
            string SqlData = " select * " +
                " from BillingListDetailsRentByContractDetails where " + condition;
            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetBillingList} " + SqlData);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

        }
        public Boolean DeleteBillingListDetailsRentByContractDetails(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingListDetailsRentByContractDetails  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{BillingListDetailsRentByContractDetails} " + SqlData);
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
        public Boolean insertBillingListDetailsRentByContractDetails(
           String 結帳單號, String 記帳日期,  String 合約編號,  String 合約明細名稱, // String 物料編號, String 物料名稱,
           int 倉租數量, int 貨品數量, //int 板租數量, 
           int 入庫次數, int 出庫次數,
           int 入庫板數, int 入庫板數半, int 出庫板數, int 出庫板數半,
           int 入庫貨品數量, int 出庫貨品數量,
           //decimal 板租單價, decimal 板租費用,
           decimal 倉租單價, decimal 倉租費用,
           decimal 入庫單價, decimal 入庫費用,
           decimal 出庫單價, decimal 出庫費用)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            
            //12 fields 
            string SqlData = string.Format("INSERT INTO BillingListDetailsRentByContractDetails " +
                    "([結帳單號],[記帳日期],[合約編號],[合約明細名稱],[倉租數量],[貨品數量],[入庫次數],[出庫次數],[入庫板數],[入庫板數半],[出庫板數],[出庫板數半],[入庫貨品數量],[出庫貨品數量], [倉租單價],[倉租費用],[入庫單價],[入庫費用],[出庫單價],[出庫費用]) " + //[物料編號],[物料名稱]
                    " VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15,@DbData16,@DbData17,@DbData18,@DbData19 )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 結帳單號, 記帳日期, 合約編號, 合約明細名稱,  倉租數量.ToString(), 貨品數量.ToString(),  入庫次數.ToString(), 出庫次數.ToString(),
                    入庫板數.ToString(), 入庫板數半.ToString(), 出庫板數.ToString(), 出庫板數半.ToString(),
                    入庫貨品數量.ToString(), 出庫貨品數量.ToString(),  倉租單價.ToString(), 倉租費用.ToString(), 入庫單價.ToString(), 入庫費用.ToString(), 出庫單價.ToString(), 出庫費用.ToString() }); //物料編號, 物料名稱,
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertBillingListDetails_Rent} " + SqlData + " VALUES (N'" + 結帳單號 + "',N'" + 記帳日期 + "',N'" + 合約編號
                    + "',N'" + 合約明細名稱 + "',N'" + 倉租數量 + "',N'" + 貨品數量 +
                    "','" + 倉租單價 + "','" + 倉租費用 + "','" + 入庫單價 + "','" +
                   入庫費用 + "','" + 出庫單價 + "','" + 出庫費用 + "')");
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
        public Boolean InsertBillingListDetails_Rent(
             String 結帳單號, String 記帳日期, String 合約編號,  String 合約明細名稱, String 物料編號, String 物料名稱, 
             int 倉租數量, int 貨品數量,    //int 板租數量,  
             int 入庫次數, int 出庫次數,
             int 入庫板數, int 入庫板數半,
             int 出庫板數, int 出庫板數半,
             int 入庫貨品數量, int 出庫貨品數量 ,
             //decimal 板租單價, decimal 板租費用,
             decimal 倉租單價, decimal 倉租費用,
             decimal 入庫單價, decimal 入庫費用,
             decimal 出庫單價, decimal 出庫費用)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO BillingListDetails_Rent " +
                    "([結帳單號],[記帳日期],[合約編號], [合約明細名稱],[物料編號],[物料名稱],[倉租數量],[貨品數量],[入庫次數],[出庫次數],[入庫板數],[入庫板數半],[出庫板數],[出庫板數半],[入庫貨品數量],[出庫貨品數量],  [倉租單價],[倉租費用],[入庫單價],[入庫費用],[出庫單價],[出庫費用]) " +
                    " VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10,@DbData11,@DbData12,@DbData13,@DbData14,@DbData15,@DbData16,@DbData17,@DbData18,@DbData19,@DbData20,@DbData21 )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 結帳單號, 記帳日期,合約編號, 合約明細名稱, 物料編號, 物料名稱, 倉租數量.ToString(), 貨品數量.ToString(),  入庫次數.ToString(), 出庫次數.ToString(),
                    入庫板數.ToString(), 入庫板數半.ToString(), 出庫板數.ToString(), 出庫板數半.ToString(),
                    入庫貨品數量.ToString(), 出庫貨品數量.ToString(),   倉租單價.ToString(), 倉租費用.ToString(), 入庫單價.ToString(), 入庫費用.ToString(), 出庫單價.ToString(), 出庫費用.ToString() });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertBillingListDetails_Rent} " + SqlData + " VALUES (N'" + 結帳單號 + "',N'" + 記帳日期 + "',N'" + 合約編號 
                    + "',N'" + 合約明細名稱 + "',N'" + 物料編號 + "',N'" + 物料名稱 + "',N'" + 倉租數量 + "',N'" + 貨品數量 + 
                      "','" + 倉租單價 + "','" + 倉租費用 + "','" + 入庫單價 + "','" +
                   入庫費用 + "','" + 出庫單價 + "','" +  出庫費用  + "')");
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
        public Boolean DeleteBillingListDetails_Rent(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingListDetails_Rent  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteBillingListDetails_Rent} " + SqlData);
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
        public Boolean DeleteBillingListDetails_PalletRent(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingListDetails_PalletRent  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteBillingListDetails_Rent} " + SqlData);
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
        #endregion

        public Boolean InsertBillingListDetails_PalletRent(
          String 結帳單號,   String 記帳日期,  
          String 客戶編號, String 當日外租板數, String 當日歸還板數, 
          String 結存外租板數, String 結存內租板數, String 結存總租賃板數, String 板租單價, String 板租費用)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO BillingListDetails_PalletRent " +
                    "([結帳單號],[記帳日期], [客戶編號],[當日外租板數],[當日歸還板數], [結存外租板數],[結存內租板數],[結存總租賃板數],[板租單價],[板租費用]) " +
                    " VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9  )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 結帳單號,  記帳日期, 客戶編號, 當日外租板數, 當日歸還板數, 結存外租板數, 結存內租板數, 結存總租賃板數, 板租單價, 板租費用 });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertBillingListDetails_PalletRent} " + SqlData + " VALUES (N'" + 結帳單號 + "',N'" + 記帳日期 + "',N'" + 客戶編號
                     + "',N'" + 當日外租板數 + "',N'" + 當日歸還板數 
                     + "',N'" + 結存外租板數 + "',N'" + 結存內租板數 + "',N'" + 板租單價 + "',N'" + 板租費用  + "')");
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

        #region 關於雜項單的節帳單 

        public Boolean InsertBillingListDetails_Mis(
           String 結帳單號, String 雜項單號, String 記帳日期, //String 雜項單狀態,
           String 客戶編號, String 客戶名, String 雜項編號, String 雜項名稱, int 數量, decimal 單價, decimal 總金額 )
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO BillingListDetails_Mis " +
                    "([結帳單號],[雜項單號],[記帳日期], [客戶編號],[客戶名],[雜項編號],[雜項名稱],[數量],[單價],[總金額]) " +
                    " VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9 )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 結帳單號, 雜項單號,記帳日期,   客戶編號, 客戶名, 雜項編號, 雜項名稱, 數量.ToString(), 單價.ToString(), 總金額.ToString()});
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertBillingListDetails_Mis} " + SqlData + " VALUES (N'" + 結帳單號 + "',N'" + 雜項單號 + "',N'" + 記帳日期
                     + "',N'" + 客戶編號 + "',N'" + 客戶名 + "',N'" + 雜項編號 + "',N'" + 雜項名稱 +
                    "',N'" + 數量 + "',N'" + 單價 + "','" + 總金額 +  "')");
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
        public Boolean DeleteBillingListDetails_Mis(String 結帳單號)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                SqlData = string.Format("Delete from BillingListDetails_Mis  where 結帳單號='" + 結帳單號 + "'");
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteBillingListDetails_Mis} " + SqlData);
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

        #endregion

    }
}
