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
    public class 建立入庫單_Material預設儲位位置_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var a = (倉儲種類)value;

            if (a == 倉儲種類.BASIC)
            {
                return "預設儲位位置";
            }
            else
                return "預設儲架位置";



        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
