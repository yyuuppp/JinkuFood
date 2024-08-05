using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace VisualStudioDocking.Converters
{
    public class RowToVisibleConverter : MarkupExtension, IValueConverter
    {
        static RowToVisibleConverter converter;

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            FrameworkElement row = value as FrameworkElement;
            //DataGridRow row = value as DataGridRow; 

            if (((FrameworkElement)value).DataContext is StockInListMaterial)
            {
                StockInListMaterial m = ((StockInListMaterial) ((FrameworkElement)value).DataContext);
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                int totalcounts = db.StockInListMaterials.Where(s => s.單號.Equals(m.單號)).Count() ; 
                if ((m.序號 == null) || (m.序號 == totalcounts))
                {
                    return Visibility.Visible; 
                }
                return Visibility.Collapsed; 
            }
            return Visibility.Collapsed;
            //while (!(row is DataGrid))
            //{
            //    row = (FrameworkElement)row.Parent;
            //}

            //int idx =  ((DataGridRow )value).GetIndex(); 
            //if (((DataGrid)row).Items.Count== idx -1)
            //{
            //    return true; 
            //}
            //return false; 
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (converter == null) converter = new RowToVisibleConverter();
            return converter;
        }

        public RowToVisibleConverter()
        {
        }
    }
}
