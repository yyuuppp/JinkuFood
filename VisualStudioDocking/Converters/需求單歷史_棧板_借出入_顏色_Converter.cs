using System;
using System.Collections.Generic;
 
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace VisualStudioDocking.Converters
{
    public class 需求單歷史_棧板_借出入_顏色_Converter : IMultiValueConverter
    {
        //挑選庫存時 
        // 建立出庫單A_挑選庫存_出庫數量_Converter 當輸入出庫數量的文字更改時  啟動func On數量更改()  
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            String 單號 = (String)values[0];
            int 序號 = (int)values[1];
            int 次序號 = (int)values[2];
            String 入庫編號 = (String)values[3];
            int ID = (int)values[4];

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


            var p = db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.次序號 == 次序號 && s.入庫編號.Equals(入庫編號) && s.ID == ID).FirstOrDefault();
            var list = db.StockOutRequestListHistories.Where(s => s.單號.Equals(單號)).FirstOrDefault();

            if (p == null) return new System.Windows.Media.SolidColorBrush(Colors.Black);
            if (list == null) return new System.Windows.Media.SolidColorBrush(Colors.Black);

            //被借走了 
            if (list.客戶編號.Equals(p.鎖貨單客戶編號) && String.IsNullOrEmpty(p.借貨單客戶編號) == false && !p.借貨單客戶編號.Equals(list.客戶編號))
            {
                return new System.Windows.Media.SolidColorBrush(Colors.Red);// SolidColorBrush(Color.Red) ; // "借出";
            }

            if (!list.客戶編號.Equals(p.鎖貨單客戶編號) && list.客戶編號.Equals(p.借貨單客戶編號))
            {
                return new System.Windows.Media.SolidColorBrush(Colors.Blue); //new SolidColorBrush(Color.Blue) ; // "借入";
            }
            return new System.Windows.Media.SolidColorBrush(Colors.Black); //new SolidColorBrush(Color.Black);

        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
