using BespokeFusion;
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
    public class 需求單狀態_單號_取消_Converter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                String 單號 = (String)value.ToString().Trim();

                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                Boolean 已有處理 = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) && s.狀態.Equals(未處理) == false).Any();
                if (已有處理)
                {
                    return false;
                }
                return true;
            
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}