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
    public class 需求單狀態_棧板_取消出庫_Converter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            String 單號 = (String)values[0];
            int 序號 = (int)values[1];
            int 次序號 = (int)values[2];
            String 入庫編號 = (String)values[3];
            int ID = (int)values[4];
            
            String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            StockOutRequestList list = db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
            StockOutRequestListPallet p = db.StockOutRequestListPallets.Where(s => s.ID == ID).FirstOrDefault(); 
            if (list.客戶編號.Equals(p.鎖貨單客戶編號) && String.IsNullOrEmpty(p.借貨單客戶編號) == false && !p.借貨單客戶編號.Equals(list.客戶編號))
            {
                return false;// "借出";
            }


          
            Boolean 已經出庫 = db.StockOutRequestListPallets.Where(s =>
            s.單號.Equals(單號) && s.序號 == 序號 && s.次序號 == 次序號
            && s.入庫編號.Equals(入庫編號) && s.ID == ID && s.狀態.Equals(已出庫) == true).Any();
            if (已經出庫)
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
