using System;
using System.Collections.Generic;
//using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    public class 查詢儲位總表_CellForeColor_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            TaiJinnEntities db = new TaiJinnEntities( new Model1_Func().BuildConnectionString());

            //string p = (string)parameter;
            //Loc item = (Loc)value; 
            String a = (String)value;

            if (String.IsNullOrEmpty(a)) return Brushes.Blue;
            if (a.Contains("A0101"))
            {
                var b = 0;
            }

            Boolean 已有貨 = db.Materials.Where(s => s.位置.Equals(a) && s.數量 > 0).Any();
            if (已有貨)
            {
                return Brushes.Red;

            }
            return Brushes.Blue;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
