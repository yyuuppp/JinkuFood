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
   

    public class 挪位單狀態_變更後位置_TxtBoxReadonly_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            String 目前狀態 = (String)value.ToString().Trim();
            String 已創建 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
            //Boolean 已有處理 = db.ChgLocLists.Where(s => s.單號.Equals(單號) && s.狀態.Equals(已創建) == false).Any();
            if (!目前狀態.Equals(已創建))
            {
                return true;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
