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
    public class 建立需求單_棧板_刪除_Converter : IMultiValueConverter
    {
        
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                String 單號 = (String)values[0];
                String 借貨單編號 = (String)values[1];
                String 狀態 = (String)values[2];
                

                String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);

                if (!String.IsNullOrEmpty(借貨單編號) && !借貨單編號.Contains(單號)) return false; //別人已經來借貨一律不可刪
                if (String.IsNullOrEmpty(狀態)) return true;
                if (狀態.Equals(已出庫)) return false; 
                 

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

