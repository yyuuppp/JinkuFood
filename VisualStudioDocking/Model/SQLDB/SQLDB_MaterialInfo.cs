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
 
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
          

        public virtual Boolean UpdateMaterialInfo(String 物料編號, 
            String 物料品名="",    
            String 客戶編號 = "",  
            String 客戶名 = "",  
            String 成分="",  
            String 原料分類 ="",  
            String 貨品分類="",  
            String 保存天數="0",  
            String 商品周轉率="",  
            String 單位 ="",   
            String 備註 = "", 
            String 到期通知 = "" )
        {
            string queryString = "";
            string _ConnectionString = Constr();
            string condition = "";

           

            queryString = "UPDATE  MaterialInfo SET  " ;

            if (true) condition += "   物料品名=@DbData0";
            if (true) condition += " , 成分=@DbData1";
            if (true) condition += " , 原料分類=@DbData2";
            if (true) condition += " , 貨品分類=@DbData3";
            if (true) condition += " , 單位=@DbData4";
            if (true) condition += " , 備註=@DbData5" ;
            if (true) condition += " , 保存天數=@DbData6";
            if (true) condition += " , 商品周轉率=@DbData7";
            if (true) condition += " , 客戶編號=@DbData8";
            if (true) condition += " , 客戶名=@DbData9";
            if (true) condition += " , 到期通知=@DbData10";

            queryString += condition + "  where 物料編號='" + 物料編號 + "' and 客戶編號='" + 客戶編號 + "'" ;
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 物料品名, 成分, 原料分類, 貨品分類 , 單位, 備註 , 保存天數, 商品周轉率, 客戶編號, 客戶名, 到期通知 });
                LogWriter.WriteTraceLog("{UpdateMaterialInfo} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                 
            }
           
            return false;

        }
        public virtual Boolean DeleteMaterialInfo(String 客戶編號="", String 物料編號="", String 物料品名="")
        {
            string _ConnectionString = Constr();
            string condition = "1=1";
            //@DbData0
            if (!String.IsNullOrEmpty(客戶編號)) condition += " AND " + MaterialType.CompanyName + "=@DbData0 ";
            if (!String.IsNullOrEmpty(物料編號)) condition += " AND " + MaterialType.MaterialId + "=@DbData1 ";
            if (!String.IsNullOrEmpty(物料品名)) condition += " AND " + MaterialType.Name + "=@DbData2 ";

            string queryString = "DELETE  FROM dbo.MaterialInfo WHERE " + condition; 
            try
            {
                DbConnection(_ConnectionString, queryString, new string[] { 客戶編號.Trim() , 物料編號.Trim(), 物料品名.Trim() });
                LogWriter.WriteTraceLog("{DeleteMaterialInfo} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            return true;
        }


        //public virtual Boolean InsertMaterialInfo(String 物料編號, String 客戶編號,  String 客戶名, String 物料品名,  String 成分 , 
        //    String 原料分類, String 貨品分類, 
        //    String 保存天數, String 商品周轉率, 
        //    String 單位, String 到期通知,  String 備註=""  )

        //{
        //    string _ConnectionString = Constr();

        //    if (物料品名.Contains("'"))
        //        物料品名 = 物料品名.Replace("'", "''");

        //    if (成分.Contains("'"))
        //        成分 = 成分.Replace("'", "''");

        //    if (備註.Contains("'"))
        //        備註 = 備註.Replace("'", "''");


        //    string queryString =
        //        " INSERT INTO  dbo.MaterialInfo " +
        //        " ([物料編號],[客戶編號], [客戶名], [物料品名],[成分], [原料分類],[貨品分類],[保存天數],[商品周轉率],[單位],[備註],[到期通知]) " +
        //        " VALUES(@DbData0, @DbData1,  @DbData2, @DbData3,  @DbData4,  @DbData5,  @DbData6,  @DbData7,  @DbData8,  @DbData9,  @DbData10, @DbData11)";

        //      try
        //    {
        //        DataTable dt = DbConnection(_ConnectionString, queryString, new string[] {
        //            物料編號, //1
        //            客戶編號,
        //            客戶名,
        //            物料品名, //2
        //            成分,
        //            原料分類, //3 
        //            貨品分類,
        //            保存天數,
        //            商品周轉率,
        //            單位, //4                    
        //            備註,
        //            到期通知
        //        });
        //        LogWriter.WriteTraceLog("{InsertMaterialInfo} " + queryString);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //        return false;
        //    }

        //    return true;
        //}




        //virtual public DataTable GetMaterialInfoAddRowNumber()
        //{
        //    DataTable d = null;
        //    string _ConnectionString = Constr();
        //    string queryString = "SELECT ROW_NUMBER() OVER(ORDER BY 物料編號) AS ROWID,  * FROM dbo.MaterialInfo";

        //    try
        //    {
        //        d = DbConnection(_ConnectionString, queryString, new string[] { });
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }

        //    return d;
        //}

        //@DbData0
        virtual public DataTable GetMaterialInfo(String 物料編號="", String 物料品名="", String 客戶編號="", String 客戶名="", String 成分 = "", String 原料分類 = "", String 貨品分類 = "", String 單位 = "", String 備註1 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = " 1=1 "; 
            if (!String.IsNullOrEmpty(物料編號.Trim())) condition += "and 物料編號 = @DbData0  ";
            if (!String.IsNullOrEmpty(物料品名.Trim())) condition += "and 物料品名 = @DbData1  ";
            if (!String.IsNullOrEmpty(客戶編號.Trim())) condition += "and 客戶編號 = @DbData2  ";
            if (!String.IsNullOrEmpty(客戶名.Trim())) condition += "and 客戶名 = @DbData3  ";
            if (!String.IsNullOrEmpty(成分)) condition += " AND " + MaterialType.成分 + "=@DbData4 ";
            if (!String.IsNullOrEmpty(原料分類)) condition += " AND " + MaterialType.原料分類 + "=@DbData5 ";
            if (!String.IsNullOrEmpty(貨品分類)) condition += " AND " + MaterialType.貨品分類 + "=@DbData6 ";
            if (!String.IsNullOrEmpty(單位)) condition += " AND " + MaterialType.Unit + "=@DbData7 ";
            if (!String.IsNullOrEmpty(備註1)) condition += " AND " + MaterialType.ExtMessage1 + "=@DbData8 ";

            string queryString = "SELECT  * FROM dbo.MaterialInfo where " + condition ;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { 物料編號.Trim() , 物料品名.Trim(), 客戶編號.Trim(), 客戶名.Trim(), 成分.Trim(), 
                                                                                原料分類.Trim(), 貨品分類.Trim(), 單位.Trim(), 備註1.Trim() });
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
