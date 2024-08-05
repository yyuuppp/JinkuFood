using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB; 

namespace VisualStudioDocking.Model.SQLDB
{
    public partial class SQLDB
    {

        public void Rtrn單號序號(單號種類 a, String 工單單號)
        {
            try
            {
                if (String.IsNullOrEmpty(工單單號)) return;
                //日期一定已經是當日 不用處理 
                //double check 若舊序號沒有存在DB. 且db內和舊序號一樣(沒有其他人取走) 則將其-1 回存到db 
                int int序號 = 0;
                String s = 工單單號.Substring(工單單號.Length - 4); //末四碼 
                int序號 = int.Parse(s);

                DataTable d = null;
                string _ConnectionString = Constr();
                string condition = "";
                string queryString = "";
                if (a == 單號種類.REQUEST)
                {
                    condition = "種類 = '需求單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.STKIN)
                {
                    condition = "種類 = '入庫單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.STKOT)
                {
                    condition = "種類 = '出庫單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.INVENTORY)
                {
                    condition = "種類 = '盤點單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.PICKING)
                {
                    condition = "種類 = '領料單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.MIS_CONTRACT)
                {
                    condition = "種類 = '雜項合約單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.MISCELLANEOUE)
                {
                    condition = "種類 = '雜項單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.PALLET_RENT_ORDER_NO)
                {
                    condition = "種類 = '棧板外租單號'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.PALLET_RENT_CONTRACT_NO)
                {
                    condition = "種類 = '棧板合約單號'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.BILLING)
                {
                    condition = "種類 = '結帳單'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }
                else if (a == 單號種類.MATERIALS_TRANSFER_NO)
                {
                    condition = "種類 = '庫存移轉單號'";
                    queryString = "SELECT * FROM dbo.SerialNo where " + condition;
                }

                String 序號 = "";
                String 日期 = "";

                d = DbConnection(_ConnectionString, queryString, new string[] { });
                if (int.Parse(d.Rows[0]["序號"].ToString()) != int序號) return; //已經有人領走後面的號碼, 不能歸還 

                //取得lock key 
                while (true)
                {

                    String LockKey = "";
                    String LockTime = "";

                    d = DbConnection(_ConnectionString, queryString, new string[] { });
                    foreach (DataRow row in d.Rows)
                    {
                        LockKey = row["LockKey"].ToString();
                        LockTime = row["LockTime"].ToString();
                        序號 = row["序號"].ToString();
                        日期 = row["日期"].ToString();
                    }
                    if (LockKey.Equals("False"))
                    {
                        //yyyy/MM/dd HH:mm:ss

                        queryString = "UPDATE dbo.SerialNo SET LockKey='True' ," +
                            " LockTime='" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "'  where " + condition;
                        DbConnection(_ConnectionString, queryString, new string[] { });
                        break;
                    }
                    else
                    {

                        DateTime dt = DateTime.Parse(LockTime);  //DateTime.ParseExact(LockTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        if ((DateTime.Now - dt).TotalSeconds > 60)
                        {  //超時太久 reset. 

                            queryString = "UPDATE dbo.SerialNo SET LockKey='True' ," +
                           " LockTime='" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "'  where " + condition;
                            DbConnection(_ConnectionString, queryString, new string[] { });
                            break;
                        }
                    }

                }

                //
                queryString = "UPDATE dbo.SerialNo SET LockKey='False', 序號='" + (int序號 - 1).ToString("0000") + "' " +
                       "  WHERE " + condition;

                DbConnection(_ConnectionString, queryString, new string[] { });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {
                LogWriter.WriteTraceLog("{" + MethodBase.GetCurrentMethod().Name + "}");
            }

        }

        virtual public String Get單號序號(單號種類 a)
        {
            DataTable d = null;
            string _ConnectionString = Constr();
            string condition = "";
            string queryString = "";
            string 單號序號 = "";

            if (a == 單號種類.REQUEST)
            {
                condition = "種類 = '需求單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.STKIN)
            {
                condition = "種類 = '入庫單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.STKOT)
            {
                condition = "種類 = '出庫單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.INVENTORY)
            {
                condition = "種類 = '盤點單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.MATERIALNO)
            {
                condition = "種類 = '物料編號'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.PICKING)
            {
                condition = "種類 = '領料單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.MATERIALNO)
            {
                condition = "種類 = '領料單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.CHG_LOC)
            {
                condition = "種類 = '儲位變更單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.MISCELLANEOUE)
            {
                condition = "種類 = '雜項單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.BILLING)
            {
                condition = "種類 = '結帳單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            //單號種類.CHG_STKIN_AMOUNT
            else if (a == 單號種類.CHG_STKIN_AMOUNT)
            {
                condition = "種類 = '入庫數量變更單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.CHG_STKOT_AMOUNT)
            {
                condition = "種類 = '出庫數量變更單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.MIS_CONTRACT)
            {
                condition = "種類 = '雜項合約單'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.PALLET_RENT_ORDER_NO)
            {
                condition = "種類 = '棧板外租單號'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.PALLET_RENT_CONTRACT_NO)
            {
                condition = "種類 = '棧板合約單號'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }
            else if (a == 單號種類.MATERIALS_TRANSFER_NO)
            {
                condition = "種類 = '庫存移轉單號'";
                queryString = "SELECT * FROM dbo.SerialNo where " + condition;
            }

            String 序號 = "";
            String 日期 = "";
            while (true)
            {

                String LockKey = "";
                String LockTime = "";

                d = DbConnection(_ConnectionString, queryString, new string[] { });
                foreach (DataRow row in d.Rows)
                {
                    LockKey = row["LockKey"].ToString();
                    LockTime = row["LockTime"].ToString();
                    序號 = row["序號"].ToString();
                    日期 = row["日期"].ToString();
                }
                if (LockKey.Equals("False"))
                {
                    //yyyy-MM-dd HH:mm:ss

                    queryString = "UPDATE dbo.SerialNo SET LockKey='True' ," +
                        " LockTime='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'  where " + condition;
                    DbConnection(_ConnectionString, queryString, new string[] { });
                    break;
                }
                else
                {

                    DateTime dt = DateTime.Parse(LockTime);  //DateTime.ParseExact(LockTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                    if ((DateTime.Now - dt).TotalSeconds > 60)
                    {  //超時太久 reset. 

                        queryString = "UPDATE dbo.SerialNo SET LockKey='True' ," +
                       " LockTime='" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'  where " + condition;
                        DbConnection(_ConnectionString, queryString, new string[] { });
                        break;
                    }
                }

            }
            try
            {
                DateTime dt = DateTime.ParseExact(日期, "yyyyMMdd", CultureInfo.InvariantCulture);
                if ((DateTime.Now.Date - dt.Date).Days > 0)
                {
                    //更新序號與日期                                      
                    序號 = "0001";
                }
                else
                {
                    序號 = (Int32.Parse(序號) + 1).ToString("0000"); //資料庫的資料抓出來後 自己加1 資料庫存這次用掉的號碼
                }

                日期 = DateTime.Now.ToString("yyyyMMdd");
                if (a == 單號種類.REQUEST)
                {
                    單號序號 = "C" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.STKIN)
                {
                    //單號序號 = 日期 +  序號;
                    單號序號 = "I" + 日期.Substring(2) + "_" + 序號;
                    if (Check單號Exists(單號序號, RCMD.STKIN) == true)
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.STKOT)
                {
                    單號序號 = "O" + 日期.Substring(2) + "_" + 序號;
                    if (Check單號Exists(單號序號, RCMD.STKOT) == true)
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.INVENTORY)
                {
                    單號序號 = "Z" + 日期.Substring(2) + "_" + 序號;
                    if (Check單號Exists(單號序號, RCMD.INVENTORY) == true)
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.MATERIALNO)
                {
                    單號序號 = "M" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.PICKING)
                {
                    單號序號 = "P" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.CHG_LOC)
                {
                    單號序號 = "H" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.MISCELLANEOUE)
                {
                    單號序號 = "S" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.BILLING)
                {
                    單號序號 = "B" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.CHG_STKIN_AMOUNT)
                {
                    單號序號 = "CI" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.CHG_STKOT_AMOUNT)
                {
                    單號序號 = "CO" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.MIS_CONTRACT)
                {
                    單號序號 = "MS" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.PALLET_RENT_ORDER_NO)
                {
                    單號序號 = "PLRO" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.PALLET_RENT_CONTRACT_NO)
                {
                    單號序號 = "PLCT" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.MATERIALS_TRANSFER_NO)
                {
                    單號序號 = "MT" + 日期.Substring(2) + "_" + 序號;
                }

                queryString = "UPDATE dbo.SerialNo SET LockKey='False', 序號='" + 序號 + "'," +
                      " 日期='" + DateTime.Now.ToString("yyyyMMdd") + "' WHERE " + condition;


                DbConnection(_ConnectionString, queryString, new string[] { });

                return 單號序號;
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

            return "";

        }
    }
}
