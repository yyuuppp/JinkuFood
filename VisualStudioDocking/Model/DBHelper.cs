using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.Model
{
    public class DBHelper
    {
        public static int GetNext入庫編號(String 單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            String columnname = "";
            
            if (db.StockInLists.Where(s => s.單號.Equals(單號)).Any() ==false )
            {
                return 1;  //error 
            }
            var list = db.StockInLists.Where(s=>s.單號.Equals(單號)).FirstOrDefault();


            List< StockInListPallet> pallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

            
            while (list.LockKey !=null && list.LockKey == true)
            {

                DateTime LockTime = (DateTime)list.LockTime;
                if ((DateTime.Now - LockTime).TotalSeconds > 60)
                {  //超時太久 reset. 
                    list.LockTime = DateTime.Now;
                    break;
                }
            }

            list.LockKey = true; list.LockTime = DateTime.Now;
            db.SaveChanges();

            list = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

            int 流水號 = (int)list.流水號;
            流水號++;

            list.LockKey = false;
            list.流水號 = 流水號;
            //list.日期 = DateTime.Now.ToString("yyyyMMdd");

            db.SaveChanges();
            return 流水號;
        }

        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }
    }
}
