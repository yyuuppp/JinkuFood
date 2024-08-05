using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    public class 建立入庫單_物料_刪除_Converter : IMultiValueConverter
    {
        
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            String 單號 = (String)values[0];
            String 物料編號 = (String)values[1];
            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Boolean 已有處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號) &&  s.狀態.Equals(未處理) == false).Any();
            if (已有處理)
            {
                return false;
            }
            return true;

            //int total = (int)values[0];
            //if (total <= 1)
            //{
            //    return false;
            //} 
            //else return true;

        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}