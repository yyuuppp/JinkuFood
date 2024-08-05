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
    public class 入庫單狀態_棧板_取消派送_Converter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            String 單號 = (String)values[0];
            String 入庫編號 = (String)values[1];

            //int 序號 = (int)values[1];
            //int 次序號 = (int)values[2];

            String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Boolean 可回歸 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(入庫編號) && s.狀態.Equals(已派送PDA)).Any();
            if (可回歸)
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
