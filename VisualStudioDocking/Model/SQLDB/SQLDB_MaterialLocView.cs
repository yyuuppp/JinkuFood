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
        virtual public DataTable GetMaterialDetailViewFor棧板()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = " select * from dbo.MaterialDetailView where 數量>0 OR 租賃棧板='Y' ";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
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

            return dt;
        }
        virtual public DataTable GetMaterialDetailView有物()
        {
            DataTable dt = null;
            string _ConnectionString = Constr();
            string queryString = " select * from dbo.MaterialDetailView where 數量>0 ";
            try
            {
                dt = DbConnection(_ConnectionString, queryString, new string[] { });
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

            return dt;
        }

        virtual public DataTable GetMaterialDetailView(Boolean 有物 =false , String 物料編號 = "", String 物料品名 = "", String 位置 = "", String 標籤 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            if (!String.IsNullOrEmpty(物料編號)) condition += " AND " + MaterialType.MaterialId + "=@DbData0 ";
            if (!String.IsNullOrEmpty(物料品名)) condition += " AND " + MaterialType.Name + "=@DbData1 ";
            if (!String.IsNullOrEmpty(位置)) condition += " AND " + MaterialType.Location + "=@DbData2";
            if (!String.IsNullOrEmpty(標籤)) condition += " AND 標籤=@DbData3";
            if (有物==true) condition += " AND 數量>0";
            string queryString = " select * from dbo.MaterialDetailView where " + condition;
            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { 物料編號.Trim(), 物料品名.Trim(), 位置.Trim() , 標籤.Trim() });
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
            return d;


        }
    }
}
