using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows;
using System.Data;
using System.ComponentModel;
 
 
using System.Globalization;
using System.Windows.Forms;
using BespokeFusion;
//using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;




namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public virtual DataTable GetFarmerHistoryInfo()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT DISTINCT * FROM dbo.FarmerHistory";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;

        }
        public virtual DataTable GetCompanyHistoryInfo()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT DISTINCT * FROM dbo.CompanyHistory";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
        public virtual DataTable GetCustomerHistoryInfo()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT DISTINCT * FROM dbo.Customeristory";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
        virtual public Boolean CheckCustomerNameExist(String 客戶名)
        {
            string _ConnectionString = Constr();
            string queryString =
                "SELECT  * FROM dbo.Customer  WHERE  客戶名='" + 客戶名 + "'";
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });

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
        virtual public Boolean CheckCompanyNameExist(String 公司名)
        {
            string _ConnectionString = Constr();
            string queryString =
                "SELECT  * FROM dbo.Company  WHERE  公司名='" + 公司名 + "'";
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });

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
        virtual public Boolean CheckFarmerNameExist(String 公司名, String 農戶名)
        {
            string _ConnectionString = Constr();
            string condition = " 1 = 1 ";
            if (!String.IsNullOrEmpty(公司名)) condition += " AND 公司名='" + 公司名 + "'";
            if (!String.IsNullOrEmpty(農戶名)) condition += " AND 農戶名='" + 農戶名 + "'";
            string queryString =
                "SELECT  * FROM dbo.FarmerInfo  WHERE " + condition;
            DataTable dt = null;
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });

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

        public virtual DataTable GetFarmerInfo()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT * FROM dbo.FarmerInfo";

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
        public virtual DataTable GetCompanyInfo()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = "SELECT * FROM dbo.Company";

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
        public virtual DataTable GetCustomerInfo(String 客戶編號="")
        {
            DataTable dt = null;
            String condition = "1=1"; 
            string _ConnectionString = Constr();
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 + "'";  
            string queryString = "SELECT * FROM dbo.Customer Where " + condition ;

            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return dt;
        }
         
        public virtual Boolean InsertCompanyHistory(String 作業,
          String 修改日期,
          String 修改人工號,
          String 公司名)
        {
            string _ConnectionString = Constr();
            string queryString =
                " INSERT INTO  dbo.CompanyHistory " +
                " ([作業],[修改日期],[修改人姓名],[公司名]) VALUES ('" +
                作業 + "','" +
                修改日期 + "','" +
                修改人工號 + "','" +
                公司名 + "'" +
                ")";

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertCompanyHistory} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }

            return true;
        }
        public virtual Boolean InsertFarmerHistory(String 作業,
         String 修改日期,
         String 修改人工號,
         String 農戶名)
        {
            string _ConnectionString = Constr();
            string queryString =
                " INSERT INTO  dbo.FarmerHistory " +
                " ([作業],[修改日期],[修改人姓名],[農戶名]) VALUES ('" +
                作業 + "','" +
                修改日期 + "','" +
                修改人工號 + "','" +
                農戶名 + "'" +
                ")";

            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertFarmerHistory} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }

            return true;
        }
        public virtual Boolean UpdateFarmerInfo(String 公司名, String 農戶名, String 地段, String 電話, String 傳真 )
        {
            if (String.IsNullOrEmpty(農戶名))
            {
                MaterialMessageBox.ShowError("農戶名為空", "錯誤!");
                return false;
            }
            string _ConnectionString = Constr();

            if (農戶名.Contains("'"))
                農戶名 = 農戶名.Replace("'", "''");


            string queryString =
                     "UPDATE FarmerInfo SET "
                     + "農戶名='" + 農戶名 + "',  "
                     + "地段='" + 地段 + "',  "
                     + "電話='" + 電話 + "',  "
                     + "傳真='" + 傳真 + "'  " +
                     " WHERE   " + "農戶名" + "='" + 農戶名 + "' AND 公司名='" + 公司名 + "'";

            
           //Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel, MsgTag.LOG,
           //              "新增 公司名=[" + 公司名 + "],  農戶名=[" + 農戶名 + "] ");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateFarmerInfo} " + queryString);
                return true;

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
        }

        public virtual Boolean UpdateCompanyInfo(String 公司名, String 地址, String 電話, String 傳真 )
        {
            if (String.IsNullOrEmpty(公司名))
            {
                MaterialMessageBox.ShowError("公司名為空", "錯誤!");
                return false;
            }
            string _ConnectionString = Constr();

            if (公司名.Contains("'"))
                公司名 = 公司名.Replace("'", "''");


            string queryString =
                     "UPDATE Company SET "
                     + "公司名='" + 公司名 + "',  "
                     + "地址='" + 地址 + "',  "
                     + "電話='" + 電話 + "',  "
                     + "傳真='" + 傳真 + "'  " +
                     " WHERE   " + "公司名" + "='" + 公司名 + "' ";

            
            //Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel, MsgTag.LOG,
            //             "新增 公司名=[" + 公司名 + "] ");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateCompanyInfo} " + queryString);
                return true;

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
        }
        public virtual Boolean UpdateCustomerInfo(String 客戶編號, String 客戶名, String 聯絡人, 
            String 地址, String 電話, String 傳真, String 統一編號, String 登入帳號, String 登入密碼)
        {
            if (String.IsNullOrEmpty(客戶名))
            {
               MaterialMessageBox.ShowError("客戶名為空", "錯誤!");
                return false;
            }
            string _ConnectionString = Constr();

            if (客戶名.Contains("'"))
                客戶名 = 客戶名.Replace("'", "''");


            string queryString =
                     "UPDATE Customer SET "
                     + "客戶名=N'" + 客戶名 + "',  "
                     + "聯絡人=N'" + 聯絡人 + "',  "
                     + "地址=N'" + 地址 + "',  "
                     + "電話='" + 電話 + "',  "
                     + "統一編號='" + 統一編號 + "',  "
                     + "登入帳號='" + 登入帳號 + "',  "
                     + "登入密碼='" + 登入密碼 + "',  "
                     + "傳真='" + 傳真 + "'  " +
                     " WHERE   " + "客戶編號" + "='" + 客戶編號 + "' ";
             
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateCustomerInfo} " + queryString);
                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;               
            }
        }
        public virtual Boolean InsertCustomer(String 客戶編號, String 客戶名, String 聯絡人, 
            String 地址, String 電話, String 傳真, String 統一編號, String 登入帳號, String 登入密碼)
        {
            string _ConnectionString = Constr();

            string queryString =
              " INSERT INTO  dbo.Customer " +
              " ([客戶編號], [客戶名],[聯絡人],[地址],[電話],[傳真],[統一編號],[登入帳號],[登入密碼] ) " +
              " VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4, @DbData5, @DbData6, @DbData7, @DbData8 )";
                        
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 客戶編號 , 客戶名 , 聯絡人, 
                    地址, 電話, 傳真, 統一編號,登入帳號, 登入密碼 });
                LogWriter.WriteTraceLog("{InsertCustomer} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }

            return true;
        }

        public virtual Boolean InsertCompany(  String 公司名, String 聯絡人, String 地址, String 電話, String 傳真)
        {
            string _ConnectionString = Constr();
            string queryString =
                " INSERT INTO  dbo.Company  (  [公司名],[聯絡人],[地址],[電話],[傳真]) VALUES (" +
                "'" + 公司名 + "',";
            string tmp = String.IsNullOrEmpty(聯絡人) ? "NULL," : "'" + 聯絡人 + "',"; queryString += tmp;
            tmp = String.IsNullOrEmpty(地址) ? "NULL," : "'" + 地址 + "',"; queryString += tmp;
            tmp = String.IsNullOrEmpty(電話) ? "NULL," : "'" + 電話 + "',"; queryString += tmp;
            tmp = String.IsNullOrEmpty(傳真) ? "NULL)" : "'" + 傳真 + "')"; queryString += tmp;

           // Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel, MsgTag.LOG,
           //               "新增 公司名=[" + 公司名 + "]" + ",地址=[" + 地址 + "], 電話=[" + 電話 + "], 傳真=[" + 傳真 + "]");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertCompany} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;                
            }

            return true;
        }

        public virtual Boolean InsertFarmer(  String 公司名, String 農戶名, String 地段, String 電話, String 傳真)
        {
            string _ConnectionString = Constr();
            string queryString =
                " INSERT INTO  dbo.FarmerInfo  ([公司名], [農戶名],[地段],[電話],[傳真]) VALUES (" +
                "'" + 公司名 + "'," +
                "'" + 農戶名 + "',";
            string tmp = String.IsNullOrEmpty(地段) ? "NULL," : "'" + 地段 + "',"; queryString += tmp;
            tmp = String.IsNullOrEmpty(電話) ? "NULL," : "'" + 電話 + "',"; queryString += tmp;
            tmp = String.IsNullOrEmpty(傳真) ? "NULL)" : "'" + 傳真 + "')"; queryString += tmp;

           // Tools.ShowStatusLabel(statusStrip, toolStripStatusLabel, MsgTag.LOG,
           //               "新增 公司名=[" + 公司名 + "], 農戶名=[" + 農戶名 + "]" + ",地段=[" + 地段 + "], 電話=[" + 電話 + "], 傳真=[" + 傳真 + "]");
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{InsertFarmer} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;                
            }

            return true;
        }
        public virtual Boolean DeleteCustomer(String 客戶編號="", String 客戶名="")
        {
            string _ConnectionString = Constr();
            
            String condition = "1=1";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 + "'";
            if (!String.IsNullOrEmpty(客戶名)) condition += " AND 客戶名='" + 客戶名 + "'";

           
            string queryString = "DELETE FROM dbo.Customer WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteCustomer} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;                 
            }
            return true;
        }
        public virtual Boolean DeleteCompany(String companyname)
        {
            string _ConnectionString = Constr();
            string queryString = "DELETE  FROM dbo.Company WHERE 公司名='" + companyname + "'";
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteCompany} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            return true;
        }

        public virtual Boolean DeleteFarmer_All()
        {
            string _ConnectionString = Constr();
            string queryString = "DELETE  FROM dbo.FarmerInfo ";
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteFarmer_All} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            return true;
        }

        public virtual Boolean DeleteCompany_All()
        {
            string _ConnectionString = Constr();
            string queryString = "DELETE FROM dbo.Company ";
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteCompany_All} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;                 
            }
            return true;
        }


        public virtual Boolean DeleteFarmer(String company, String farmer)
        {
            string _ConnectionString = Constr();
            String condition = "1=1";
            if (!String.IsNullOrEmpty(company)) condition += " AND 公司名='" + company + "'";
            if (!String.IsNullOrEmpty(farmer)) condition += " AND 農戶名='" + farmer + "'";

            string queryString = "DELETE  FROM dbo.FarmerInfo WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeleteFarmer} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;                
            }
            return true;
        }
    }
}
