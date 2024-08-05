using Prism.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    public class PalletDataConverter : IMultiValueConverter
    {

        //選擇出庫物料  
        //顯示下方的棧板清單 
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            try
            {
                if (values.Length == 0) return null;
                if (values[0] == null) return null;
                if (values[1] == null) return null;
                if (values[2] == null) return null;
                //if ((Boolean)values[2] == false) return null;
                var material = (StockOutListMaterial)values[0]; //所選物料 
                var list = (ObservableCollection<StockOutListPallet>)values[1]; //所有的清單(包含各個物料) 
                //var isDirty = (Boolean)values[2];
                //values[2] = false; 
                return list.Where(s => s.序號 == material.序號).ToList(); //篩選該物料的清單  
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return null; 
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            string[] values = null;
            if (value != null)
                return values = value.ToString().Split(' ');
            return values;
        }
        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    var material = (StockOutListMaterial)parameter;
        //    var list = (ObservableCollection<StockOutListPallet>) value; 
        //    return list.Where(s=>s.序號 == material.序號).ToList();
        //    //if (value == null)
        //    //    return DependencyProperty.UnsetValue;
        //    //DateTime date = (DateTime)value;
        //    //return date.ToString("yyyy-MM-dd");
        //}
        ////当值从绑定目标传播给绑定源时，调用此方法ConvertBack
        //public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    string str = value as string;
        //    DateTime txtDate;
        //    if (DateTime.TryParse(str, out txtDate))
        //    {
        //        return txtDate;
        //    }
        //    return DependencyProperty.UnsetValue;
        //}
    }
}
