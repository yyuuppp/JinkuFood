using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace VisualStudioDocking.Model.SQLDB
{
    public class EF
    {
        public static void Rtrn單號序號(單號種類 a, String 工單單號)
        {
            String 種類 = "";
            if (String.IsNullOrEmpty(工單單號)) return;
            //日期一定已經是當日 不用處理 
            //double check 若舊序號沒有存在DB. 且db內和舊序號一樣(沒有其他人取走) 則將其-1 回存到db 
            int int序號 = 0;
            String s = 工單單號.Substring(工單單號.Length - 2); //末4碼 
            int序號 = int.Parse(s);

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            if (a == 單號種類.STKIN)
            {
                種類 = "入庫單";
            }
            else if (a == 單號種類.STKOT)
            {
                種類 = "出庫單";
            }
            else if (a == 單號種類.INVENTORY)
            {
                種類 = "盤點單";
            }
            else if (a == 單號種類.MATERIALNO)
            {
                種類 = "物料編號";
            }

            SerialNo sn = db.SerialNoes.Where(s => s.種類.Equals(種類)).FirstOrDefault();
            String 序號 = "";
            String 日期 = "";

            if (int.Parse(sn.序號) != int序號) return; //已經有人領走後面的號碼, 不能歸還 

            sn.序號 = (int序號 - 1).ToString("00");

            db.SaveChanges();
        }

        public static int getMax入庫編號流水號()

        {
            String 種類 = HelpFul_Enum.GetDescript(單號種類.STK_IN_SERIALNO); // "入庫編號流水號";
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


            SerialNo sn = db.SerialNoes.Where(s => s.種類.Equals(種類)).OrderByDescending(s => s.序號).FirstOrDefault();

            string max序號 = sn.序號;
            string max日期 = sn.日期;

            String 序號 = "";

            int iMax序號 = 0;
            int new序號 = 0;
            if (int.TryParse(sn.序號, out iMax序號))
            {
                if (iMax序號 > 99999)
                {
                    iMax序號 = 0;
                }

                new序號 = iMax序號 + 1;
                sn.序號 = new序號.ToString();
                db.SaveChanges();

            }
            return new序號;

        }
        public static String Get入庫編號流水號(String 入庫根號)
        {
            int new流水號 = getMax入庫編號流水號();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            String new入庫編號 = "";
            while (true)
            {
                new入庫編號 = 入庫根號 + "_" + new流水號.ToString("00000");
                if (db.Materials.Where(s => s.入庫編號.Equals(new入庫編號)).Any())
                {
                    new流水號 = getMax入庫編號流水號();
                }
                else
                {
                    break;
                }
            }


            return new入庫編號;
        }
        public static String Get單號序號(單號種類 a)
        {
            String 種類 = "";
            using (var db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                if (a == 單號種類.STKIN)
                {
                    種類 = "入庫單";
                }
                else if (a == 單號種類.STKOT)
                {
                    種類 = "出庫單";
                }
                else if (a == 單號種類.INVENTORY)
                {
                    種類 = "盤點單";
                }
                else if (a == 單號種類.MATERIALNO)
                {
                    種類 = "物料編號";
                }

                else if (a == 單號種類.CHG_LOC)
                {
                    種類 = "儲位變更單";

                }
                else if (a == 單號種類.REQUEST)
                {
                    種類 = "需求單";
                }

                SerialNo sn = db.SerialNoes.Where(s => s.種類.Equals(種類)).OrderByDescending(s => s.序號).FirstOrDefault();

                string max序號 = sn.序號;
                string max日期 = sn.日期;

                String 序號 = "";

                DateTime dt = DateTime.ParseExact(max日期, "yyyyMMdd", CultureInfo.InvariantCulture);
                if ((DateTime.Now.Date - dt.Date).Days > 0)
                {
                    //更新序號與日期                                      
                    序號 = "01";
                }
                else
                {
                    序號 = (Int32.Parse(max序號) + 1).ToString("00"); //資料庫的資料抓出來後 自己加1 資料庫存這次用掉的號碼
                }

                String 日期 = DateTime.Now.ToString("yyyyMMdd");
                String 單號序號 = "";
                if (a == 單號種類.REQUEST)
                {
                    單號序號 = "C" + 日期.Substring(2) + "_" + 序號;
                }
                else if (a == 單號種類.STKIN)
                {
                    //單號序號 = 日期 +  序號;
                    單號序號 = "I" + 日期.Substring(2) + "_" + 序號;

                    if (db.StockInLists.Where(s => s.單號.Equals(單號序號)).Any() || db.StockInListHistories.Where(s => s.單號.Equals(單號序號)).Any())
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.STKOT)
                {
                    單號序號 = "O" + 日期.Substring(2) + "_" + 序號;
                    if (db.StockOutLists.Where(s => s.單號.Equals(單號序號)).Any() || db.StockOutListHistories.Where(s => s.單號.Equals(單號序號)).Any())
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.INVENTORY)
                {
                    單號序號 = "Z" + 日期.Substring(2) + "_" + 序號;
                    if (db.InventoryLists.Where(s => s.單號.Equals(單號序號)).Any() || db.InventoryListHistories.Where(s => s.單號.Equals(單號序號)).Any())
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }
                else if (a == 單號種類.CHG_LOC)
                {
                    單號序號 = "CL" + 日期.Substring(2) + "_" + 序號;
                    if (db.ChgLocListHistories.Where(s => s.單號.Equals(單號序號)).Any() || db.ChgLocListHistories.Where(s => s.單號.Equals(單號序號)).Any())
                    {
                        throw new Exception("單號重複[" + 單號序號 + "]");
                    }
                }

                String 舊序號 = sn.序號;
                String 新序號 = 序號;
                sn.序號 = 序號;
                sn.日期 = 日期;
                db.SaveChanges();

                return 單號序號;
            }


        }
    }
}
