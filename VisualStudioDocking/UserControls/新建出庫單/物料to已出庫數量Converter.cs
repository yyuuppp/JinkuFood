using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    public class 物料to已建立出庫單A_挑選庫存_出庫數量_Converter //: IValueConverter
    {
        /*
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null; 
            StockOutListMaterial material = (StockOutListMaterial)value;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            if (db.StockOutListPallets.Where(s => s.單號.Equals(material.單號) && s.序號 == material.序號 && s.物料編號.Equals(material.物料編號)).Any())
            {
                double 數量 = (double)db.StockOutListPallets.Where(s => s.單號.Equals(material.單號) && s.序號 == material.序號 && s.物料編號.Equals(material.物料編號)).Sum(s => s.數量);
                return 數量.ToString();
            }
            else
                return "0"; 
            //throw new NotImplementedException();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
             throw new NotImplementedException();
        }*/
    }
}
