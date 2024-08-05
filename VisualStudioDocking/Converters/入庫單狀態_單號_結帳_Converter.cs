using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    internal class 入庫單狀態_單號_結帳_Converter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            String 單號 = (String)value.ToString().Trim();

            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
            String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
            String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
            String PDA執行成功 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PDA_SUCCESS);
           
            String 已入庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN);
            if (單號.Equals("I230905_0011"))
            {
                var a = 0; 
            }
            Boolean 尚有未處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號)
            && (s.狀態.Equals(未處理) == true
            || s.狀態.Equals(已派送PDA)
          
            || s.狀態.Equals(PDA執行成功))).Any();

            if (尚有未處理)
            {
                return false;
            }
            return true;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

