using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using VisualStudioDocking.UserControls; 

namespace VisualStudioDocking.Converters
{
    class SelectedControlConverter : IValueConverter
    {

        //目前用不到 
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                if ( ((String)value).Equals("建立入庫單"))
                {
                    return new UserControls.建立入庫單.UC_00建立入庫單(); 
                }
                else if (((String)value).Equals("入庫單狀態"))
                {
                    return new UserControls.UC_00入庫單狀態();
                }
                else if (((String)value).Equals("入庫單歷史資料"))
                {
                    return new UserControls.UC_00入庫單歷史資料();
                }
                else if (((String)value).Equals("客戶管理"))
                {
                    return new UserControls.客戶管理.UC_01設定_客戶管理();
                }
                else if (((String)value).Equals("員工管理"))
                {
                    return new UserControls.UC_01設定_人員管理();
                }
                else if (((String)value).Equals("供應商管理"))
                {
                    return new UserControls.UC_01設定_供應商管理();
                }
                else if (((String)value).Equals("資料庫設定"))
                {
                    return new UserControls.UC_01設定_資料庫設定();
                }
                else if (((String)value).Equals("挪位單作業"))
                {
                    return new UserControls.U挪位單作業();
                }
                else if (((String)value).Equals("挪位歷史資料"))
                {
                    return new UserControls.U挪位單歷史資料();
                }
                else if (((String)value).Equals("選擇_儲位_後退式料架"))
                {
                    return new UserControls.UC_03選擇_儲位_後退式料架();
                }
                //UC_01設定_客戶設定.xaml
            }
            return new UserControls.建立入庫單.UC_00建立入庫單();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return true;
        }
    }
}
