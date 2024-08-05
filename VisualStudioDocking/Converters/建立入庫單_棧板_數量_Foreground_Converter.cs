using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    

    public class 建立入庫單_棧板_數量_Foreground_Converter: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            String 狀態 = (String)value;

            if (狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) || 狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)))
            {
                return new SolidColorBrush(Colors.DarkGray);
            }
            else if (狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
            {
                return new SolidColorBrush(Colors.DarkGray);

            }
            else if (狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
            {
                return new SolidColorBrush(Colors.DarkGray);

            }
 
            //沒有存到DB 一律可刪除 

            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
