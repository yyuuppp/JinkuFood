using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    public class 建立需求單_挑選庫存_可更改TB數量_Converter : IMultiValueConverter
    {
        // <Binding Path="鎖貨單編號" />
                                            //<Binding Path = "借貨單編號" />
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                StockOutRequestList 需求單 = (StockOutRequestList)values[0];
                String 鎖貨單編號 = (String)values[1];
                String 借貨單編號 = (String)values[2];
                String 客戶編號 = (String) values[3];

                //只要有被借走 都不能改 要先刪掉  
                if (String.IsNullOrEmpty(借貨單編號) == false) return false;

                //自己的單 而且沒有被借走 ==> 改成自己的單都不能改, 要刪除 這樣才會去update到material的鎖貨等欄位
                if (鎖貨單編號 != null && 鎖貨單編號.Contains(需求單.單號)) return false;

                //已經被自己鎖貨  
                if (需求單 != null && !String.IsNullOrEmpty(需求單.客戶編號) && 需求單.客戶編號.Equals(客戶編號)) return false; 
                //if (需求單編號 != null && 需求單編號.Contains(需求單.單號)
                //    && 借貨客戶編號.Equals(需求單.客戶編號)) return true;

                ////自己索貨的單 
                //if (需求單.客戶編號 != null && 需求單.客戶編號.Equals(鎖貨客戶編號))
                //    return false;

               

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); return false;
            }

        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
