using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;

namespace VisualStudioDocking.Converters
{
    public class 查詢庫存_客戶編號_Visibility_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            Boolean 支援需求單 = Boolean.Parse(value.ToString().Trim());
            if (支援需求單)
            {
                return Visibility.Collapsed;
            }
            else
                return Visibility.Visible;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
