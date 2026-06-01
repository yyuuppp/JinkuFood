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
    /// Interaction logic for UC_倉租統計_歷史庫存.xaml
    /// </summary>
    public partial class UC_倉租統計_歷史庫存 : UserControl
    {
      
            private readonly SQLDB mysql = new SQLDB();
            private DataTable dt歷史庫存 = null;
            private DataTable dt客戶名 = null;
            private DataTable dt合約 = null;
            private DataTable dt合約明細名稱 = null;

            public UC_倉租統計_歷史庫存()
            {
                InitializeComponent();
                Loaded += frm倉租統計_歷史庫存_Load;
            }

            private void frm倉租統計_歷史庫存_Load(object sender, RoutedEventArgs e)
            {
                try
                {
                    dtpicker記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
                    dtpicker記帳日迄.SelectedDate = DateTime.Today;

                    Loading客戶名();
                    Loading合約編號();
                    Loading合約明細名稱();
                    Loading物料編號();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void Loading客戶名()
            {
                dt客戶名 = mysql.GetCustomerInfo();

                if (dt客戶名 == null)
                {
                    cbo客戶編號.ItemsSource = null;
                    return;
                }

                DataTable dt = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名");
                cbo客戶編號.ItemsSource = dt.DefaultView;
                cbo客戶編號.SelectedIndex = -1;
            }

            private void Loading合約編號()
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();

                dt合約 = mysql.GetContractList("", 客戶編號, "");

                if (dt合約 == null)
                {
                    cbo合約編號.ItemsSource = null;
                    return;
                }

                DataTable dt = dt合約.DefaultView.ToTable(true, "合約編號");
                cbo合約編號.ItemsSource = dt.DefaultView;
                cbo合約編號.SelectedIndex = -1;
            }

            private void Loading合約明細名稱()
            {
                string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();

                DataTable source = mysql.GetContractListDetail(
                    合約編號,
                    "",
                    "",
                    "",
                    HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                    客戶編號);

                if (source == null)
                {
                    cbo合約明細名稱.ItemsSource = null;
                    return;
                }

                dt合約明細名稱 = source.DefaultView.ToTable(true, "合約明細名稱");
                cbo合約明細名稱.ItemsSource = dt合約明細名稱.DefaultView;
                cbo合約明細名稱.SelectedIndex = -1;
            }

            private void Loading物料編號()
            {
                try
                {
                    string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();
                    DataTable dt物料編號 = mysql.GetMaterialInfo("", "", 客戶編號, "", "");

                    if (dt物料編號 == null)
                    {
                        txt物料編號.ItemsSource = null;
                        txt物料編號.Text = "";
                        return;
                    }

                    DataTable dt = dt物料編號.DefaultView.ToTable(true, "物料編號");
                    txt物料編號.ItemsSource = dt.DefaultView;
                    txt物料編號.DisplayMemberPath = "物料編號";
                    txt物料編號.SelectedValuePath = "物料編號";
                    txt物料編號.SelectedIndex = -1;
                    txt物料編號.Text = "";
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                try
                {
                    if (!IsLoaded) return;

                    Loading合約編號();
                    Loading合約明細名稱();
                    Loading物料編號();
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void cbo合約編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                try
                {
                    if (!IsLoaded) return;

                    Loading合約明細名稱();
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
                    string 合約編號 = cbo合約編號.SelectedValue == null ? "" : cbo合約編號.SelectedValue.ToString();
                    string 合約明細名稱 = cbo合約明細名稱.SelectedValue == null ? "" : cbo合約明細名稱.SelectedValue.ToString();
                    string 貨品名稱 = txt貨品名稱.Text.Trim();
                    string 物料編號 = txt物料編號.Text.Trim();
                    string 客戶編號 = cbo客戶編號.SelectedValue == null ? "" : cbo客戶編號.SelectedValue.ToString();

                    if (!dtpicker記帳日起.SelectedDate.HasValue || !dtpicker記帳日迄.SelectedDate.HasValue)
                    {
                        MessageBox.Show("請選擇完整日期區間", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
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
                        MessageBox.Show("記帳日結束日期少於記帳日開始!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    dt歷史庫存 = mysql.GetStorageStatistics(
                        客戶編號,
                        合約編號,
                        合約明細名稱,
                        物料編號,
                        記帳日起,
                        記帳日迄,
                        貨品名稱);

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
                    ExcelHelpers.ExportToExcel(dt歷史庫存, "歷史庫存");
                }
                catch (Exception ex)
                {
                    LogWriter.ShowErrMsg(ex);
                }
            }

            private void grid歷史庫存_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
            {
                string name = e.PropertyName ?? "";

                if (name == "入庫次數" || name == "出庫次數" ||
                    name == "倉租單價" || name == "入庫單價" || name == "出庫單價")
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
            }
        }
    }