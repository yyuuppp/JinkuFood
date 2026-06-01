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
    public class 需求單狀態_物料_取消_Converter : IMultiValueConverter
    {
        //挑選庫存時 
        // 建立出庫單A_挑選庫存_出庫數量_Converter 當輸入出庫數量的文字更改時  啟動func On數量更改()  
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            
                String 單號 = (String)values[0];
                int 序號 = (int)values[1];

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL); 
                String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA); 


                Boolean 可以取消 = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && ( s.狀態.Equals(未處理) || s.狀態.Equals(已派送PDA)) ).Any();
                if (可以取消)
                {
                    return true;
                } else 
                return false;
            
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}