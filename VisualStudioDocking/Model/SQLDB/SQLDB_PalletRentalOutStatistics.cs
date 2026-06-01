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
        public DataTable GetPalletRentalOutStatistics(String 客戶編號 = null , DateTime? 記帳日起 = null, DateTime? 記帳日迄 = null)
        {
            string _ConnectionString = Constr();
            String condition = "1=1  ";

            //12 fields 
            if (!String.IsNullOrEmpty(客戶編號)) condition += "AND 客戶編號='" + 客戶編號 + "'";
            

            if (記帳日起 != null) condition += "AND 記帳日 >='" + 記帳日起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            if (記帳日迄 != null) condition += "AND 記帳日 <='" + 記帳日迄.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            string SqlData = ""; // string.Format("Select " +
                //"  CASE  WHEN CONVERT(VARCHAR,  記帳日 ,120)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  記帳日 ,120)   END AS  記帳日  " +
                //" , 客戶編號, 當日外租板數, 當日退還板數,  結存外租板數 , 結存內租板數, 結存總租賃板數 " +
                //"   from PalletRentalOutStatistics Where " + condition);
            SqlData = "Select * from PalletRentalOutStatistics Where " + condition; 
            DataTable dt = null;

            try
            {
                dt = DbConnection(_ConnectionString, SqlData, new string[] { });                
                LogWriter.WriteTraceLog("{GetPalletRentalOutStatistics} " + SqlData);

                if (dt.Rows.Count <=0)
                {

                }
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
