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
    public class 出庫單狀態_棧板_取消派送_Converter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            String 單號 = (String)values[0];
            int 序號 = (int)values[1];
            int 次序號 = (int)values[2];
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


            String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);

            Boolean 有已派送PDA = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.次序號 == 次序號 && s.狀態.Equals(已派送PDA)).Any();
            if (有已派送PDA)
            {
                return true;
            }
            return false;

        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
