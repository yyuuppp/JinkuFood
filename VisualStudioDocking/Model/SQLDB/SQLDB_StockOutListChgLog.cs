using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        public Boolean InsertStockInListChgLog(String 單號, String 入庫編號, 
            String 執行人員 , String 物料編號 , String 物料品名, 
            String 合約編號,  String 合約明細名稱, String 客戶編號, String 執行日期, String 說明 
            )
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockInListChgLog " +
                "([單號],[入庫編號],[執行人員],[物料編號],[物料品名],[合約編號],[合約明細名稱], [客戶編號],[執行日期],[說明]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,  @DbData5, @DbData6, @DbData7, @DbData8, @DbData9 )");

                String[] list = new string[] { 單號, 入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, 執行日期, 說明 };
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

        public Boolean InsertStockOutListChgLog(String 單號, String 出庫編號, String 入庫編號,
           String 執行人員, String 物料編號, String 物料品名,
           String 合約編號, String 合約明細名稱, String 客戶編號, String 執行日期, String 說明
           )
        {
            string queryString = "";
            try
            {
                string _ConnectionString = Constr();
                queryString = string.Format("INSERT INTO dbo.StockOutListChgLog " +
                "([單號],[出庫編號],[入庫編號],[執行人員],[物料編號],[物料品名],[合約編號],[合約明細名稱], [客戶編號],[執行日期], [說明]) " +
                " VALUES(@DbData0, @DbData1, @DbData2, @DbData3,  @DbData4,  @DbData5, @DbData6, @DbData7, @DbData8, @DbData9, @DbData10 )");

                String[] list = new string[] { 單號, 出庫編號,入庫編號, 執行人員, 物料編號, 物料品名, 合約編號, 合約明細名稱, 客戶編號, 執行日期, 說明 };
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
    }
}
