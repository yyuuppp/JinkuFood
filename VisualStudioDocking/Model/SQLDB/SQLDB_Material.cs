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

        //delete 這邊不會用到物料品名 
    	 public Boolean DeleteMaterial(String 入庫編號 ="", String 位置 ="")
        {
             

            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = "1=1  ";
            //if (!String.IsNullOrEmpty(物料編號)) condition += " AND " + MaterialType.MaterialId  + "='" + 物料編號.Trim() + "' ";
            //if (!String.IsNullOrEmpty(物料品名)) condition += " AND " + MaterialType.Name + "='" + 物料品名.Trim() + "' ";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " AND " + MaterialType.StkInNo + "='" + 入庫編號.Trim() + "' ";
            if (!String.IsNullOrEmpty(位置)) condition += " AND " + MaterialType.Location + "='" + 位置.Trim() + "'";
            

            string queryString = "delete " +  "  FROM Material WHERE  " + condition; 

             
            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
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
        
      
        virtual public DataTable GetMaterialsFromSTKOutAndInventoryListUsingSTKINNO(String stkinno)
        {
            DataTable d1 = null;
            DataTable d2 = null;
            DataTable d3 = null;
            string _ConnectionString = Constr();
            string queryString1 = string.Format("" +
             "SELECT    " +
                OrderType.OrderNo + " as 單號," +
                OrderType.Dispatcher + "," +
                OrderType.AssignedEmployee + "," +
                MaterialType.MaterialId + "," +
                MaterialType.StkInNo + "," +
                MaterialType.Name + "," +
                MaterialType.成分 + "," +
                MaterialType.Amount + " as 數量 ," +
                MaterialType.Total + " as 總重 ," +
                MaterialType.Unit + "," +
                MaterialType.Location + "," +
                MaterialType.CompanyName + "," +

                "  CASE  WHEN CONVERT(VARCHAR,  " + MaterialType.入庫日期 + " ,120)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  " + MaterialType.入庫日期 + " ,120)   END AS   " + MaterialType.入庫日期 + " , " +
                "  CASE  WHEN CONVERT(VARCHAR,  " + MaterialType.有效期限 + " ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  " + MaterialType.有效期限 + " ,23)   END AS   " + MaterialType.有效期限 + " , " +
               
                "  CASE  WHEN CONVERT(VARCHAR,  " + OrderType.執行日期 + " ,120)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  " + OrderType.執行日期 + " ,120)   END AS   " + OrderType.執行日期 + " , " +
                   OrderType.IndividualProgress +
                " FROM dbo.StockOutListHistory " +
                " WHERE " + MaterialType.StkInNo + "='" + stkinno + "' AND " +
                       " 1=1 " +
                    "");


            // 盤點單已無作用(STK-In No 不一致)   queryString2 always return null ?? why ? 
            string queryString2 = queryString1.Replace("StockOutListHistory", "InventoryListHistory");
            string queryString3 = queryString1.Replace("StockOutListHistory", "PickingListHistory");

            try
            {
                d1 = DbConnection(_ConnectionString, queryString1, new string[] { });
                d2 = DbConnection(_ConnectionString, queryString2, new string[] { });
                d3 = DbConnection(_ConnectionString, queryString3, new string[] { });

                d1.Columns.Add("作業");
                d2.Columns.Add("作業");
                d3.Columns.Add("作業");


                d1.Columns["作業"].SetOrdinal(0);
                d2.Columns["作業"].SetOrdinal(0);
                d3.Columns["作業"].SetOrdinal(0);

                for (int i = 0; i < d1.Rows.Count; i++)
                {
                    d1.Rows[i]["作業"] = "出庫";
                }

                for (int i = 0; i < d2.Rows.Count; i++)
                {

                    DataRow row = d1.NewRow();
                    d2.Rows[i]["作業"] = "盤點";

                    row.ItemArray = d2.Rows[i].ItemArray.Clone() as object[];
                    d1.Rows.Add(row);
                }
                for (int i = 0; i < d3.Rows.Count; i++)
                {

                    DataRow row = d1.NewRow();
                    d3.Rows[i]["作業"] = "領料";

                    row.ItemArray = d3.Rows[i].ItemArray.Clone() as object[];
                    d1.Rows.Add(row);
                }

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString1);
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString2);
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString3);

            }
            return d1;
        }
        

         

 

      
       
       
     
        //將此入庫編號 正在出貨中的數量加總 
       
       
        
      
        public Boolean UpdateMaterail租賃棧板(String 入庫編號, String 位置,  String 租賃棧板)
        {
            string SqlData = ""; 
            try
            {
                string _ConnectionString = Constr();

                //12 fields 
                SqlData = "UPDATE  Material SET 租賃棧板='" + 租賃棧板 + "' WHERE 入庫編號='" + 入庫編號 + "' AND 位置='" + 位置 + "'"  ;
                DbConnection(_ConnectionString, SqlData, new string[] { });

                LogWriter.WriteTraceLog("{UpdateMaterail租賃棧板} " + SqlData);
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

            return false;
        }
       
        

        virtual public DataTable GetMaterialGroup(String 客戶編號 = "" ) //, String 合約編號 = "", String 合約明細名稱 = "", String 物料編號 = "", String 物料品名 = "", String 入庫編號 = "", String 位置 = "", String 管制碼 = "")
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = "1=1";
            //if (!String.IsNullOrEmpty(物料編號)) condition += " and 物料編號='" + 物料編號 + "'";
            //if (!String.IsNullOrEmpty(入庫編號)) condition += " and 入庫編號='" + 入庫編號 + "'";
            //if (!String.IsNullOrEmpty(物料品名)) condition += " and 物料品名 like '%" + 物料品名.Trim() + "%'";
            //if (!String.IsNullOrEmpty(合約編號)) condition += " and 合約編號='" + 合約編號.Trim() + "'";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " and 客戶編號='" + 客戶編號.Trim() + "'";
            //if (!String.IsNullOrEmpty(合約明細名稱)) condition += " and 合約明細名稱='" + 合約明細名稱.Trim() + "'";
            //if (!String.IsNullOrEmpty(管制碼)) condition += " and 管制碼='" + 管制碼.Trim() + "'";
            //if (!String.IsNullOrEmpty(位置)) condition += " and 位置='" + 位置.Trim() + "'";

            condition += "and 數量 >0 ";
            string queryString = "SELECT  [物料編號],[物料品名]  ,SUM (數量) as 數量 , 原料分類 ,  COUNT(DISTINCT 位置) as 板數       " +                           
                              " FROM [dbo].[MaterialDetailView] where " + condition + " group by 物料編號,物料品名, 客戶編號,原料分類 ";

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
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }


        }
        public DataTable GetMaterials加上欲出庫總量(String 客戶編號 = "", String 合約編號 = "", String 合約明細名稱 = "", String 物料編號 = "",   String 入庫編號 = "", String 位置 = "", String 管制碼 = "", Boolean 數量正數 = true)
        {
            try
            {             
                DataTable d1 = GetMaterial( 客戶編號,合約編號,合約明細名稱, 物料編號 ,"",入庫編號,位置,管制碼,數量正數);
                DataTable d2 = d1.Copy();
                string _ConnectionString = Constr();              
                d2.Columns.Add("出庫中數量", typeof(int));
                
                for (int i = 0; i < d1.Rows.Count; i++)
                {
                    String _入庫編號 = d1.Rows[i][MaterialType.StkInNo].ToString();
                    String _位置 = d1.Rows[i][MaterialType.Location].ToString();

                    DataTable dt = null;

                    string queryString = "SELECT  COALESCE(SUM(數量),0) " +
                        "  FROM dbo.StockOutListPallet " +
                        " WHERE 入庫編號 ='" + _入庫編號 + "' AND 位置='" + _位置 + "' "; // AND 單號 NOT IN (SELECT 單號 FROM StockOutTemplate where 狀態='已結單') ";

                    dt = DbConnection(_ConnectionString, queryString, new string[] { });
                    Decimal amount出庫 = Decimal.Parse(dt.Rows[0][0].ToString());
                                                       
                    d2.Rows[i]["出庫中數量"] = amount出庫;                    
                }
                return d2;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
            }
            return null;
        }

        virtual public DataTable GetMaterial(String 客戶編號="", String 合約編號="", String 合約明細名稱="", String 物料編號="", String 物料品名="", String 入庫編號="" , String 位置="" , String 管制碼= "", Boolean 數量正數 = true)
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            String condition = "1=1";
            if (!String.IsNullOrEmpty(物料編號)) condition += " and 物料編號=@DbData0 ";
            if (!String.IsNullOrEmpty(入庫編號)) condition += " and 入庫編號=@DbData1 ";
            if (!String.IsNullOrEmpty(物料品名)) condition += " and 物料品名 like @DbData2 ";            
            if (!String.IsNullOrEmpty(合約編號)) condition += " and 合約編號=@DbData3 ";
            if (!String.IsNullOrEmpty(客戶編號)) condition += " and 客戶編號=@DbData4 ";
            if (!String.IsNullOrEmpty(合約明細名稱)) condition += " and 合約明細名稱=@DbData5 ";
            if (!String.IsNullOrEmpty(管制碼)) condition += " and 管制碼=@DbData6 ";
            if (!String.IsNullOrEmpty(位置)) condition += " and 位置=@DbData7 ";
            if (數量正數==true)   condition += " and 數量 >0 ";  

            string queryString = @"SELECT [入庫編號]
                              ,[物料編號]
                              ,[物料品名]
                              ,[合約編號]
                              ,[合約明細名稱]
                              ,[棧板類型]
                              ,[租賃棧板]               
                              ,[管制碼]
                              ,[位置]
                              ,[客戶編號]
                              ,[數量]
                              ,[總重]
                              ,[單位]
               ,CASE  WHEN CONVERT(VARCHAR,  收貨日期 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  收貨日期 ,23)   END AS  收貨日期
               ,CASE  WHEN CONVERT(VARCHAR,  入庫日期 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  入庫日期 ,23)   END AS  入庫日期 
               ,CASE  WHEN CONVERT(VARCHAR,  製造日期 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  製造日期 ,23)   END AS  製造日期 
               ,CASE  WHEN CONVERT(VARCHAR,  有效期限 ,23)  like '1900%' THEN '' ELSE   CONVERT(VARCHAR,  有效期限 ,23)   END AS  有效期限  " +
                             ",DATEDIFF(day, 收貨日期, GETDATE()) as 庫存天數 " +
                            @",[到期通知]
                              ,[說明]
                              ,[備註1]
                              ,[備註2]
                              ,[原料分類]
                              ,[貨品分類]
                              ,[成分]
                              ,[保存天數]
                              ,[商品周轉率]                             
                              FROM [dbo].[MaterialDetailView] where " + condition ;

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { 物料編號, 入庫編號, "%" + 物料品名 + "%", 合約編號, 客戶編號, 合約明細名稱 , 管制碼 , 位置 });
                return d; 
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

    
        virtual public decimal GetMaterialsAmount(String 入庫編號, String 位置)
        {
            DataTable d = null;
            string _ConnectionString = Constr();

            string queryString = "SELECT  COALESCE(SUM(數量),0) as 數量 " +
              "  FROM dbo.MaterialDetailView " +
                 " WHERE 入庫編號 ='" + 入庫編號 + "' and 位置='" + 位置 + "'";



            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
                return decimal.Parse(d.Rows[0]["數量"].ToString());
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

            return 0;
        }

        
        
       
        
        public void UpdateMaterial位置(string 入庫編號, string 原位置, string 新位置)
        {
            string _ConnectionString = Constr();
            string queryString =
                "IF EXISTS(SELECT * FROM  dbo.Material WHERE 入庫編號='" + 入庫編號 + "' AND 位置='"+ 原位置 + "') " +
                " UPDATE  dbo.Material SET 位置='" + 新位置 + "' WHERE 入庫編號='" + 入庫編號 + "' AND 位置='" + 原位置 + "'"  ;
            try
            {
                 
                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateMaterial位置} " + queryString);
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
        virtual public Boolean UpdateMaterialAmountTotalFrom入庫編號和位置(string 入庫編號, string 位置, string 數量, string 總重)
        {
            string _ConnectionString = Constr();
            string queryString =
                "IF EXISTS(SELECT * FROM  dbo.Material WHERE 入庫編號='" + 入庫編號 + "' AND 位置='" + 位置 + "') " +
                " UPDATE  dbo.Material SET 數量='" + 數量 + "', " +
                " 總重 = '" + 總重 + "' " +
                " WHERE 入庫編號='" + 入庫編號 + "' AND 位置='" + 位置 + "'";
            try
            {
                Decimal t = Decimal.Parse(數量.Trim());
                if (t < 0) throw new Exception("數量<0 錯誤![" + 數量 + "]");
                //t = Decimal.Parse(總重.Trim());
                //if (t < 0) throw new Exception("總重<0 錯誤![" + 總重 + "]");

                DbConnection(_ConnectionString, queryString, new string[] { });
                LogWriter.WriteTraceLog("{UpdateMaterialAmountTotalFrom入庫編號和位置} " + queryString);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }

            return true;
        }
        

        
        public virtual Boolean InsertMaterial(
                String 物料編號,
                String 入庫編號,
                String 物料品名,
                
                String 合約編號, 
                String 合約明細名稱, 
                String 棧板類型 , 
                String 租賃棧板 , 
             //   String 棧板租賃起, 
              //  String 棧板租賃迄,

                String 管制碼, 
                String 位置,
                String 公司名,
                String 數量,
                String 總重,
                String 單位,

                String 收貨日期,
                String 入庫日期,
                String 製造日期,
                String 有效期限,
                int 到期通知, 
                String 說明,
                String 備註1,
                String 備註2)
        {
            string SqlData = "";
            try
            {
                Decimal t = Decimal.Parse(數量);
                if (t < 0) throw new Exception("數量<0 錯誤![" + 數量 + "]");

                t = Decimal.Parse(總重);
                if (t < 0) throw new Exception("總量<0 錯誤![" + 總重 + "]");

                string _ConnectionString = Constr();

                //12 fields 
                SqlData = string.Format("INSERT INTO Material " +
                        "([" + MaterialType.MaterialId + "],[" +
                        MaterialType.StkInNo + "],[" +
                        MaterialType.Name + "],[" +
                       
                        MaterialType.合約編號 + "],[" +
                        MaterialType.合約明細名稱 + "],[" +
                        MaterialType.棧板類型+ "],[" +
                        
                        MaterialType.租賃棧板 + "],[" +
                    

                        MaterialType.管制碼 + "],[" +
                        MaterialType.Location + "],[" +
                        MaterialType.CompanyName + "],[" +
                        MaterialType.Amount + "],[" +
                        MaterialType.Total + "],[" +
                        MaterialType.Unit + "],[" +

                        MaterialType.收貨日期 + "],[" + //收貨日期
                        MaterialType.入庫日期 + "],[" +  //入庫日期
                        MaterialType.製造日期 + "],[" +  //入庫日期
                        MaterialType.有效期限 + "],[" +  //有效期限
                       "到期通知" + "],[" +
                        MaterialType.Details + "],[" +
                        MaterialType.ExtMessage1 + "],[" +
                        MaterialType.ExtMessage2 + "]) " +
                            " VALUES(@DbData0  , @DbData1,  @DbData2,  @DbData3,  @DbData4,  @DbData5," +
                                    "@DbData6  , @DbData7,  @DbData8,  @DbData9,  @DbData10, @DbData11," +
                                    "@DbData12 , @DbData13, @DbData14, @DbData15, @DbData16 , @DbData17, @DbData18, @DbData19,@DbData20 " +
                                    "  )  ");

                DbConnection(_ConnectionString, SqlData, new string[] {
                    物料編號,
                    入庫編號,
                    物料品名,
                    合約編號, 合約明細名稱, 棧板類型, 
                    租賃棧板,
                  //  棧板租賃起,
                  //  棧板租賃迄, 
                    管制碼,

                    位置,
                    公司名,
                    數量.ToString() ,
                    總重.ToString() ,
                    單位,
                    收貨日期 ,
                    入庫日期,
                    製造日期,
                    有效期限,
                    到期通知.ToString(), 
                    說明, 備註1, 備註2
                    });

                int beginIdx = SqlData.IndexOf("VALUES");
                if (beginIdx > 0)
                {
                    SqlData = SqlData.Substring(0, beginIdx);
                }

                LogWriter.WriteTraceLog("{InsertMaterial} " + SqlData + "[" +
                    物料編號 + "," + 入庫編號 + "," + 物料品名 + ","   + 管制碼 + "," + 
                    位置 + "," + 公司名 + "," + 數量.ToString() + "," + 總重.ToString() + "," +
                    單位 + "," + 收貨日期 + "," + 入庫日期 + "," + 製造日期 + "," + 
                    有效期限 + ","  + 到期通知 +  "," + 說明 + "," + 備註1 + 備註2 + "]");
                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }
        }

       

        //public virtual DataTable QueryStkInListAndMaterial(String 物料編號,
        //        String 派送人員,
        //        String 位置,
        //        String 公司名,
        //        DateTime? 入庫起, DateTime? 入庫訖,
        //        DateTime? 有效期限)
        //{
        //    DataTable dt = null;
        //    string _ConnectionString = Constr();
        //    string SqlData = "";
        //    String condition = "";

        //    if (物料編號 != "") condition += MaterialType.MaterialId + "='" + 物料編號 + "' AND ";
        //    if (派送人員 != "") condition += OrderType.Dispatcher + "='" + 派送人員 + "' AND ";
        //    if (位置 != "") condition += MaterialType.Location + "='" + 位置 + "' AND ";
        //    if (公司名 != "") condition += MaterialType.CompanyName + "='" + 公司名 + "' AND ";

        //    if ((入庫起.HasValue) && (入庫訖.HasValue))
        //    {
        //        condition += OrderType.執行日期 + ">='" + 入庫起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";
        //        condition += OrderType.執行日期 + "<='" + 入庫訖.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";
        //    }

        //    if (有效期限.HasValue)
        //    {
        //        //condition += MaterialType.有效期限 + ">='" + 入庫起.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";
        //        condition += MaterialType.有效期限 + "<='" + 有效期限.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";
        //    }

        //    string queryString = "SELECT " +
        //        MaterialType.MaterialId + "," +
        //        MaterialType.Amount + " as 入庫數量 , " +
        //        MaterialType.Total + " as 入庫總重 , " +
        //        MaterialType.Unit + "," +
        //        MaterialType.CompanyName + "," +
        //        MaterialType.Location + "," +
        //        OrderType.執行日期 + " as 入庫日期 ,  " +
        //        MaterialType.有效期限 + "," +
        //        MaterialType.StkInNo + " " +
        //        " FROM dbo.StockInListHistory " +
        //        " WHERE " + condition +
        //        "  " + OrderType.IndividualProgress + "='" 
        //        + HelpFul_Enum.GetDescript(PROGRESS_STATUS.OK_CONFIRMED) + "'";

        //    try
        //    {
        //        dt = DbConnection(_ConnectionString, queryString, new string[] { });
        //        dt.Columns.Add("目前數量");

        //        for (int i = dt.Rows.Count - 1; i >= 0; i--)
        //        {
        //            DataTable dt2 = null;
        //            queryString = "SELECT  " +
        //                MaterialType.Amount + " as 目前數量 " +
        //            " FROM dbo.MaterialDetailView " +
        //            " WHERE " + MaterialType.StkInNo + "='" + dt.Rows[i][MaterialType.StkInNo].ToString() + "'";

        //            dt2 = DbConnection(_ConnectionString, queryString, new string[] { });

        //            if ((dt2 == null) || (dt2.Rows.Count == 0))
        //            {
        //                continue;
        //            }

        //            if (Decimal.Parse(dt2.Rows[0]["目前數量"].ToString()) == 0)
        //            {
        //                dt.Rows[i].Delete();
        //            }
        //            else
        //            {
        //                dt.Rows[i]["目前數量"] = dt2.Rows[0]["目前數量"].ToString();
        //            }
        //        }

        //        dt.Columns["目前數量"].SetOrdinal(2);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
        //    }

        //    return dt;
        //}



    }
}
