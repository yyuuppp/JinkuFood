using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace VisualStudioDocking.Converters
{
    public class 查詢儲位總表_CellFontWeight_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            String 位置 = (String)value.ToString().Trim();

            if (位置.Contains("A0101"))
            {
                var a = 0;
            }

            Boolean 已有貨 = db.Materials.Where(s => s.位置.Equals(位置) && s.數量 > 0).Any();
            if (已有貨)
                return FontWeights.Bold;
            else
                return FontWeights.Normal; 
           //     return ((bool)value) ? FontWeights.Bold : FontWeights.Normal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (FontWeight)value == FontWeights.Bold;
        }
    }
}
