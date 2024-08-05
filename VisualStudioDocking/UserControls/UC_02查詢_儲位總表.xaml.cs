using Spire.Xls;
using Spire.Xls.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
 
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_02查詢_儲位總表.xaml 的互動邏輯
    /// </summary>
    public partial class UC_02查詢_儲位總表 : UserControl
    {
        SQLDB mysql = new SQLDB(); 
        public UC_02查詢_儲位總表()
        {
            InitializeComponent();
            LoadingData(); 
        }

        private void LoadingData()
        {
            Workbook workbook = new Workbook();
            String f = mysql.GetLocationFilePath();
            workbook.LoadFromFile(f, ExcelVersion.Version97to2003);
            Worksheet myWorksheet = workbook.Worksheets[0];

            datagrid儲位.ItemsSource = myWorksheet.ExportDataTable().DefaultView;
            
        }

    }
}
