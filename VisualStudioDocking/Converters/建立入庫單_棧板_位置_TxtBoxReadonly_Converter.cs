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
    public class 建立入庫單_棧板_位置_TxtBoxReadonly_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
                String 狀態 = (String)value;

                if (狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    return false;
                }
                //沒有存到DB 一律可刪除 

                return true;
            
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
