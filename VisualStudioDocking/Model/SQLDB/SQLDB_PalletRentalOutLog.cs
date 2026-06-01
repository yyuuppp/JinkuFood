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
        public Boolean UpdatePalletRentalOutLog狀態(String 客戶編號, String 記錄時間起, String 記錄時間迄, String 狀態)
        {
            try
            {
                string _ConnectionString = Constr();
                string SqlData = "UPDATE PalletRentalOutLog SET 狀態='" + 狀態 +   "' " +
                "WHERE   客戶編號='" + 客戶編號 + "' AND 記錄時間>='" + 記錄時間起 + "' AND 記錄時間<='" + 記錄時間迄 + "'" ;
                DbConnection(_ConnectionString, SqlData, new string[] { });
                return true;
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
        public Boolean DeletePalletRentalOutLog(String 單號)  
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            if (!String.IsNullOrEmpty(單號.Trim())) condition += " AND 單號 = '" + 單號.Trim() + "'  ";

            string queryString = "DELETE FROM dbo.PalletRentalOutLog WHERE " + condition;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{DeletePalletRentalOutLog} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }
        public DataTable getPalletRentalOutLogExcept狀態(PALLET_ORDER_STATUS a, String 客戶編號 = "")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            condition += " AND 狀態 not like '" + HelpFul_Enum.GetDescript(a) + "' ";
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " AND a.客戶編號='" + 客戶編號 + "'";
            string queryString = " select a.*, b.客戶名 from  dbo.PalletRentalOutLog  a left join dbo.Customer b on a.客戶編號=b.客戶編號  where " + condition;
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                });
                return dt;
                LogWriter.WriteTraceLog("{getPalletRentalOutLog} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
       
        public DataTable getPalletRentalOutLog(PALLET_ORDER_STATUS a,  String 客戶編號 = "")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            condition += " AND 狀態='" + HelpFul_Enum.GetDescript(a) + "' "; 
            if (String.IsNullOrEmpty(客戶編號) == false) condition += " AND a.客戶編號='" + 客戶編號 + "'";
            string queryString = " select a.* , b.客戶名 from  dbo.PalletRentalOutLog a left join dbo.Customer b on a.客戶編號=b.客戶編號 where " + condition;
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                });
                return dt;
                LogWriter.WriteTraceLog("{getPalletRentalOutLog} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
        public Boolean InsertPalletRentalOutLog(
            String 單號,
            String 狀態, 
            String 客戶編號,
            String 租賃板數,
            String 退還板數,
            String 記錄時間,
            String 板租單價, 
            String 備註
            )
        {
            string _ConnectionString = Constr();
            string queryString = " INSERT INTO dbo.PalletRentalOutLog " +
            " ( [單號],[狀態],[客戶編號],[租賃板數],[退還板數],[記錄時間],[板租單價],[備註]) " +
            " VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4, @DbData5, @DbData6,@DbData7  )";
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    單號, 狀態,客戶編號,租賃板數,退還板數,記錄時間, 板租單價,備註

                });
                LogWriter.WriteTraceLog("{InsertPalletRentalOutLog} " + queryString);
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
