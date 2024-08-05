using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Converters
{
    public class 入庫單狀態_單號_修改_Converter : IValueConverter
    {
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return true; 
             
                //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                //String 單號 = (String)value.ToString().Trim();

                //String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                //Boolean 有未處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.狀態.Equals(未處理) == true).Any();
                //if (有未處理)
                //{
                //    return true;
                //}
                //else
                //    return false; 
                 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
