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
  

    public class 挪位單狀態_單號_入帳_Converter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            String 單號 = (String)value.ToString().Trim();

            String 未處理 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
            String 已結束 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);
            String 已取消 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);

            ChgLocList list = db.ChgLocLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
            if (list != null)
            {
                if (list.狀態.Equals(已結束) || list.狀態.Equals(已取消))
                {
                    return false;
                }
                return true;

            }
            else
            {
                return false;
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
