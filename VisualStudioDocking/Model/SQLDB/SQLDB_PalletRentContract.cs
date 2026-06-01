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


        public DataTable GetPalletRentContract(String 客戶編號 = "", String 狀態="", String 記帳日= "" ) //一定要寫狀態　
        {
            string _ConnectionString = Constr();
            string condition = "1=1";          　
            if (!String.IsNullOrEmpty(狀態)) condition += " AND 狀態='" + 狀態 + "' ";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 + "' ";
            if (!String.IsNullOrEmpty(記帳日)) condition += " AND 合約起始日<='" + 記帳日 + "' AND 合約結束日>= '" + 記帳日 + "'" ;

            string queryString = " select * from dbo.PalletRentContract where " + condition ;
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                });
                LogWriter.WriteTraceLog("{GetPalletRentContract} " + queryString);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
        public DataTable deletePalletRentContract(String 客戶編號="", String 狀態 ="" )
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND 客戶編號='" + 客戶編號 +"' ";
            if (!String.IsNullOrEmpty(狀態)) condition += " AND 狀態='" + 狀態 + "' ";

            string queryString = " delete from dbo.PalletRentContract where " + condition ;
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                });
                LogWriter.WriteTraceLog("{deletePalletRentContract} " + queryString);
                return dt;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
        public Boolean InsertPalletRentContract(
            String 合約單號,
            String 客戶編號,
            String 客戶名,
            String 板租單價,
            String 合約起始日,
            String 合約結束日,
            String 狀態
          )
        {
            string _ConnectionString = Constr();
            string queryString = " INSERT INTO dbo.PalletRentContract " +
            " ( [合約單號],[客戶編號],[客戶名],[板租單價],[合約起始日],[合約結束日],[狀態]) " +
            " VALUES(@DbData0, @DbData1, @DbData2, @DbData3, @DbData4 , @DbData5, @DbData6)";
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
                    合約單號, 客戶編號,客戶名,板租單價,合約起始日,合約結束日,狀態
                });
                LogWriter.WriteTraceLog("{InsertPalletRentContract} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return true;
        }

        public void UpdatePalletRentContract狀態(String 合約單號, String 狀態)
        {
            string _ConnectionString = Constr();
            string queryString = " Update dbo.PalletRentContract Set 狀態='" + 狀態 + "' " +
                " WHERE 合約單號='" + 合約單號 + "'";
            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdatePalletRentContract狀態} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
        }
    }
}
