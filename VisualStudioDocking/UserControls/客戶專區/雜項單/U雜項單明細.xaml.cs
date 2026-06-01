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
using Microsoft.Win32;
namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for U雜項單明細.xaml
    /// </summary>
    public partial class U雜項單明細 : UserControl
    {



        private readonly SQLDB mysql = new SQLDB();
        private DataTable dt客戶名 = null;
        private DataTable dt所有雜項單 = null;
        private bool _initialized = false;

        public U雜項單明細()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                dt記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                dt記帳日迄.SelectedDate = DateTime.Today;

                Loading客戶名();
                UpdateGrid雜項單列表();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
            cbo客戶編號.DisplayMemberPath = "客戶編號";
            cbo客戶編號.SelectedValuePath = "客戶編號";
            cbo客戶編號.SelectedIndex = -1;
            cbo客戶編號.Text = string.Empty;
        }

        private void UpdateGrid雜項單列表()
        {
            try
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null
                    ? string.Empty
                    : cbo客戶編號.SelectedValue.ToString();

                if (!dt記帳日起.SelectedDate.HasValue || !dt記帳日迄.SelectedDate.HasValue)
                {
                    MessageBox.Show("請先選擇記帳日期區間", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime 記帳日起 = new DateTime(
                    dt記帳日起.SelectedDate.Value.Year,
                    dt記帳日起.SelectedDate.Value.Month,
                    dt記帳日起.SelectedDate.Value.Day,
                    0, 0, 0);

                DateTime 記帳日迄 = new DateTime(
                    dt記帳日迄.SelectedDate.Value.Year,
                    dt記帳日迄.SelectedDate.Value.Month,
                    dt記帳日迄.SelectedDate.Value.Day,
                    23, 59, 59);

                if (DateTime.Compare(記帳日迄, 記帳日起) < 0)
                {
                    MessageBox.Show("記帳日結束日期少於記帳日開始!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                dt所有雜項單 = mysql.GetMiscellaneousListOrders(
                    "",
                    客戶編號,
                    "",
                    0,
                    記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                    記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));

                grid雜項單列表.ItemsSource = dt所有雜項單.DefaultView;

                foreach (var column in grid雜項單列表.Columns)
                {
                    column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid雜項單列表_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                DataRowView row = grid雜項單列表.SelectedItem as DataRowView;
                if (row == null) return;

                string 單號 = row["單號"]?.ToString() ?? string.Empty;
                // 原本這裡只有取單號，沒有其他動作，先保留
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            UpdateGrid雜項單列表();
        }

        private void btn匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dt所有雜項單 == null || dt所有雜項單.Rows.Count == 0)
                {
                    MessageBox.Show("目前沒有可匯出的資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    Title = "Save export file",
                    FileName = $"雜項單明細_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    DefaultExt = ".csv",
                    AddExtension = true
                };

                bool? result = saveFileDialog.ShowDialog();
                if (result != true || string.IsNullOrWhiteSpace(saveFileDialog.FileName))
                    return;

                ExportToCsv(dt所有雜項單, saveFileDialog.FileName);

                MessageBox.Show("匯出成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void ExportToCsv(DataTable dt, string filePath)
        {
            using (var writer = new System.IO.StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                var columnNames = dt.Columns.Cast<DataColumn>()
                    .Select(c => EscapeCsv(c.ColumnName));
                writer.WriteLine(string.Join(",", columnNames));

                foreach (DataRow row in dt.Rows)
                {
                    var fields = row.ItemArray.Select(field => EscapeCsv(field?.ToString() ?? ""));
                    writer.WriteLine(string.Join(",", fields));
                }
            }
        }

        private string EscapeCsv(string value)
        {
            if (value.Contains("\""))
                value = value.Replace("\"", "\"\"");

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\r") || value.Contains("\n"))
                value = $"\"{value}\"";

            return value;
        }
    }
}