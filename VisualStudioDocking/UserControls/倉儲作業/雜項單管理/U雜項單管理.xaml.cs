using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace VisualStudioDocking.UserControls.雜項單管理
{
    /// <summary>
    /// Interaction logic for UC_05倉儲作業_雜項單管理.xaml
    /// </summary>
    public partial class U雜項單管理 : UserControl
    {
        public U雜項單管理()
        {
            InitializeComponent();
        }

        private readonly SQLDB mysql = new SQLDB();
        private readonly FORM_TYPE a;

        private DataTable dt客戶名 = null;
        private DataTable dt所有雜項單 = null;
        private ICollectionView _comboView;

        public U雜項單管理(PaneViewModel b)
        {
            InitializeComponent();
            if (b.Header.Contains("歷史"))
            {
                lblTitle.Content = "雜項單歷史";
                a = FORM_TYPE.HISTORY;
            }
            else
            {
                lblTitle.Content = "雜項單管理";
                a = FORM_TYPE.MANAGE;
            }
            
            Loaded += frm倉儲作業_雜項單管理_Loaded;
            
        }

        private void frm倉儲作業_雜項單管理_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dt記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                dt記帳日迄.SelectedDate = DateTime.Today;

                Loading客戶名();
                //Hook客戶編號Filter();

                if (a == FORM_TYPE.MANAGE)
                {
                    //this.Title = "雜項單管理";
                    txt標題.Text = "雜項單列表";
                    UpdateGrid雜項單列表();
                }
                else
                {
                    //this.Title = "雜項單歷史";
                    txt標題.Text = "雜項單列表";

                    btn修改雜項單.Visibility = Visibility.Collapsed;
                    btn刪除雜項單.Visibility = Visibility.Collapsed;
                    btm建立雜項單.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            try
            {
                dt客戶名 = mysql.GetCustomerInfo();

                cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
                cbo客戶編號.SelectedIndex = -1;
                cbo客戶編號.Text = "";
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        //private void Hook客戶編號Filter()
        //{
        //    _comboView = CollectionViewSource.GetDefaultView(cbo客戶編號.ItemsSource);

        //    cbo客戶編號.AddHandler(TextBox.TextChangedEvent,
        //        new TextChangedEventHandler((s, e) =>
        //        {
        //            if (_comboView == null) return;

        //            string keyword = cbo客戶編號.Text?.Trim() ?? string.Empty;

        //            _comboView.Filter = obj =>
        //            {
        //                if (string.IsNullOrWhiteSpace(keyword))
        //                    return true;

        //                if (obj is DataRowView row)
        //                {
        //                    string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
        //                    string 客戶名 = row["客戶名"]?.ToString() ?? "";

        //                    return 客戶編號.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
        //                        || 客戶名.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        //                }

        //                return true;
        //            };

        //            _comboView.Refresh();
        //            cbo客戶編號.IsDropDownOpen = true;
        //        }));
        //}

        private string GetSelected客戶編號()
        {
            if (cbo客戶編號.SelectedValue != null)
                return cbo客戶編號.SelectedValue.ToString();

            if (!string.IsNullOrWhiteSpace(cbo客戶編號.Text))
                return cbo客戶編號.Text.Trim();

            return "";
        }

        private DataRowView GetCurrentRowView()
        {
            return grid雜項單列表.SelectedItem as DataRowView;
        }

        private string GetCurrent單號()
        {
            var row = GetCurrentRowView();
            if (row == null) return "";

            return row["單號"]?.ToString() ?? "";
        }

        private void UpdateGrid雜項單列表()
        {
            try
            {
                string 狀態 = "";
                string 客戶編號 = GetSelected客戶編號();

                if (!dt記帳日起.SelectedDate.HasValue || !dt記帳日迄.SelectedDate.HasValue)
                {
                    MessageBox.Show("請選擇完整的記帳日區間!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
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

                狀態 = HelpFul_Enum.GetDescript(MISCELLANEOUE_STATUS.PROCESSING);

                if (a == FORM_TYPE.MANAGE)
                {
                    dt所有雜項單 = mysql.GetMiscellaneousListOrders(
                        "",
                        客戶編號,
                        狀態,
                        0,
                        記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                        記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));
                }
                else
                {
                    dt所有雜項單 = mysql.GetMiscellaneousListOrdersNotLike狀態(
                        "",
                        客戶編號,
                        狀態,
                        0,
                        記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                        記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"));
                }

                grid雜項單列表.ItemsSource = dt所有雜項單.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btm建立雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                W雜項單建立 f = new W雜項單建立();
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    UpdateGrid雜項單列表();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn修改雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = GetCurrent單號();
                if (string.IsNullOrWhiteSpace(單號))
                {
                    MessageBox.Show("尚未選擇欲修改的雜項單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    MiscellaneousListOrder mis = db.MiscellaneousListOrders
                        .Where(s => s.單號.Equals(單號))
                        .FirstOrDefault();

                    if (mis == null)
                    {
                        MessageBox.Show($"此單號[{單號}]已不存在! 請重新整理!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string 客戶編號 = mis.客戶編號;
                    DateTime 記帳日期 = (DateTime)mis.記帳日期;

                    if (db.BillingLists.Where(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            s.結帳日起 <= 記帳日期 &&
                            s.結帳日迄 >= 記帳日期).Any())
                    {
                        MessageBox.Show("此日期已建立結帳單,不可修改此雜項單!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                W雜項單建立 f = new W雜項單建立(1, 單號);
                bool? d = f.ShowDialog();

                if (d == true)
                {
                    UpdateGrid雜項單列表();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除雜項單_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string 單號 = GetCurrent單號();
                if (string.IsNullOrWhiteSpace(單號))
                {
                    MessageBox.Show("尚未選擇欲刪除的雜項單!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    MiscellaneousListOrder mis = db.MiscellaneousListOrders
                        .Where(s => s.單號.Equals(單號))
                        .FirstOrDefault();

                    if (mis == null)
                    {
                        MessageBox.Show($"此單號[{單號}]已不存在! 請重新整理!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string 客戶編號 = mis.客戶編號;
                    DateTime 記帳日期 = (DateTime)mis.記帳日期;

                    if (db.BillingLists.Where(s =>
                            s.客戶編號.Equals(客戶編號) &&
                            s.結帳日起 <= 記帳日期 &&
                            s.結帳日迄 >= 記帳日期).Any())
                    {
                        MessageBox.Show("此日期已建立結帳單,不可刪除此雜項單!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                MessageBoxResult dr = MessageBox.Show(
                    $"確定要刪除雜項單號[{單號}]?",
                    "警告!",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (dr == MessageBoxResult.Yes)
                {
                    mysql.DeleteMiscellaneousListOrders(單號);
                    UpdateGrid雜項單列表();
                }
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
                if (dt所有雜項單 == null || dt所有雜項單.Rows.Count <= 0)
                {
                    MessageBox.Show("目前沒有可匯出的資料!", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.csv)|*.csv|All files (*.*)|*.*",
                    Title = "Save an excel File"
                };

                bool? result = saveFileDialog.ShowDialog();
                if (result == true && !string.IsNullOrWhiteSpace(saveFileDialog.FileName))
                {
                    ExportDataTableToCsv(dt所有雜項單, saveFileDialog.FileName);
                    MessageBox.Show("匯出完成!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void ExportDataTableToCsv(DataTable dt, string filePath)
        {
            var visibleColumns = dt.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != "單價" && c.ColumnName != "總金額")
                .ToList();

            using (var writer = new System.IO.StreamWriter(filePath, false, new System.Text.UTF8Encoding(true)))
            {
                writer.WriteLine(string.Join(",", visibleColumns.Select(c => EscapeCsv(c.ColumnName))));

                foreach (DataRow row in dt.Rows)
                {
                    writer.WriteLine(string.Join(",", visibleColumns.Select(c => EscapeCsv(row[c]?.ToString() ?? ""))));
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

        private void grid雜項單列表_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "單價" || e.PropertyName == "總金額")
            {
                e.Cancel = true;
                return;
            }

            e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
        }
    }
}
