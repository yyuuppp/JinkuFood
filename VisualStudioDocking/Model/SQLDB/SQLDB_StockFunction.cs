using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model.SQLDB;
namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {
        virtual public DataTable GetChgLogTable(
                RCMD 執行作業, String 客戶編號 = "",
                DateTime? 開始時間 = null, DateTime? 結束時間 = null,
                String 單號 = "", String 編號 = ""
               )
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            string tablename = "";
            if ((執行作業 == RCMD.STKIN)) tablename = "StockInListChgLog";
            else if ((執行作業 == RCMD.STKOT)) tablename = "StockOutListChgLog";


            String condition = "";

            if ((開始時間 != null) && (結束時間 != null))
                if ((開始時間.HasValue) && (結束時間.HasValue))
                {

                    condition += OrderType.執行日期 + ">='" + 開始時間.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";
                    condition += OrderType.執行日期 + "<='" + 結束時間.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' AND ";

                }
            if (!String.IsNullOrEmpty(客戶編號)) condition += " 客戶編號='" + 客戶編號 + "' AND ";



            string queryString = "";
            if ((執行作業 == RCMD.STKIN))
            {
                if (!String.IsNullOrEmpty(單號)) condition += " 單號='" + 單號 + "' AND ";
                if (!String.IsNullOrEmpty(編號)) condition += " 入庫編號='" + 編號 + "' AND ";

                queryString = @"SELECT  
                               *  FROM[dbo].[StockInListChgLog] " +
                " WHERE " + condition + "   1=1";
            }
            else if ((執行作業 == RCMD.STKOT))
            {
                if (!String.IsNullOrEmpty(單號)) condition += " 單號='" + 單號 + "' AND ";
                if (!String.IsNullOrEmpty(編號)) condition += " 出庫編號='" + 編號 + "' AND ";

                queryString = @"SELECT * FROM [dbo].[StockOutListChgLog]" + "  WHERE " + condition + "   1=1 ";
            }

            try
            {
                d = DbConnection(_ConnectionString, queryString, new string[] { });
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
            return d;
        }
        public virtual Boolean Check單號Exists(String order_no, RCMD r)
        {
            string _ConnectionString = Constr();
            string queryString = "";
            if ((r == RCMD.STKIN))
            {
                queryString = "SELECT * FROM  dbo.StockInList WHERE 單號='" + order_no + "' ";
            }
            else if ((r == RCMD.STKOT))
            {
                queryString = "SELECT * FROM  dbo.StockOutList WHERE 單號='" + order_no + "' ";
            }
            
            else if (r == RCMD.MIS_CONTRACT)
            {
                queryString = "SELECT * FROM  dbo.MiscellaneousListContract WHERE 合約單號='" + order_no + "' ";
            }
            else if (r == RCMD.MIS_ORDERS)
            {
                queryString = "SELECT * FROM  dbo.MiscellaneousListOrders WHERE 單號='" + order_no + "' ";
            }
            else if (r == RCMD.PALLET_RENTAL)
            {
                queryString = "SELECT * FROM  dbo.PalletRentalOutLog WHERE 單號='" + order_no + "' ";
            }
            else if (r == RCMD.PALLET_RENT_CONTRACT)
            {
                queryString = "SELECT * FROM  dbo.PalletRentContract WHERE 合約單號='" + order_no + "' ";
            }
            else if (r == RCMD.BILLING_NO)
            {
                queryString = "SELECT * FROM  dbo.BillingList WHERE 結帳單號='" + order_no + "' ";
            }
            else if (r == RCMD.MATERIALS_TRANSFER)
            {
                queryString = "SELECT * FROM  dbo.MaterialsTransfer WHERE 單號='" + order_no + "' ";
            }
            else
            {
                queryString = "";

            }


            try
            {
                DataTable dt = DbConnection(_ConnectionString, queryString, new string[] { });
                if (dt.Rows.Count >= 1) return true;
                else return false;

            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                throw ex;
                return false;
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}" + queryString);
            }

        }

        public DataTable Get出入庫總表(DateTime? 區間起, DateTime? 區間訖, String 物料編號="", String 物料品名="")
        {
            DataTable dt = null;
            string _ConnectionString = Constr();

            string condition = " AND 1=1 "; 
            if (!string.IsNullOrEmpty(物料編號))
            {
                condition += " AND 物料編號 like '%" + 物料編號 + "%' "; 
            }
            if (!string.IsNullOrEmpty(物料品名))
            {
                condition += " AND 物料品名 like '%" + 物料品名 + "%' ";
            }

            String queryString = @"DECLARE @Tmp入庫Table1 TABLE (
                        物料編號 nvarchar(60)　NOT NULL,
                        總入庫數量 float NOT NULL );
                        INSERT INTO  @Tmp入庫Table1 (物料編號, 總入庫數量)
                        select 物料編號,  sum(數量) as 總入庫數量  from StockInListPalletHistory 
                        where   入庫日期<= '" + 區間訖.Value.ToString("yyyy/MM/dd HH:mm:ss") + @"' AND 入庫日期>= '"
                        + 區間起.Value.ToString("yyyy/MM/dd HH:mm:ss") + "'  AND 狀態='已入庫' " + condition + 
                        @"group by 物料編號
                        
                        INSERT INTO  @Tmp入庫Table1 (物料編號, 總入庫數量)
                        select 物料編號,  sum(數量) as 總入庫數量  from StockInListPallet
                        where   入庫日期<= '" + 區間訖.Value.ToString("yyyy/MM/dd HH:mm:ss") + @"' AND 入庫日期>= '"
                        + 區間起.Value.ToString("yyyy/MM/dd HH:mm:ss") + "'  AND  狀態='已入庫' " + condition + 
                        @"group by 物料編號

                        DECLARE @Tmp入庫Table TABLE (
                        物料編號 nvarchar(60)　NOT NULL,
                        總入庫數量 float NOT NULL );
                        INSERT INTO  @Tmp入庫Table (物料編號, 總入庫數量)
                        select 物料編號,  sum(總入庫數量) as 總入庫數量  from @Tmp入庫Table1                        
                        group by 物料編號

                        DECLARE @Tmp出庫Table1 TABLE (
                            物料編號 nvarchar(60)　NOT NULL,
                            總出庫數量 float NOT NULL );
                        INSERT INTO  @Tmp出庫Table1 (物料編號, 總出庫數量)
                        select 物料編號,  sum(數量) as 總出庫數量  from StockOutRequestListPalletHistory 
                        where   出庫日期<= '" + 區間訖.Value.ToString("yyyy/MM/dd HH:mm:ss") + @"' AND 出庫日期>= '"
                        + 區間起.Value.ToString("yyyy/MM/dd HH:mm:ss") + "' AND 狀態='已出庫' " + condition +
                        @"group by 物料編號

                        INSERT INTO  @Tmp出庫Table1 (物料編號, 總出庫數量)
                        select 物料編號,  sum(數量) as 總出庫數量  from StockOutRequestListPallet
                        where   出庫日期<= '" + 區間訖.Value.ToString("yyyy/MM/dd HH:mm:ss") + @"' AND 出庫日期>= '"
                        + 區間起.Value.ToString("yyyy/MM/dd HH:mm:ss") + "' AND  狀態='已出庫' " + condition +
                        @"group by 物料編號

                        DECLARE @Tmp出庫Table TABLE (
                            物料編號 nvarchar(60)　NOT NULL,
                            總出庫數量 float NOT NULL );
                        INSERT INTO  @Tmp出庫Table (物料編號, 總出庫數量)
                        select 物料編號,  sum(總出庫數量) as 總出庫數量  from @Tmp出庫Table1                         
                        group by 物料編號

                        DECLARE @Tmp庫存總表Table TABLE (
                                物料編號 nvarchar(60)　NOT NULL,
                                物料品名 nvarchar(60)　NOT NULL,
						        庫存 float  );
                        INSERT INTO  @Tmp庫存總表Table (物料編號,物料品名,庫存) 
                        select  物料編號, 物料品名, sum(Material.數量) as 庫存 
                        from Material  where 1=1   " + condition +
                        @" group by Material.物料編號, 物料品名

                        DECLARE @Tmp入庫總表Table TABLE (
                            物料編號 nvarchar(60)　NOT NULL,
                            物料品名 nvarchar(60)　NOT NULL,
						    庫存 float , 
						    總入庫數量 float );

                        INSERT INTO  @Tmp入庫總表Table (物料編號,物料品名,庫存, 總入庫數量) 
                            select [@Tmp庫存總表Table].物料編號, [@Tmp庫存總表Table].物料品名,  [@Tmp庫存總表Table].庫存, cASE WHEN [@Tmp入庫Table].總入庫數量 IS NULL THEN 0 ELSE [@Tmp入庫Table].總入庫數量  END
                            from @Tmp庫存總表Table LEFT outer join @Tmp入庫Table  
                            on [@Tmp庫存總表Table].物料編號 = [@Tmp入庫Table].物料編號

                        DECLARE @Tmp出入酷總表Table TABLE (
                            物料編號 nvarchar(60)　NOT NULL,
                            物料品名 nvarchar(60)　NOT NULL,
						    庫存 float , 
						    總入庫數量 float, 
						    總出庫數量 float );

                        INSERT INTO  @Tmp出入酷總表Table (物料編號,物料品名,庫存, 總入庫數量,總出庫數量) 
                        select [@Tmp入庫總表Table].物料編號, [@Tmp入庫總表Table].物料品名, [@Tmp入庫總表Table].庫存 , 
                                [@Tmp入庫總表Table].總入庫數量, 
                        CASE WHEN [@Tmp出庫Table].總出庫數量 IS NULL THEN 0 ELSE [@Tmp出庫Table].總出庫數量  END
                        from @Tmp入庫總表Table LEFT outer join @Tmp出庫Table  
                        on [@Tmp入庫總表Table].物料編號 = [@Tmp出庫Table].物料編號

                        select * from @Tmp出入酷總表Table ";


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
    }
}
