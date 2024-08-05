using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    public class 建立入庫單_棧板_刪除_Converter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            String 單號 = (String)values[0];
            String 入庫編號 = (String)values[1];

            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Boolean 已有處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號)  && s.入庫編號.Equals(入庫編號) &&   s.狀態.Equals(未處理) == false).Any();
            if (已有處理)
            {
                return false;
            }
            return true;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{


        //String 入庫編號 = (String)value;
        //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        //var pallet = db.StockInListPallets.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();

        ////此單已存到db 
        //if (pallet != null)
        //{               
        //    String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

        //    int 最大已執行次序號 = -1; 
        //    if (db.StockInListPallets.Where(s => s.單號.Equals(pallet.單號) && s.序號 == pallet.序號 && !s.狀態.Equals(未處理)).Any())
        //        最大已執行次序號 = db.StockInListPallets.Where(s => s.單號.Equals(pallet.單號) && s.序號 == pallet.序號 && !s.狀態.Equals(未處理)).Max(s => s.次序號); 

        //    if (pallet.次序號 <= 最大已執行次序號)
        //        return Visibility.Collapsed;

        //    if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
        //    {
        //        return Visibility.Visible;
        //    } else 
        //        return Visibility.Collapsed;

        //}

        ////沒有存到DB 一律可刪除 

        //return Visibility.Visible;
        //}

        //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
