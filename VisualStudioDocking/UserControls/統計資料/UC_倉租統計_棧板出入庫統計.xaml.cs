using System;
using System.Collections.Generic;
using System.Data;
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
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.倉租統計
{
    /// <summary>
    /// Interaction logic for UC_倉租統計_棧板出入庫統計.xaml
    /// </summary>
    public partial class UC_倉租統計_棧板出入庫統計 : UserControl
    {

        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt出入庫統計 = null;

        public UC_倉租統計_棧板出入庫統計()
        {
            InitializeComponent();
            Loaded += frm倉租統計_棧板出入庫統計_Load;
        }

        private void frm倉租統計_棧板出入庫統計_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                dtpicker記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                dtpicker記帳日迄.SelectedDate = DateTime.Today;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!dtpicker記帳日起.SelectedDate.HasValue || !dtpicker記帳日迄.SelectedDate.HasValue)
                {
                    MessageBox.Show("請選擇完整日期區間", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                DateTime 記帳日起 = new DateTime(
                    dtpicker記帳日起.SelectedDate.Value.Year,
                    dtpicker記帳日起.SelectedDate.Value.Month,
                    dtpicker記帳日起.SelectedDate.Value.Day,
                    0, 0, 0);

                DateTime 記帳日迄 = new DateTime(
                    dtpicker記帳日迄.SelectedDate.Value.Year,
                    dtpicker記帳日迄.SelectedDate.Value.Month,
                    dtpicker記帳日迄.SelectedDate.Value.Day,
                    23, 59, 59);

                dt出入庫統計 = mysql.GetStorageStatistics("", "", "", "", 記帳日起, 記帳日迄);

                grid出入庫統計.ItemsSource = null;

                if (dt出入庫統計 == null)
                    return;

                grid出入庫統計.ItemsSource = dt出入庫統計.DefaultView;
                grid出入庫統計.UpdateLayout();

                HideColumn("結存倉租儲位數量");
                HideColumn("結存貨品數量");
                HideColumn("結存板租數量");
                HideColumn("入庫貨品數量");
                HideColumn("出庫貨品數量");

                HideColumn("倉租數量");
                HideColumn("貨品數量");
                HideColumn("板租數量");

                HideColumn("倉租單價");
                HideColumn("入庫單價");
                HideColumn("出庫單價");
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void HideColumn(string columnName)
        {
            foreach (DataGridColumn column in grid出入庫統計.Columns)
            {
                if (column.Header != null &&
                    string.Equals(column.Header.ToString(), columnName, StringComparison.Ordinal))
                {
                    column.Visibility = Visibility.Collapsed;
                    break;
                }
            }
        }
    }
}