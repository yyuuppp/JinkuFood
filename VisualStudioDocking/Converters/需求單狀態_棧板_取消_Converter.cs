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
    public class 需求單狀態_棧板_取消_Converter : IMultiValueConverter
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

            String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
            String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
            String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
            String PDA執行成功 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PDA_SUCCESS);
            String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);


            Boolean 已有處理 = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) 
            && s.序號 == 序號 && s.次序號 == 次序號 && s.入庫編號.Equals(入庫編號) 
            && s.ID == ID
            && (s.狀態.Equals(已出庫)  || s.狀態.Equals(已取消))).Any();
            if (已有處理)
            {
                return false;
            }

            var p = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 
            && s.次序號 == 次序號 && s.入庫編號.Equals(入庫編號) && s.ID == ID).FirstOrDefault();
            var list = db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

            //被借走了不能cancel 自己用的可以cancel 
            if (list.客戶編號.Equals(p.鎖貨單客戶編號) && String.IsNullOrEmpty(p.借貨單客戶編號) == false)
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