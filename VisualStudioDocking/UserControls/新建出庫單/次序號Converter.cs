using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    public class 次序號Converter : IMultiValueConverter
    {
        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            DataGridRow row = values[1] as DataGridRow;
            values[0] = row.GetIndex() + 1; //沒有作用 無法更改source 
            if (row != null)
                return (row.GetIndex() + 1).ToString();
            else
                return -1;

            
        }

        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            object[] array = value as object[];  //不會被呼叫

            throw new NotImplementedException();
        }
    }
}
