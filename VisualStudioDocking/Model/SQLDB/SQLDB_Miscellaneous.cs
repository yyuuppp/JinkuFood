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
        
        #region MiscellaneousItemName
        public Boolean DeleteMiscellaneousItemName(String 雜項編號 = "", String 雜項名稱 = "")
        {
            string _ConnectionString = Constr();
            string condition = " 1 = 1 ";
            if (!String.IsNullOrEmpty(雜項編號)) condition += " AND 雜項編號=@DbData0";
            if (!String.IsNullOrEmpty(雜項名稱)) condition += " AND 雜項名稱=@DbData1";
            string queryString =
                "Delete FROM dbo.MiscellaneousItemName  WHERE " + condition;
             

            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { 雜項編號, 雜項名稱 });
                LogWriter.WriteTraceLog("{DeleteMiscellaneousItemName} " + queryString + "[" + 雜項編號 + "," + 雜項名稱 + "]");
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            if (dt == null) return false;
            if (dt.Rows.Count > 0) return true;
            else return false;
        }
        public DataTable GetMiscellaneousItemName(String 雜項編號 = "", String 雜項名稱 = "")
        {
            string _ConnectionString = Constr();
            string condition = " 1 = 1 ";
            if (!String.IsNullOrEmpty(雜項編號)) condition += "  AND 雜項編號=@DbData0";
            if (!String.IsNullOrEmpty(雜項名稱)) condition += "  AND 雜項名稱=@DbData1";
            string queryString =
                "SELECT  * FROM dbo.MiscellaneousItemName  WHERE " + condition + " Order by 雜項編號 ASC ";
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { 雜項編號, 雜項名稱 });
                return dt; 
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return null; 
        }
        public Boolean UpdateMiscellaneousItemName(String 雜項編號 = "", String 雜項名稱 = "")
        {
            string _ConnectionString = Constr();
            string condition = " 1 = 1 ";
          
            string queryString =
                "UPDATE dbo.MiscellaneousItemName SET 雜項名稱= @DbData1 WHERE 雜項編號=@DbData0";
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { 雜項編號, 雜項名稱 });
                LogWriter.WriteTraceLog("{UpdateMiscellaneousItemName} " + queryString + "[" + 雜項編號 + "," +  雜項名稱 + "]");

                return true; 
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            
        }
        public Boolean CheckMiscellaneousItemNameExists(String 雜項編號 = "", String 雜項名稱="")
        {

            string _ConnectionString = Constr();
            string condition = " 1 = 1 ";
            if (!String.IsNullOrEmpty(雜項編號)) condition += "  AND 雜項編號=@DbData0";
            if (!String.IsNullOrEmpty(雜項名稱)) condition += "  AND 雜項名稱=@DbData1";
            string queryString =
                "SELECT  * FROM dbo.MiscellaneousItemName  WHERE " + condition;
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { 雜項編號, 雜項名稱 });

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            if (dt == null) return false;
            if (dt.Rows.Count > 0) return true;
            else return false;

        }
        public Boolean InsertMiscellaneousItemName(String 雜項編號,  String 雜項名稱)
        {

            
            string _ConnectionString = Constr();
            String condition = "1=1  ";



            //12 fields 
            string SqlData = string.Format("INSERT INTO MiscellaneousItemName ([雜項編號], [雜項名稱]) VALUES(@DbData0, @DbData1)");
            
            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 雜項編號, 雜項名稱 });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertMiscellaneousItemName} " + SqlData + "[" + 雜項編號 + "," +  雜項名稱 + "]");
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

        #endregion MiscellaneousItemName 

        #region 雜項單合約

        public DataTable GetMiscellaneousListContract(String 合約單號 = "", String 客戶編號="", String 狀態="")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            String table  = "MiscellaneousListContract";
           

            //12 fields 
            if (!String.IsNullOrEmpty(合約單號)) condition += "AND 合約單號='" + 合約單號 + "'";
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(狀態)) condition += "AND 狀態='" + 狀態 + "'";

            string SqlData = string.Format("Select * from " + table +  " Where " + condition); 

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetMiscellaneousListContract} " + SqlData);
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

        public Boolean InsertMiscellaneousListContract(
            String 合約單號, String 狀態, 
            String 業務人員, 
            String 聯絡人, String 聯絡人電話,String 聯絡人地址, String 客戶編號, String 客戶名,
            String 合約起始日, String 合約結束日, 
            String 備註 ) //mode =0 : Tmp 1:normal 2:History 
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";
            String table =   "MiscellaneousListContract";
            

            //12 fields 
            string SqlData = string.Format("INSERT INTO  " + table + " " +
                    "([合約單號], [狀態], [業務人員],[聯絡人],[聯絡人電話],[聯絡人地址],[客戶編號],[客戶名],[合約起始日],[合約結束日], [備註] ) VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10  )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 合約單號, 狀態, 業務人員, 聯絡人,聯絡人電話, 聯絡人地址, 客戶編號, 客戶名, 合約起始日, 合約結束日,  備註  });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{" + table + "} " + SqlData + " VALUES (N'" + 合約單號 +   "',N'" + 業務人員 + "',N'" + 聯絡人 +  "',N'" + 聯絡人電話 + "',N'" + 聯絡人地址 + "',N'" + 客戶編號 + "',N'" + 客戶名 + "',N'" + 備註 +    "')");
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

        public Boolean DeleteMiscellaneousListContract(String 合約單號) //0:edited 1:normal 2:history
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            String table = "MiscellaneousListContract";
           
            try
            {
                SqlData = string.Format("Delete from " + table + "  where 合約單號='" + 合約單號 + "'" );
                DbConnection(_ConnectionString, SqlData, new string[] {   });                
                LogWriter.WriteTraceLog("{DeleteMiscellaneousListContract} " + SqlData );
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
        public Boolean UpdateMiscellaneousListContract(
           String 合約單號,
           String 業務人員="", Boolean on業務人員 = false,
           String 聯絡人="", Boolean on聯絡人 = false, String 聯絡人電話="", Boolean on聯絡人電話 = false, 
           String 聯絡人地址="", Boolean on聯絡人地址 = false, String 客戶名="", Boolean on客戶名 = false, 
           String 備註="", Boolean on備註 = false )
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            String setString = " SET 合約單號=@DbData0";           
            if (on業務人員) setString += ",業務人員=@DbData1";
            if (on聯絡人) setString += ",聯絡人=@DbData2";
            if (on聯絡人電話) setString += ",聯絡人電話=@DbData3";
            if (on聯絡人地址) setString += ",聯絡人地址=@DbData4";
            if (on客戶名) setString += ",客戶名=@DbData5";
            if (on備註) setString += ",備註=@DbData6";
             

            //12 fields 
            string SqlData = string.Format("Update MiscellaneousListContract " + setString + " Where 合約單號=@DbData0");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 合約單號,   業務人員, 聯絡人, 聯絡人電話, 聯絡人地址, 客戶名, 備註  });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{UpdateMiscellaneousListContract} " + SqlData + " VALUES (N'" + 合約單號 + "',N'" + 業務人員 + "',N'" + 聯絡人 + "',N'" + 聯絡人電話 + "',N'" + 聯絡人地址 + "',N'" + 客戶名 + "',N'" + 備註   + "')");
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

        #endregion  雜項單合約


        #region 雜項單合約細項 

        public DataTable GetMiscellaneousListDetailsContract(String 合約單號 = "", String 客戶編號="", String 雜項編號="" )
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //客戶編號
            if (!String.IsNullOrEmpty(合約單號)) condition += "AND 合約單號='" + 合約單號 + "'";
            if (!String.IsNullOrEmpty(雜項編號)) condition += "AND 雜項編號='" + 雜項編號 + "'";
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
           
            string SqlData = string.Format("Select * from MiscellaneousListDetailsContract Where " + condition);
 
            DataTable dt = null; 

            try
            {

                dt = DbConnection(_ConnectionString, SqlData, new string[] {   });
                
                LogWriter.WriteTraceLog("{GetMiscellaneousListDetailsContract} " + SqlData );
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
        public Boolean insertMiscellaneousListDetailsContract(String 合約單號, String 客戶編號,   String 雜項編號, String 雜項名稱,   decimal 單價  )
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO MiscellaneousListDetailsContract " +
                    "([合約單號],[客戶編號], [雜項編號],[雜項名稱] ,[單價] ) VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4  )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 合約單號, 客戶編號,   雜項編號, 雜項名稱,  單價.ToString()});
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{insertMiscellaneousListDetailsContract} " + SqlData + " VALUES (N'" + 合約單號   + "," + 雜項編號 + ",N'" + 雜項名稱 +   "," + 單價 + ","   + ")");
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

        public Boolean DeleteMiscellaneousListDetailsContract(String 合約單號 = "",  String 雜項編號="")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = ""; 
            try
            {
                if (!String.IsNullOrEmpty(合約單號)) condition += " AND 合約單號='" + 合約單號 + "'";
               
                if (!String.IsNullOrEmpty(雜項編號)) condition += " AND 雜項編號='" + 雜項編號 + "'";

                SqlData = string.Format("Delete from MiscellaneousListDetailsContract  where " + condition );
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteMiscellaneousListDetailsContract} " + SqlData);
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

        /*
        public Boolean UpdateMiscellaneousListDetailsContract(String 合約單號, String 雜項編號, String 數量 = "" )
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            String setString = " SET 數量=@DbData2";
           
            //12 fields 
            string SqlData = string.Format("Update MiscellaneousList " + setString + " Where 合約單號=@DbData0 And 雜項編號=@DbData1");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 合約單號, 雜項編號, 數量  });
                
                LogWriter.WriteTraceLog("{UpdateMiscellaneousListDetailsContract} " + SqlData + " VALUES (N'" + 合約單號 + "',N'" + 雜項編號 + "',N'" + 數量 +"')");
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
        } */
        #endregion 雜項單合約細項


        #region 雜項單建立 
        public DataTable GetMiscellaneousListOrdersNotLike狀態(String 單號 = "", String 客戶編號 = "", String 狀態 = "",
          int 雜項編號 = 0, String 記帳日期起 = "", String 記帳日期迄 = "")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(單號)) condition += "AND 單號='" + 單號 + "'";
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(狀態)) condition += "AND 狀態 not like '" + 狀態 + "'";
            if (雜項編號 != 0) condition += "AND 雜項編號=" + 雜項編號 + "";
            if (!String.IsNullOrEmpty(記帳日期起)) condition += "AND 記帳日期>='" + 記帳日期起 + "'";
            if (!String.IsNullOrEmpty(記帳日期迄)) condition += "AND 記帳日期<='" + 記帳日期迄 + "'";
            string SqlData = string.Format("Select * from MiscellaneousListOrders Where " + condition);

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetMiscellaneousListOrders} " + SqlData);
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
        public DataTable GetMiscellaneousListOrders(String 單號 = "", String 客戶編號 = "" , String 狀態= "" , 
            int 雜項編號 = 0, String 記帳日期起="", String 記帳日期迄="")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(單號)) condition += "AND 單號='" + 單號 + "'";
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(狀態)) condition += "AND 狀態='" + 狀態 + "'";
            if (雜項編號 != 0) condition += "AND 雜項編號=" + 雜項編號 + "";
            if (!String.IsNullOrEmpty(記帳日期起)) condition += "AND 記帳日期>='" + 記帳日期起 + "'";
            if (!String.IsNullOrEmpty(記帳日期迄)) condition += "AND 記帳日期<='" + 記帳日期迄 + "'";
            string SqlData = string.Format("Select * from MiscellaneousListOrders Where " + condition);

            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{GetMiscellaneousListOrders} " + SqlData);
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

        public Boolean insertMiscellaneousListOrders(String 單號,  String 狀態, String 客戶編號,  String 客戶名, String 雜項合約單號, String 雜項編號, String 雜項名稱, int 數量, decimal 單價, decimal 總金額, String 記帳日期)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            string SqlData = string.Format("INSERT INTO MiscellaneousListOrders " +
                    "([單號],[狀態],[客戶編號],[客戶名],[雜項合約單號],[雜項編號],[雜項名稱],[數量],[單價],[總金額],[記帳日期] ) VALUES(@DbData0,@DbData1,@DbData2,@DbData3,@DbData4,@DbData5,@DbData6,@DbData7,@DbData8,@DbData9,@DbData10 )");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 單號, 狀態,客戶編號, 客戶名, 雜項合約單號, 雜項編號, 雜項名稱, 數量.ToString(),  單價.ToString(), 總金額.ToString(), 記帳日期 });
                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{insertMiscellaneousListOrders} " + SqlData + " VALUES (N'" + 單號 + "','" + 狀態 + "','" + 客戶編號 + "','" + 客戶名 + "','" + 雜項合約單號 + "','" + 雜項編號 + "',N'" + 雜項名稱 + "'," + 數量 + "," + 單價 + "," + 總金額 + "," + 記帳日期 + ")");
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

        public Boolean DeleteMiscellaneousListOrders(String 單號 = "",   String 雜項編號 = "")
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            string SqlData = "";
            try
            {
                if (!String.IsNullOrEmpty(單號)) condition += " AND 單號='" + 單號 + "'";               
                if (!String.IsNullOrEmpty(雜項編號)) condition += " AND 雜項編號='" + 雜項編號 + "'";

                SqlData = string.Format("Delete from MiscellaneousListOrders where " + condition);
                DbConnection(_ConnectionString, SqlData, new string[] { });
                LogWriter.WriteTraceLog("{DeleteMiscellaneousListOrders} " + SqlData);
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

      
        //0: Tmp 1:normal 2: history 
        public Boolean UpdateMiscellaneousListContract狀態(String 合約單號, String 狀態)
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";
            String table = "MiscellaneousListContract";
            String setString = " SET 狀態='" + 狀態 + "'" ;
             

            //12 fields 
            string SqlData = string.Format("Update  " + table +   " SET 狀態='" + 狀態 + "'"  + " Where 合約單號='" + 合約單號 + "'" );

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { });

                LogWriter.WriteTraceLog("{UpdateMiscellaneousListDetails狀態} " + SqlData + " VALUES (N'" + 合約單號 + "',N'" + 狀態 + "')");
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

        public Boolean UpdateMiscellaneousListOrders狀態(String 單號, String 狀態 )
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            String setString = " SET 狀態=@DbData１";

            //12 fields 
            string SqlData = string.Format("Update MiscellaneousListOrders " + setString + " Where 單號=@DbData0 ");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 單號, 狀態});

                LogWriter.WriteTraceLog("{UpdateMiscellaneousListDetails狀態} " + SqlData + " VALUES (N'" + 單號 + "',N'" + 狀態 + "')");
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
        public Boolean UpdateMiscellaneousListOrders(String 單號, String 雜項編號, String 數量 = "")
        {

            string _ConnectionString = Constr();
            String condition = "1=1  ";

            String setString = " SET 數量=@DbData2";

            //12 fields 
            string SqlData = string.Format("Update MiscellaneousListOrders " + setString + " Where 單號=@DbData0 And 雜項編號=@DbData1");

            try
            {
                DbConnection(_ConnectionString, SqlData, new string[] { 單號, 雜項編號, 數量 });

                LogWriter.WriteTraceLog("{UpdateMiscellaneousListDetails} " + SqlData + " VALUES (N'" + 單號 + "',N'" + 雜項編號 + "',N'" + 數量 + "')");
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
        
        //public Boolean MoveToMiscellaneousListOrdersHistory(String 單號)
        //{
        //    string _ConnectionString = Constr();           
        //    String queryString = @"INSERT dbo.MiscellaneousListOrdersHistory " +
        //                       "SELECT * FROM dbo.MiscellaneousListOrders " +
        //                       "WHERE 單號='" + 單號 + "'";

        //    try
        //    {
        //        DbConnection(_ConnectionString, queryString, new string[] {   });

        //        LogWriter.WriteTraceLog("{MoveToMiscellaneousListOrdersHistory} " + queryString);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
        //    }

        //}
        ////mode 0: tmp 1: normal 2:history 
        //public Boolean MoveToMiscellaneousListContract(String 合約單號, int mode)
        //{
        //    string _ConnectionString = Constr();
        //    String queryString = "";

        //    if (mode ==0)
        //        queryString = @"INSERT dbo.MiscellaneousListContract " +
        //                       "SELECT * FROM dbo.MiscellaneousListContractTmp " +
        //                       "WHERE 合約單號='" + 合約單號 + "'";
        //    else if (mode ==1)
        //        queryString = @"INSERT dbo.MiscellaneousListContractHistory " +
        //                     "SELECT * FROM dbo.MiscellaneousListContract " +
        //                     "WHERE 合約單號='" + 合約單號 + "'";
        //    try
        //    {
        //        DbConnection(_ConnectionString, queryString, new string[] { });

        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "} " + queryString);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
        //    }

        //}
        
     
        //public DataTable GetMiscellaneousListOrdersHistory(String 單號 = "", String 客戶編號 = "", String 狀態 = "", int 雜項編號 = 0)
        //{
        //    string _ConnectionString = Constr();
        //    String condition = "1=1  ";

        //    //12 fields 
        //    if (!String.IsNullOrEmpty(單號)) condition += "AND 單號='" + 單號 + "'";
        //    if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
        //    if (!String.IsNullOrEmpty(狀態)) condition += "AND 狀態='" + 狀態 + "'";
        //    if (雜項編號 != 0) condition += "AND 雜項編號=" + 雜項編號 + "";

        //    string SqlData = string.Format("Select * from MiscellaneousListOrdersHistory Where " + condition);

        //    DataTable dt = null;

        //    try
        //    {
        //        dt = DbConnection(_ConnectionString, SqlData, new string[] { });
        //        LogWriter.WriteTraceLog("{GetMiscellaneousListOrdersHistory} " + SqlData);
        //        return dt;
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
        #endregion
    }
}
