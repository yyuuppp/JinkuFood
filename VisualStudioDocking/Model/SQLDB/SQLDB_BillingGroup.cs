using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public DataTable GetBillingListDetailsMis(String 結帳單號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += " and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = "select * from BillingListDetails_Mis where  " + condition ;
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
        public DataTable GetBillingListDetailsRentByGroup(String 結帳單號 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += " and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = "select 記帳日期, 合約明細名稱  " + 
                //不是將每日去四捨五入而存起來的值  此處會出錯
                //",   cast(round (SUM(倉租費用),0) as int)  as 總倉租費用, " + 
                //" cast(round(SUM(入庫費用), 0) as int) as 總入庫費用 ,  " + 
                //" cast(round(SUM(出庫費用), 0) as int) as 總出庫費用 ,  " + 
                //" cast(round(SUM(板租費用), 0) as int) as 總板租費用  " + 
                "  from BillingListDetails_Rent group by 記帳日期, 合約明細名稱  ";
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

        public DataTable GetBillingListDetailsRentBy單明細(String 結帳單號 , String 合約明細名稱)
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 ";
            if (!String.IsNullOrEmpty(結帳單號.Trim())) condition += " and 結帳單號 = '" + 結帳單號.Trim() + "'  ";
            string queryString = "select 記帳日期, 合約明細名稱,    cast(round (SUM(倉租費用),0) as int)  as 總倉租費用, " +
            " SUM(倉租數量) as 總倉租數量, " + 
            " SUM(貨品數量) as 總貨品數量, SUM(板租數量) as 總板租數量,  " +
            " SUM(入庫次數) as 總入庫次數, SUM(出庫次數) as 總出庫次數,  " +
            " SUM(入庫貨品數量) as 總入庫貨品數量, SUM(出庫貨品數量) as 總出庫貨品數量, " + 
            " cast(round(SUM(入庫費用), 0) as int) as 總入庫費用 ,  " +
            " cast(round(SUM(出庫費用), 0) as int) as 總出庫費用 ,  " +
            " cast(round(SUM(板租費用), 0) as int) as 總板租費用 ,   " +
            " avg(倉租單價) as 倉租單價 , avg(入庫單價) as 入庫單價  , avg(出庫單價) as 出庫單價 , avg( 板租單價 ) as 板租單價 " + 
            " from BillingListDetails_Rent " + 
            " where 合約明細名稱 = '" + 合約明細名稱 +  "' " + 
            " group by 記帳日期, 合約明細名稱  ";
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
    }
}
