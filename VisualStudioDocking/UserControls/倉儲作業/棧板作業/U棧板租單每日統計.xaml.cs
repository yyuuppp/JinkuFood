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

namespace VisualStudioDocking.UserControls.棧板作業
{
    /// <summary>
    /// Interaction logic for U棧板租單每日統計.xaml
    /// </summary>
    public partial class U棧板租單每日統計 : UserControl
    {
       
 
       
            private readonly SQLDB mysql = new SQLDB();
            private DataTable dt棧板租單每日統計 = null;
            private DataTable dt客戶名 = null;
            private ICollectionView _客戶View;

            public U棧板租單每日統計()
            {
                InitializeComponent();
                Loaded += frm倉儲作業_棧板租單每日統計_Loaded;
            }

            private void frm倉儲作業_棧板租單每日統計_Loaded(object sender, RoutedEventArgs e)
            {
                try
                {
                    dtpicker記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                    dtpicker記帳日迄.SelectedDate = DateTime.Today;

                    Loading客戶名();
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

                    //Hook客戶編號Filter();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void Hook客戶編號Filter()
            {
                _客戶View = CollectionViewSource.GetDefaultView(cbo客戶編號.ItemsSource);

                cbo客戶編號.AddHandler(TextBox.TextChangedEvent,
                    new TextChangedEventHandler((s, e) =>
                    {
                        if (_客戶View == null) return;

                        string keyword = cbo客戶編號.Text?.Trim() ?? "";

                        _客戶View.Filter = obj =>
                        {
                            if (string.IsNullOrWhiteSpace(keyword))
                                return true;

                            if (obj is DataRowView row)
                            {
                                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                                string 客戶名 = row["客戶名"]?.ToString() ?? "";

                                return 客戶編號.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                                    || 客戶名.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                            }

                            return true;
                        };

                        _客戶View.Refresh();
                        cbo客戶編號.IsDropDownOpen = true;
                    }));
            }

            private string GetSelected客戶編號()
            {
                if (cbo客戶編號.SelectedValue != null)
                    return cbo客戶編號.SelectedValue.ToString();

                if (!string.IsNullOrWhiteSpace(cbo客戶編號.Text))
                    return cbo客戶編號.Text.Trim();

                return "";
            }

            private void btn搜尋_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    string 客戶編號 = GetSelected客戶編號();

                    if (!dtpicker記帳日起.SelectedDate.HasValue || !dtpicker記帳日迄.SelectedDate.HasValue)
                    {
                        MessageBox.Show("請選擇完整的記帳區間!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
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

                    if (DateTime.Compare(記帳日迄, 記帳日起) < 0)
                    {
                        MessageBox.Show("記帳日結束日期少於記帳日開始!", "錯誤!", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    dt棧板租單每日統計 = mysql.GetPalletRentalOutStatistics(客戶編號, 記帳日起, 記帳日迄);
                    grid歷史庫存.ItemsSource = dt棧板租單每日統計.DefaultView;
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void btn匯出_Click(object sender, RoutedEventArgs e)
            {
                ExcelHelpers.ExportToExcel(dt棧板租單每日統計, "棧板租單每日統計");             
            }

            private void grid歷史庫存_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
            {
                string name = e.PropertyName;

                if (name == "板租單價" ||
                    name == "板租費用" ||
                    name == "入庫次數" ||
                    name == "出庫次數" ||
                    name == "倉租單價" ||
                    name == "入庫單價" ||
                    name == "出庫單價")
                {
                    e.Cancel = true;
                    return;
                }

                if (name == "倉租數量")
                    e.Column.Header = "結存倉租數量";
                else if (name == "貨品數量")
                    e.Column.Header = "結存貨品數量";
                else if (name == "板租數量")
                    e.Column.Header = "結存板租數量";

                e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            }
        }
    }
