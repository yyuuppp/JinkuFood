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
    /// Interaction logic for UC_倉租統計_庫位使用率.xaml
    /// </summary>
    public partial class UC_倉租統計_庫位使用率 : UserControl
    {
         
        SQLDB mysql = new SQLDB();
        private DataTable dt歷史庫存 = null;

        public UC_倉租統計_庫位使用率()
        {
            InitializeComponent();
            Loaded += frm倉租統計_庫位使用率_Load;
        }

        private void frm倉租統計_庫位使用率_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                dtpicker記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                dtpicker記帳日迄.SelectedDate = DateTime.Today;

                Loading倉區();
                Loading儲位名();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading儲位名()
        {
            // 原本 WinForms 這段就是註解掉的，先保留空殼
            // 如果你之後要補「儲位編號」下拉選單，再加回來
        }

        private void Loading倉區()
        {
            DataTable dtStock = new DataTable();
            dtStock.Columns.Add("倉區", typeof(string));
            dtStock.Rows.Add("A");
            dtStock.Rows.Add("B");
            dtStock.Rows.Add("C");
            dtStock.Rows.Add("D");
            dtStock.Rows.Add("S");

            cbo廠區編號.ItemsSource = dtStock.DefaultView;

            if (cbo廠區編號.Items.Count > 0)
                cbo廠區編號.SelectedIndex = 0;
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

                if (cbo廠區編號.SelectedValue == null)
                {
                    MessageBox.Show("請選擇廠區", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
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

                string 廠區 = cbo廠區編號.SelectedValue.ToString();

                // 原本這行在 WinForms 被註解掉，所以目前不會真的抓資料
                // 請依你現在專案實際方法補回來：
                //
                // dt歷史庫存 = mysql.GetLocationOccupyLog(
                //     廠區,
                //     記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                //     記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));
                //
                // 如果你現在已經改成別的方法，就換成新的：
                // dt歷史庫存 = mysql.你的新方法(...);

                grid歷史庫存.ItemsSource = null;

                if (dt歷史庫存 != null)
                    grid歷史庫存.ItemsSource = dt歷史庫存.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dt歷史庫存 == null || dt歷史庫存.Rows.Count == 0)
                {
                    MessageBox.Show("目前沒有可匯出的資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                ExcelHelpers.ExportToExcel(dt歷史庫存, "歷史庫存");
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}