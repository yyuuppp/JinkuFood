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
    public class 入庫單狀態_物料_入帳_Converter : IMultiValueConverter
    {
        //挑選庫存時 
        // 建立出庫單A_挑選庫存_出庫數量_Converter 當輸入出庫數量的文字更改時  啟動func On數量更改()  
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {

            String 單號 = (String)values[0];
            String 物料編號 = (String)values[1]; 
            
            //int 序號 = (int)values[1];
            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Boolean 有未處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號) && s.狀態.Equals(未處理) == true).Any();
            if (有未處理)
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