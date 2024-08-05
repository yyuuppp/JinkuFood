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
    public class 入庫單狀態_棧板_取消_Converter : IMultiValueConverter
    {
        //挑選庫存時 
        // 建立出庫單A_挑選庫存_出庫數量_Converter 當輸入出庫數量的文字更改時  啟動func On數量更改()  
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
           
                String 單號 = (String)values[0];
            String 入庫編號 = (String)values[1];

            //int 序號 = (int)values[1];
            //int 次序號 = (int)values[2];
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                String PDA執行成功 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PDA_SUCCESS);
                String 已入庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN);

                Boolean 已有處理 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(入庫編號) 
                && (s.狀態.Equals(已入庫) || s.狀態.Equals(已取消))).Any();
                if (已有處理)
                {
                    return false;
                }
                return true;
            
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}